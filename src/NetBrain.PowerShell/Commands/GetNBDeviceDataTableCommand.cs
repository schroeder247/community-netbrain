// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Text.Json;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a device's data table from the current baseline, one object per row (R12.1 and later).</para>
/// <para type="description">Each row's properties are the table's columns. Name the device by -Hostname or -ManagementIp; with devices from the pipeline, name the table too (-Table arpTable), as a first unnamed value would be taken for the hostname. Every row is read in one call unless -PageSize asks for pages, which are then written as they arrive.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceDataTable")]
[OutputType(typeof(PSObject))]
public sealed class GetNBDeviceDataTableCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The device's hostname.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    public string? Hostname { get; set; }

    /// <summary><para type="description">The device's management IP address.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    [Alias("Ip", "MgmtIp")]
    public IPAddress? ManagementIp { get; set; }

    /// <summary><para type="description">The table: routeTable, arpTable, macTable, cdpTable, stpTable, bgpNbrTable or an NCT table's name.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    [Alias("TableName")]
    public string Table { get; set; } = string.Empty;

    /// <summary><para type="description">The VRF, for the tables that have one.</para></summary>
    [Parameter]
    public string? Vrf { get; set; }

    /// <summary><para type="description">The sub-table of an NCT table.</para></summary>
    [Parameter]
    [Alias("SubTableName")]
    public string? SubTable { get; set; }

    /// <summary><para type="description">How many rows to read per call; every row in one call when left out.</para></summary>
    [Parameter]
    [ValidateRange(1, 100000)]
    public int? PageSize { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Get-NBDeviceDataTable") is not { } r12) return;
        NetBrainDeviceTableQuery query = new() { TableName = Table, Hostname = Hostname, ManagementIp = ManagementIp, Vrf = Vrf, SubTableName = SubTable, PageSize = PageSize ?? 0 };
        NetBrainR12DevicesClient devices = r12.Devices;
        _ = TryStream(ct => devices.EnumerateTableRowsAsync(query, ct).Select(Row), Hostname ?? ManagementIp?.ToString());
    }

    private static PSObject Row(IReadOnlyList<KeyValuePair<string, JsonElement>> cells)
    {
        // A header that repeats gets a number, as a property name must be unique.
        PSObject result = new();
        foreach (KeyValuePair<string, JsonElement> cell in cells)
        {
            string name = cell.Key;
            for (int n = 2; result.Properties[name] is not null; n++) name = cell.Key + " (" + n.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")";
            result.Properties.Add(new PSNoteProperty(name, NetBrainPowerShellJson.ToPowerShell(cell.Value)));
        }
        return result;
    }
}
