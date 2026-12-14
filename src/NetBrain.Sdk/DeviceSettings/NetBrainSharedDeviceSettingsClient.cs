// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Runtime.CompilerServices;
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.DeviceSettings;

/// <summary>
/// Reads and changes the settings NetBrain reaches devices with (Shared Device Setting Management, 8.03 and later): the
/// front server and locks, the CLI, SNMP and the API servers. Every family takes the same calls.
/// </summary>
/// <remarks>
/// From 8.03 to R10.0a the update tables nest each body under <c>shareDeviceSettings</c>, which R10.1 dropped
/// (docs/upstream-defects.md, NB-API-015); every example of every release sends the body flat, which this follows
/// (NB-API-067).
/// </remarks>
public class NetBrainSharedDeviceSettingsClient
{
    private const string SettingsPath = "/V1/CMDB/SharedDeviceSettings";

    /// <summary>The most devices a read answers per call (10 to 100; 50 when not asked).</summary>
    private const int Page = 100;

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainSharedDeviceSettingsClient()
    {
    }

    internal NetBrainSharedDeviceSettingsClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Lists devices' shared settings, a page at a time as the caller reads.</summary>
    /// <param name="query">Which devices and which settings; every device's settings when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>Each device's settings, once.</returns>
    /// <remarks>
    /// Named devices are asked for 100 at a time, by hostname and then by management IP, each call paged on with
    /// <c>skip</c> until every device is answered or a page brings none not answered already; names NetBrain has no device
    /// for are logged (event 1600). Without names, the domain's devices are paged until a page comes back short.
    /// </remarks>
    public virtual async IAsyncEnumerable<NetBrainDeviceSettings> EnumerateAsync(NetBrainDeviceSettingsQuery? query = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        query ??= new NetBrainDeviceSettingsQuery();
        string path = query.Section switch
        {
            NetBrainDeviceSettingsSection.All => SettingsPath,
            NetBrainDeviceSettingsSection.Cli => SettingsPath + "/CLISetting",
            NetBrainDeviceSettingsSection.Snmp => SettingsPath + "/SNMPSetting",
            NetBrainDeviceSettingsSection.ApiServers => SettingsPath + "/APIServerSetting",
            _ => throw new ArgumentOutOfRangeException(nameof(query), query.Section, "Not a section of a device's shared settings."),
        };
        HashSet<string> answered = new(StringComparer.OrdinalIgnoreCase);
        IReadOnlyList<string> hostnames = query.Hostnames ?? [];
        IReadOnlyList<string> ips = [.. (query.ManagementIps ?? []).Select(static ip => ip.ToString())];
        if (hostnames.Count == 0 && ips.Count == 0)
        {
            await foreach (NetBrainDeviceSettings settings in PagesAsync(path, null, [], answered, cancellationToken).ConfigureAwait(false))
                yield return settings;
            yield break;
        }
        foreach ((string parameter, IReadOnlyList<string> names) in new[] { ("hostname", hostnames), ("ip", ips) })
        {
            foreach (string[] batch in names.Chunk(Page))
            {
                await foreach (NetBrainDeviceSettings settings in PagesAsync(path, parameter, batch, answered, cancellationToken).ConfigureAwait(false))
                    yield return settings;
            }
        }
    }

    /// <summary>Changes a device's front server, locks or live status (<c>PUT /V1/CMDB/SharedDeviceSettings/BasicSetting</c>).</summary>
    /// <param name="device">The device.</param>
    /// <param name="change">What changes; what is <see langword="null"/> is not sent.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task UpdateBasicAsync(NetBrainDeviceKey device, NetBrainBasicSettingsChange change, CancellationToken cancellationToken = default)
    {
        Require(device);
        ArgumentNullException.ThrowIfNull(change);
        BasicSettingsRequest body = new(device.Hostname, device.ManagementIp?.ToString(), change.FrontServer, change.Locked, change.ManagementIpLocked,
            change.FrontServerLocked, change.LiveAccessLocked, change.LiveStatus);
        return Transport.SendAsync(NetBrainRequest.Put(SettingsPath + "/BasicSetting").Body(body, DeviceSettingsJsonContext.Default.BasicSettingsRequest), cancellationToken);
    }

    /// <summary>Changes a device's CLI settings (<c>PUT /V1/CMDB/SharedDeviceSettings/CLISetting</c>).</summary>
    /// <param name="device">The device.</param>
    /// <param name="change">What changes; what is <see langword="null"/> is not sent.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>The password is sent as <c>CLI_credential_password</c>, as the table names it beside <c>privilege_password</c>; the example capitalizes it (NB-API-068).</remarks>
    public virtual Task UpdateCliAsync(NetBrainDeviceKey device, NetBrainCliSettingsChange change, CancellationToken cancellationToken = default)
    {
        Require(device);
        ArgumentNullException.ThrowIfNull(change);
        CliSettingsRequest body = new(device.Hostname, device.ManagementIp?.ToString(), CliSettingRequest.From(change));
        return Transport.SendAsync(NetBrainRequest.Put(SettingsPath + "/CLISetting").Body(body, DeviceSettingsJsonContext.Default.CliSettingsRequest), cancellationToken);
    }

