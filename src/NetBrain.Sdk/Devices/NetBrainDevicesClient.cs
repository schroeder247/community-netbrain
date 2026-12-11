// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Devices;

/// <summary>
/// Reads and changes NetBrain's device inventory (Devices Management). The calls here are the same in every release
/// family; <see cref="NetBrainV8DevicesClient"/> overrides the one that moved in R10.1.
/// </summary>
public class NetBrainDevicesClient
{
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainDevicesClient()
    {
    }

    internal NetBrainDevicesClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>
    /// Lists the devices <paramref name="query"/> matches, a page at a time as the caller reads (stop reading and no
    /// further page is asked for). Compose further filtering and paging with LINQ over the stream.
    /// </summary>
    /// <param name="query">Which devices; <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>The devices.</returns>
    public virtual IAsyncEnumerable<NetBrainDevice> EnumerateAsync(NetBrainDeviceQuery? query = null, CancellationToken cancellationToken = default) =>
        PagesAsync(query ?? new NetBrainDeviceQuery(), cancellationToken);

    /// <summary>Lists the devices <paramref name="predicate"/> matches, translated into NetBrain's own filter.</summary>
    /// <param name="predicate">The condition (see <see cref="NetBrainDeviceQuery.Where"/> for what NetBrain can filter by).</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>The devices.</returns>
    /// <exception cref="NotSupportedException">The condition uses something NetBrain cannot filter by.</exception>
    public virtual IAsyncEnumerable<NetBrainDevice> EnumerateAsync(Expression<Func<NetBrainDevice, bool>> predicate, CancellationToken cancellationToken = default) =>
        EnumerateAsync(new NetBrainDeviceQuery().Where(predicate), cancellationToken);

    /// <summary>Answers the device named <paramref name="hostname"/>, or <see langword="null"/>.</summary>
    /// <param name="hostname">The hostname.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The device, or <see langword="null"/>.</returns>
    public virtual async Task<NetBrainDevice?> GetAsync(string hostname, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        await foreach (NetBrainDevice device in EnumerateAsync(new NetBrainDeviceQuery().WithHostname(hostname).WithAllAttributes().WithPageSize(1), cancellationToken).ConfigureAwait(false))
            return device;
        return null;
    }

    /// <summary>Answers a device's attributes (<c>GET /V1/CMDB/Devices/Attributes</c>).</summary>
    /// <param name="hostname">The device.</param>
    /// <param name="attributeName">One attribute, or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The attributes by name.</returns>
    public virtual Task<NetBrainDeviceAttributes> GetAttributesAsync(string hostname, string? attributeName = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/Devices/Attributes").Query("hostname", hostname).Query("attributeName", attributeName);
        return Transport.SendAsync(request, NetBrainJsonContext.Default.DeviceAttributesEnvelope, reply => new NetBrainDeviceAttributes(
            reply.Hostname ?? hostname,
            reply.Attributes is null
                ? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, JsonElement>(reply.Attributes, StringComparer.OrdinalIgnoreCase)), cancellationToken);
    }

    /// <summary>Sets one attribute of a device (<c>PUT /V1/CMDB/Devices/Attributes</c>).</summary>
    /// <param name="hostname">The device.</param>
    /// <param name="attributeName">The attribute, such as <c>loc</c> or a customized attribute.</param>
    /// <param name="value">The value.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task SetAttributeAsync(string hostname, string attributeName, string value, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);
        ArgumentNullException.ThrowIfNull(value);
        JsonElement json = JsonSerializer.SerializeToElement(value, NetBrainJsonContext.Default.String);
        NetBrainRequest request = NetBrainRequest.Put("/V1/CMDB/Devices/Attributes")
            .Body(new SetDeviceAttributeRequest(hostname, attributeName, json), NetBrainJsonContext.Default.SetDeviceAttributeRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Answers a device's configuration as NetBrain last retrieved it.</summary>
    /// <param name="hostname">The device.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The configuration.</returns>
    public virtual Task<NetBrainDeviceConfiguration> GetConfigurationAsync(string hostname, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/DataEngine/DeviceData/Configuration").Query("hostname", hostname);
        return Transport.SendAsync(request, NetBrainJsonContext.Default.DeviceConfigurationEnvelope, reply => new NetBrainDeviceConfiguration(
            hostname,
            reply.Configuration ?? string.Empty,
            DateTimeOffset.TryParse(reply.Time, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeUniversal, out DateTimeOffset at) ? at : null), cancellationToken);
    }

    /// <summary>Deletes devices from NetBrain's inventory, by management address, by hostname or both.</summary>
    /// <param name="managementIps">The devices' management IP addresses.</param>
    /// <param name="hostnames">The devices' hostnames.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task DeleteAsync(IReadOnlyList<string>? managementIps, IReadOnlyList<string>? hostnames, CancellationToken cancellationToken = default)
    {
        if ((managementIps is null || managementIps.Count == 0) && (hostnames is null || hostnames.Count == 0))
            throw new ArgumentException("Name at least one device by management address or hostname.", nameof(hostnames));
        NetBrainRequest request = NetBrainRequest.Delete("/V1/CMDB/Devices")
            .Body(new DeleteDevicesRequest(managementIps, hostnames), NetBrainJsonContext.Default.DeleteDevicesRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Answers the devices in a device group.</summary>
    /// <param name="groupPath">The group's full path, such as <c>Shared Device Groups/Core</c>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The devices (id, hostname and management address).</returns>
    public virtual Task<IReadOnlyList<NetBrainDevice>> GetGroupDevicesAsync(string groupPath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(groupPath);
        return Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Devices/GroupDevices").Query("path", groupPath),
            NetBrainJsonContext.Default.DevicesEnvelope, ToDevices, cancellationToken);
    }

    private protected static IReadOnlyList<NetBrainDevice> ToDevices(DevicesEnvelope reply) => [.. (reply.Devices ?? []).Select(d => d.ToDevice())];

    private async IAsyncEnumerable<NetBrainDevice> PagesAsync(NetBrainDeviceQuery query, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string? filter = query.Attributes.Count == 0
            ? null
            : JsonSerializer.Serialize(new Dictionary<string, string>(query.Attributes), NetBrainJsonContext.Default.DictionaryStringString);
        int skip = 0;
        string? previousFirst = null;
        while (true)
        {
            // version=1 is the paged, filterable listing in every family (required for it on 8.x, the default from R12).
            NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/Devices")
                .Query("version", "1")
                .Query("hostname", query.Hostnames)
                .Query("ip", query.ManagementIps)
                .Query("ignoreCase", query.IgnoreCase ? true : null)
                .Query("fullattr", query.AllAttributes ? 1 : 0)
                .Query("filter", filter)
                .Query("skip", skip)
                .Query("limit", query.PageSize);
            IReadOnlyList<NetBrainDevice> page = await Transport.SendAsync(request, NetBrainJsonContext.Default.DevicesEnvelope, ToDevices, cancellationToken).ConfigureAwait(false);
            // A server that ignores skip answers the first page again; one that ignores limit answers everything at once.
            if (page.Count == 0 || string.Equals(page[0].Id, previousFirst, StringComparison.Ordinal)) yield break;
            foreach (NetBrainDevice device in page) yield return device;
            if (page.Count != query.PageSize) yield break;
            previousFirst = page[0].Id;
            skip += page.Count;
        }
    }
}
