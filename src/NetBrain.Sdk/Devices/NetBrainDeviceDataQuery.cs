// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
namespace Community.NetBrain.Devices;

/// <summary>
/// Represents which current-baseline data of which device to read (<c>GET /V1/CMDB/Devices/DeviceRawData</c>). Name the
/// device by <see cref="Hostname"/>, <see cref="ManagementIp"/> or both.
/// </summary>
public sealed record NetBrainDeviceDataQuery
{
    /// <summary>Gets what to read.</summary>
    public required NetBrainDeviceDataKind Kind { get; init; }

    /// <summary>Gets the device's hostname.</summary>
    public string? Hostname { get; init; }

    /// <summary>Gets the device's management IP address.</summary>
    public IPAddress? ManagementIp { get; init; }

    /// <summary>
    /// Gets the table to read, for <see cref="NetBrainDeviceDataKind.DataTable"/>: a system table (<c>routeTable</c>,
    /// <c>arpTable</c>, <c>macTable</c>, <c>cdpTable</c>, <c>stpTable</c>, <c>bgpNbrTable</c>) or an NCT table's own name.
    /// </summary>
    public string? TableName { get; init; }

    /// <summary>Gets the VRF, for the tables that have one.</summary>
    public string? Vrf { get; init; }

    /// <summary>Gets the CLI command, for <see cref="NetBrainDeviceDataKind.CommandOutput"/>; matched exactly (<c>sh ver</c> is not <c>show version</c>).</summary>
    public string? Command { get; init; }
}