    /// <summary>Changes a device's SNMP settings (<c>PUT /V1/CMDB/SharedDeviceSettings/SNMPSetting</c>).</summary>
    /// <param name="device">The device.</param>
    /// <param name="change">What changes; what is <see langword="null"/> is not sent (<see cref="NetBrainSnmpSettings.SnmpId"/> is read only).</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task UpdateSnmpAsync(NetBrainDeviceKey device, NetBrainSnmpSettings change, CancellationToken cancellationToken = default)
    {
        Require(device);
        ArgumentNullException.ThrowIfNull(change);
        SnmpSettingsRequest body = new(device.Hostname, device.ManagementIp?.ToString(), change with { SnmpId = null });
        return Transport.SendAsync(NetBrainRequest.Put(SettingsPath + "/SNMPSetting").Body(body, DeviceSettingsJsonContext.Default.SnmpSettingsRequest), cancellationToken);
    }

    /// <summary>Sets the API servers a device uses, plugin by plugin (<c>PUT /V1/CMDB/SharedDeviceSettings/APIServerSetting</c>).</summary>
    /// <param name="device">The device.</param>
    /// <param name="servers">The API server of each plugin; a <see langword="null"/> server takes the plugin's away.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task UpdateApiServersAsync(NetBrainDeviceKey device, IReadOnlyList<NetBrainApiServerAssignment> servers, CancellationToken cancellationToken = default)
    {
        Require(device);
        ArgumentNullException.ThrowIfNull(servers);
        if (servers.Count == 0) throw new ArgumentException("Name at least one API plugin.", nameof(servers));
        if (servers.Any(s => s is null || string.IsNullOrWhiteSpace(s.Plugin))) throw new ArgumentException("Every API server needs its plugin.", nameof(servers));
        ApiServerSettingsRequest body = new(device.Hostname, device.ManagementIp?.ToString(),
            [.. servers.Select(static s => new ApiSettingRequest(s.Plugin, new ApiServerNameRequest { Name = s.Server }))]);
        return Transport.SendAsync(NetBrainRequest.Put(SettingsPath + "/APIServerSetting").Body(body, DeviceSettingsJsonContext.Default.ApiServerSettingsRequest), cancellationToken);
    }

    private async IAsyncEnumerable<NetBrainDeviceSettings> PagesAsync(string path, string? parameter, string[] names, HashSet<string> answered, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        HashSet<string> asked = new(names, StringComparer.OrdinalIgnoreCase);
        int found = 0;
        for (int skip = 0; ;)
        {
            NetBrainRequest request = NetBrainRequest.Get(path).Query("skip", skip).Query("limit", Page);
            if (parameter is not null) request.Query(parameter, names);
            DeviceSettingsEnvelope reply = await Transport.SendAsync(request, DeviceSettingsJsonContext.Default.DeviceSettingsEnvelope, static r => r, cancellationToken).ConfigureAwait(false);
            if (reply.DeviceNotFound is { ValueKind: JsonValueKind.Array } missing && missing.GetArrayLength() > 0)
            {
                string[] unknown = [.. missing.EnumerateArray().Select(static e => e.ValueKind == JsonValueKind.String ? e.GetString() ?? string.Empty : e.GetRawText())];
                asked.ExceptWith(unknown);
                NetBrainLog.DeviceSettingsNotFound(Transport.Logger, unknown.Length, string.Join(", ", unknown));
            }
            List<DeviceSettingsWire> page = reply.ShareDeviceSettings ?? [];
            bool more = false;
            foreach (DeviceSettingsWire wire in page)
            {
                NetBrainDeviceSettings settings = wire.ToSettings();
                if (!answered.Add(settings.Hostname.Length > 0 ? settings.Hostname : settings.ManagementIp?.ToString() ?? string.Empty)) continue;
                more = true;
                found++;
                yield return settings;
            }
            bool done = parameter is null ? page.Count < Page : found >= asked.Count;
            if (!more || done) yield break;
            skip += page.Count;
        }
    }

    private static void Require(NetBrainDeviceKey device)
    {
        ArgumentNullException.ThrowIfNull(device);
        if (string.IsNullOrWhiteSpace(device.Hostname) && device.ManagementIp is null)
            throw new ArgumentException("Name the device by hostname or management IP.", nameof(device));
    }
}
