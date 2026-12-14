// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
namespace Community.NetBrain.Devices;

/// <summary>
/// Represents which data table of which device to read from the current baseline
/// (<c>GET /V1/CMDB/Devices/DeviceTableData</c>, R12.1 and later). Name the device by <see cref="Hostname"/>,
/// <see cref="ManagementIp"/> or both.
/// </summary>
public sealed record NetBrainDeviceTableQuery
{
    /// <summary>Gets the table: a system table (<c>routeTable</c>, <c>arpTable</c>, <c>macTable</c>, <c>cdpTable</c>, <c>stpTable</c>, <c>bgpNbrTable</c>) or an NCT table's own name, such as <c>QoS Mapping Table</c>.</summary>
    public required string TableName { get; init; }

    /// <summary>Gets the device's hostname.</summary>
    public string? Hostname { get; init; }

    /// <summary>Gets the device's management IP address.</summary>
    public IPAddress? ManagementIp { get; init; }

    /// <summary>Gets the VRF, for the tables that have one.</summary>
    public string? Vrf { get; init; }

    /// <summary>Gets the sub-table of an NCT table, where it has them.</summary>
    public string? SubTableName { get; init; }

    /// <summary>Gets which page to read, from 0; must be 0 when <see cref="PageSize"/> is 0.</summary>
    public int PageIndex { get; init; }

    /// <summary>Gets how many rows a page holds; 0 (the default) reads every row at once.</summary>
    public int PageSize { get; init; }
}
