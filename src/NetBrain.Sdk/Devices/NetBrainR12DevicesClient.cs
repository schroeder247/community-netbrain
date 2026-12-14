// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.Http;

namespace Community.NetBrain.Devices;

/// <summary>
/// The device calls of R12 and later: the current baseline's data tables as rows and columns (R12.1), and a table
/// attribute's columns in <c>subDataType</c>, as the R12.3 and R13 pages document Create Devices Attribute.
/// </summary>
public class NetBrainR12DevicesClient : NetBrainDevicesClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR12DevicesClient()
    {
    }

    internal NetBrainR12DevicesClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The R12.3 and R13 pages describe a table's columns under <c>subDataType</c>, as the 8.x pages did, where the
    /// pages of R10.1 to R12.1 name them <c>columns</c>; this follows the family's pinned pages.
    /// </remarks>
    public override Task CreateAttributeAsync(NetBrainAttributeDefinition attribute, CancellationToken cancellationToken = default) =>
        SendCreateAttributeAsync(attribute, columnsInSubDataType: true, cancellationToken);

    /// <summary>
    /// Answers a data table of a device, or one page of it, from the current baseline
    /// (<c>GET /V1/CMDB/Devices/DeviceTableData</c>).
    /// </summary>
    /// <param name="query">Which table of which device, and which page.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The columns and rows.</returns>
    public virtual Task<NetBrainDeviceDataTable> GetTableDataAsync(NetBrainDeviceTableQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentException.ThrowIfNullOrWhiteSpace(query.TableName, nameof(query));
        if (Value(query.Hostname) is null && query.ManagementIp is null)
            throw new ArgumentException("Name the device by hostname or management address.", nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegative(query.PageIndex, nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegative(query.PageSize, nameof(query));
        if (query.PageSize == 0 && query.PageIndex != 0) throw new ArgumentException("A page size of 0 reads every row: the page index must be 0.", nameof(query));
        NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/Devices/DeviceTableData")
            .Query("hostname", Value(query.Hostname))
            .Query("ip", query.ManagementIp?.ToString())
            .Query("tableName", query.TableName)
            .Query("vrf", Value(query.Vrf))
            .Query("subTableName", Value(query.SubTableName))
            .Query("pageIndex", query.PageIndex)
            .Query("pageSize", query.PageSize);
        return Transport.SendAsync(request, DeviceDataJsonContext.Default.DeviceTableDataEnvelope, reply => new NetBrainDeviceDataTable
        {
            Columns = [.. (reply.Columns ?? []).Select(c => c.ValueKind == JsonValueKind.String ? c.GetString() ?? string.Empty : c.GetRawText())],
            Rows = [.. (reply.Rows ?? []).Select(r => (IReadOnlyList<JsonElement>)r)],
            IsAllLoaded = reply.IsAllLoaded ?? query.PageSize == 0,
        }, cancellationToken);
    }
}
