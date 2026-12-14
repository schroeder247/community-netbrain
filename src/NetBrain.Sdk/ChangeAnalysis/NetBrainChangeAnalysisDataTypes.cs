// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeAnalysis;

/// <summary>The data type codes a Change Analysis report covers, as the page's table lists them.</summary>
public static class NetBrainChangeAnalysisDataTypes
{
    /// <summary>Configuration files.</summary>
    public const string Configuration = "config/config";

    /// <summary>The route table.</summary>
    public const string RouteTable = "sysTable/routeTable";

    /// <summary>The ARP table.</summary>
    public const string ArpTable = "sysTable/arpTable";

    /// <summary>The MAC table.</summary>
    public const string MacTable = "sysTable/macTable";

    /// <summary>The NDP table (CDP and LLDP neighbors).</summary>
    public const string NdpTable = "sysTable/cdpTable";

    /// <summary>The STP table.</summary>
    public const string StpTable = "sysTable/stpTable";

    /// <summary>The BGP advertised-route table.</summary>
    public const string BgpAdvertisedRouteTable = "sysTable/bgpNbrTable";

    /// <summary>Answers the code of a NetBrain table, such as <c>BGP Neighbors</c> or <c>NAT Table</c>.</summary>
    /// <param name="tableName">The table's name.</param>
    /// <returns>The code, <c>nctTable/</c> and the name.</returns>
    public static string Table(string tableName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tableName);
        return "nctTable/" + tableName;
    }
}
