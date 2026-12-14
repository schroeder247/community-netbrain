// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Runtime.CompilerServices;
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.NetworkSettings;

/// <summary>
/// The network setting calls from R10.1's family: the core's, with the Telnet/SSH logins listed and the devices that use
/// them. NetBrain documents these from R11.1 (the device counts from R11.1a), so a server of R10.1 to R11 answers them
/// with a refusal.
/// </summary>
public class NetBrainR11NetworkSettingsClient : NetBrainNetworkSettingsClient
{
    /// <summary>The most devices a page answers (10 to 100; 50 when not asked).</summary>
    private const int Page = 100;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR11NetworkSettingsClient()
    {
    }

    internal NetBrainR11NetworkSettingsClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <summary>Answers the Telnet/SSH logins, with how many devices use each (<c>GET /V1/CMDB/NetworkSettings?type=telnetInfo</c>).</summary>
    /// <param name="aliasName">Only the login of this alias.</param>
    /// <param name="userName">Only the logins of this user name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The logins.</returns>
    /// <remarks>
    /// The type goes in the query, as the page's examples send it; its URL line puts it in the path, its heading leaves it
    /// out (docs/upstream-defects.md, NB-API-069). The page documents the <c>telnetInfo</c> type alone.
    /// </remarks>
    public virtual Task<IReadOnlyList<NetBrainNetworkSetting>> GetTelnetLoginsAsync(string? aliasName = null, string? userName = null, CancellationToken cancellationToken = default)
    {
        NetBrainRequest request = NetBrainRequest.Get(SettingsPath).Query("type", "telnetInfo").Query("alias", aliasName).Query("userName", userName);
        return Transport.SendAsync(request, NetworkSettingsJsonContext.Default.TelnetLoginsEnvelope,
            static reply => (IReadOnlyList<NetBrainNetworkSetting>)[.. (reply.TelnetInfo ?? []).Select(static i => NetworkSettingReader.Read(NetBrainNetworkSettingKind.TelnetLogin, i))],
            cancellationToken);
    }

    /// <summary>Lists the devices that use a Telnet/SSH login, by hostname, a page at a time as the caller reads (<c>GET /V1/CMDB/NetworkSettings/Devices</c>).</summary>
    /// <param name="aliasName">The login's alias.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>The devices' hostnames.</returns>
    /// <remarks>Pages are asked for 100 at a time, each from the <c>index</c> the last one answered, plus one, as the page directs.</remarks>
    public virtual async IAsyncEnumerable<string> EnumerateDevicesAsync(string aliasName, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(aliasName);
        int? index = null;
        while (true)
        {
            NetBrainRequest request = NetBrainRequest.Get(SettingsPath + "/Devices").Query("alias", aliasName).Query("limit", Page).Query("index", index);
            NetworkSettingDevicesEnvelope reply = await Transport.SendAsync(request, NetworkSettingsJsonContext.Default.NetworkSettingDevicesEnvelope, static r => r, cancellationToken).ConfigureAwait(false);
            List<JsonElement> devices = reply.Devices ?? [];
            foreach (JsonElement device in devices)
            {
                string? hostname = device.ValueKind == JsonValueKind.String ? device.GetString()
                    : device.ValueKind == JsonValueKind.Object && device.TryGetProperty("hostname", out JsonElement h) ? h.GetString() : null;
                if (!string.IsNullOrEmpty(hostname)) yield return hostname;
            }
            if (devices.Count < Page || reply.Index is not { } last || last + 1 <= (index ?? 0)) yield break;
            index = last + 1;
        }
    }

    /// <summary>
    /// Answers how many devices use a Telnet/SSH login, and which, every page read
    /// (<c>GET /V1/CMDB/NetworkSettings/TelnetInfo/CheckDeviceCount</c>, R11.1a and later).
    /// </summary>
    /// <param name="aliasName">The login's alias.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The count and the devices.</returns>
    public virtual async Task<NetBrainTelnetLoginUsage> GetTelnetLoginUsageAsync(string aliasName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(aliasName);
        List<NetBrainNetworkSettingDevice> devices = [];
        int count = 0;
        int? index = null;
        while (true)
        {
            NetBrainRequest request = NetBrainRequest.Get(SettingsPath + "/TelnetInfo/CheckDeviceCount").Query("alias", aliasName).Query("limit", Page).Query("index", index);
            TelnetLoginUsageEnvelope reply = await Transport.SendAsync(request, NetworkSettingsJsonContext.Default.TelnetLoginUsageEnvelope, static r => r, cancellationToken).ConfigureAwait(false);
            count = reply.DeviceCount ?? count;
            List<NetBrainNetworkSettingDevice> page = reply.Devices ?? [];
            devices.AddRange(page);
            // This page's index is the last record scanned, sent back as it is (the Devices call takes it plus one).
            if (page.Count < Page || reply.Index is not { } last || (index is { } previous && last <= previous)) break;
            index = last;
        }
        return new NetBrainTelnetLoginUsage { Alias = aliasName, DeviceCount = count, Devices = devices };
    }

    /// <summary>Has NetBrain recount the devices that use each Telnet/SSH login (<c>GET /V1/CMDB/NetworkSettings/TelnetInfo/RefreshDeviceCount</c>, R11.1a and later).</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task RefreshTelnetLoginCountsAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get(SettingsPath + "/TelnetInfo/RefreshDeviceCount"), cancellationToken);
}
