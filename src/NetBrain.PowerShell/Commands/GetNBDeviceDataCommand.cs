// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using Community.NetBrain.Devices;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a device's configuration, a data table or a CLI command's output from the current baseline.</para>
/// <para type="description">The configuration unless -Table or -Command says otherwise. NetBrain has the data only once a benchmark retrieved it; a command matches exactly ('sh ver' is not 'show version').</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceData", DefaultParameterSetName = "Configuration")]
[OutputType(typeof(NetBrainDeviceData))]
public sealed class GetNBDeviceDataCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The device's hostname.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    public string? Hostname { get; set; }

    /// <summary><para type="description">The device's management IP address.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    [Alias("Ip", "MgmtIp")]
    public IPAddress? ManagementIp { get; set; }

    /// <summary><para type="description">Reads the configuration file (the default).</para></summary>
    [Parameter(ParameterSetName = "Configuration")]
    public SwitchParameter Configuration { get; set; }

    /// <summary><para type="description">Reads this data table: routeTable, arpTable, macTable, cdpTable, stpTable, bgpNbrTable or an NCT table's name.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "Table")]
    [Alias("TableName")]
    public string Table { get; set; } = string.Empty;

    /// <summary><para type="description">The VRF, for the tables that have one.</para></summary>
    [Parameter(ParameterSetName = "Table")]
    public string? Vrf { get; set; }

    /// <summary><para type="description">Reads this CLI command's output.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "Command")]
    public string Command { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainDeviceDataQuery query = ParameterSetName switch
        {
            "Table" => new() { Kind = NetBrainDeviceDataKind.DataTable, TableName = Table, Vrf = Vrf },
            "Command" => new() { Kind = NetBrainDeviceDataKind.CommandOutput, Command = Command },
            _ => new() { Kind = NetBrainDeviceDataKind.Configuration },
        };
        query = query with { Hostname = Hostname, ManagementIp = ManagementIp };
        _ = TryWrite(ct => Service.Devices.GetDataAsync(query, ct), Hostname ?? ManagementIp?.ToString());
    }
}
