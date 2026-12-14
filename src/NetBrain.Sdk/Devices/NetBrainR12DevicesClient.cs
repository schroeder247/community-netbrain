// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Runtime.CompilerServices;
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
        Check(query);
        return TablePageAsync(query, cancellationToken);
    }

    /// <summary>
    /// Lists the rows of a device's data table from the current baseline (<c>GET /V1/CMDB/Devices/DeviceTableData</c>), a
    /// page of <see cref="NetBrainDeviceTableQuery.PageSize"/> rows at a time from <see cref="NetBrainDeviceTableQuery.PageIndex"/>
    /// on, as the caller reads; every row in one call when the page size is 0.
    /// </summary>
    /// <param name="query">Which table of which device, and the page size.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>Each row's values by column header, in column order (<see cref="NetBrainDeviceDataTable.GetRow"/>).</returns>
    /// <remarks>Reading ends at a page NetBrain marks as the last (<c>isAllLoaded</c>), one with fewer rows than asked, an empty one, or one that begins as the page before it did.</remarks>
    public virtual IAsyncEnumerable<IReadOnlyList<KeyValuePair<string, JsonElement>>> EnumerateTableRowsAsync(NetBrainDeviceTableQuery query, CancellationToken cancellationToken = default)
    {
        Check(query);
        return TableRowsAsync(query, cancellationToken);
    }

    private async IAsyncEnumerable<IReadOnlyList<KeyValuePair<string, JsonElement>>> TableRowsAsync(NetBrainDeviceTableQuery query, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string? previousFirst = null;
        for (int index = query.PageIndex; ; index++)
        {
            NetBrainDeviceDataTable page = await TablePageAsync(query with { PageIndex = index }, cancellationToken).ConfigureAwait(false);
            if (page.Rows.Count == 0) yield break;
            string first = string.Join('\u001f', page.Rows[0].Select(static c => c.GetRawText()));
            if (index > query.PageIndex && first == previousFirst) yield break;
            previousFirst = first;
            for (int i = 0; i < page.Rows.Count; i++) yield return page.GetRow(i);
            if (query.PageSize == 0 || page.IsAllLoaded || page.Rows.Count < query.PageSize) yield break;
        }
    }

    private static void Check(NetBrainDeviceTableQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentException.ThrowIfNullOrWhiteSpace(query.TableName, nameof(query));
        if (Value(query.Hostname) is null && query.ManagementIp is null)
            throw new ArgumentException("Name the device by hostname or management address.", nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegative(query.PageIndex, nameof(query));
        ArgumentOutOfRangeException.ThrowIfNegative(query.PageSize, nameof(query));
        if (query.PageSize == 0 && query.PageIndex != 0) throw new ArgumentException("A page size of 0 reads every row: the page index must be 0.", nameof(query));
    }

    private Task<NetBrainDeviceDataTable> TablePageAsync(NetBrainDeviceTableQuery query, CancellationToken cancellationToken)
    {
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
