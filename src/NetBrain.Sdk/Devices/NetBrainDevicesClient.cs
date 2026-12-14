// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Linq.Expressions;
using System.Net;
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

    /// <summary>Gets a handle on the device named <paramref name="hostname"/>; no call is made until one of its methods is.</summary>
    /// <param name="hostname">The device's hostname.</param>
    /// <returns>The handle.</returns>
    public virtual NetBrainDeviceClient this[string hostname]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
            return new NetBrainDeviceClient(this, hostname);
        }
    }

    /// <summary>Answers the device named <paramref name="hostname"/>, with all its attributes.</summary>
    /// <param name="hostname">The hostname.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The device.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain lists no device named <paramref name="hostname"/>.</exception>
    public virtual async Task<NetBrainDevice> GetAsync(string hostname, CancellationToken cancellationToken = default) =>
        await FindAsync(hostname, cancellationToken).ConfigureAwait(false)
        ?? throw new NetBrainNotFoundException("NetBrain lists no device named '" + hostname + "'.");

    /// <summary>Answers the device named <paramref name="hostname"/>, with all its attributes, or <see langword="null"/> when NetBrain lists none.</summary>
    /// <param name="hostname">The hostname.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The device, or <see langword="null"/>.</returns>
    public virtual async Task<NetBrainDevice?> FindAsync(string hostname, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        return await EnumerateAsync(new NetBrainDeviceQuery().WithHostname(hostname).WithAllAttributes().WithPageSize(NetBrainDeviceQuery.MinimumPageSize), cancellationToken)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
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
        return Transport.SendAsync(request, NetBrainJsonContext.Default.DeviceAttributesEnvelope, reply => new NetBrainDeviceAttributes
        {
            Hostname = reply.Hostname ?? hostname,
            Attributes = reply.Attributes is null
                ? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, JsonElement>(reply.Attributes, StringComparer.OrdinalIgnoreCase),
        }, cancellationToken);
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
        return Transport.SendAsync(request, NetBrainJsonContext.Default.DeviceConfigurationEnvelope, reply => new NetBrainDeviceConfiguration
        {
            Hostname = hostname,
            Configuration = reply.Configuration ?? string.Empty,
            RetrievedAt = NetBrainValues.Moment(reply.Time),
        }, cancellationToken);
    }

    /// <summary>Deletes devices from NetBrain's inventory, by management address, by hostname or both.</summary>
    /// <param name="managementIps">The devices' management IP addresses.</param>
    /// <param name="hostnames">The devices' hostnames.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task DeleteAsync(IReadOnlyList<IPAddress>? managementIps, IReadOnlyList<string>? hostnames, CancellationToken cancellationToken = default)
    {
        if ((managementIps is null || managementIps.Count == 0) && (hostnames is null || hostnames.Count == 0))
            throw new ArgumentException("Name at least one device by management address or hostname.", nameof(hostnames));
        NetBrainRequest request = NetBrainRequest.Delete("/V1/CMDB/Devices")
            .Body(new DeleteDevicesRequest(managementIps?.Select(a => a.ToString()).ToList(), hostnames), NetBrainJsonContext.Default.DeleteDevicesRequest);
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

    /// <summary>
    /// Adds a customized attribute to the device schema (<c>POST /V1/CMDB/Devices/Attributes</c>); set its values with
    /// <see cref="SetAttributeAsync"/>.
    /// </summary>
    /// <param name="attribute">The attribute.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// A table attribute's columns go in <c>columns</c>, as the pages of R10.1 to R12.1 document it;
    /// <see cref="NetBrainV8DevicesClient"/> and <see cref="NetBrainR12DevicesClient"/> send them in <c>subDataType</c>,
    /// as the 8.x, R12.3 and R13 pages do.
    /// </remarks>
    public virtual Task CreateAttributeAsync(NetBrainAttributeDefinition attribute, CancellationToken cancellationToken = default) =>
        SendCreateAttributeAsync(attribute, columnsInSubDataType: false, cancellationToken);

    /// <summary>Removes a customized attribute from the device schema (<c>DELETE /V1/CMDB/Devices/Attributes/{attributeName}</c>).</summary>
    /// <param name="attributeName">The attribute's name (case-sensitive).</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task DeleteAttributeAsync(string attributeName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);
        return Transport.SendAsync(NetBrainRequest.Delete("/V1/CMDB/Devices/Attributes/{attributeName}").Route("attributeName", attributeName), cancellationToken);
    }

    /// <summary>
    /// Answers a device's configuration, a data table or a command's output from the current baseline
    /// (<c>GET /V1/CMDB/Devices/DeviceRawData</c>, 8.0 and later).
    /// </summary>
    /// <param name="query">Which data of which device.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The data.</returns>
    /// <exception cref="NetBrainApiException">NetBrain has no such data, as when no benchmark retrieved it (791006, <see cref="NetBrainApiErrorKind.NotFound"/>).</exception>
    public virtual Task<NetBrainDeviceData> GetDataAsync(NetBrainDeviceDataQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        string device = Value(query.Hostname) ?? query.ManagementIp?.ToString() ?? throw new ArgumentException("Name the device by hostname or management address.", nameof(query));
        if (query.Kind == NetBrainDeviceDataKind.DataTable && Value(query.TableName) is null)
            throw new ArgumentException("A data table read needs the table's name.", nameof(query));
        if (query.Kind == NetBrainDeviceDataKind.CommandOutput && Value(query.Command) is null)
            throw new ArgumentException("A command output read needs the command.", nameof(query));
        // The page spells the address parameter IP; its own table and sample are the only witnesses.
        NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/Devices/DeviceRawData")
            .Query("hostname", Value(query.Hostname))
            .Query("IP", query.ManagementIp?.ToString())
            .Query("dataType", (int)query.Kind)
            .Query("tableName", query.Kind == NetBrainDeviceDataKind.DataTable ? query.TableName : null)
            .Query("vrf", Value(query.Vrf))
            .Query("cmd", query.Kind == NetBrainDeviceDataKind.CommandOutput ? query.Command : null);
        return Transport.SendAsync(request, DeviceDataJsonContext.Default.DeviceRawDataEnvelope,
            reply => new NetBrainDeviceData { Device = device, Kind = query.Kind, Content = reply.Content ?? string.Empty, RetrievedAt = BaselineTime(reply.RetrievalTime) }, cancellationToken);
    }

    /// <summary>Answers the front server that reaches a device (<c>GET /V1/CMDB/Devices/device/FrontServer</c>).</summary>
    /// <param name="hostname">The device.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The front server.</returns>
    /// <remarks>
    /// The page's heading spells the path <c>/Devices/decive/FrontServer</c>; its address line and examples use
    /// <c>/Devices/device/FrontServer</c>, which this calls (docs/upstream-defects.md, NB-API-005).
    /// </remarks>
    public virtual Task<NetBrainDeviceFrontServer> GetFrontServerAsync(string hostname, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        return Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Devices/device/FrontServer").Query("hostname", hostname),
            DeviceDataJsonContext.Default.FrontServerEnvelope, reply => new NetBrainDeviceFrontServer { Hostname = hostname, Alias = reply.Alias, IpOrHostname = reply.IpOrHostname }, cancellationToken);
    }

    /// <summary>Sends Create Devices Attribute with a table's columns where the family takes them.</summary>
    private protected Task SendCreateAttributeAsync(NetBrainAttributeDefinition attribute, bool columnsInSubDataType, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(attribute);
        NetBrainRequest request = NetBrainRequest.Post("/V1/CMDB/Devices/Attributes")
            .Body(AttributeDefinitionRequest.From(attribute, columnsInSubDataType), DeviceDataJsonContext.Default.AttributeDefinitionRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Answers a non-blank value, or <see langword="null"/>.</summary>
    private protected static string? Value(string? text) => string.IsNullOrWhiteSpace(text) ? null : text;

    /// <summary>Reads a baseline time; NetBrain writes <c>0001-01-01T00:00:00</c> when it has none.</summary>
    // NetBrain writes year 1 for data it has never retrieved.
    private static DateTimeOffset? BaselineTime(string? text) => NetBrainValues.Moment(text) is { Year: > 1 } at ? at : null;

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
                .Query("ip", query.ManagementIps.Select(a => a.ToString()))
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
