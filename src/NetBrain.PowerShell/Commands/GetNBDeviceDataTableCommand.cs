// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a device's data table from the current baseline, one object per row (R12.1 and later).</para>
/// <para type="description">Each row's properties are the table's columns. Name the device by -Hostname or -ManagementIp; with devices from the pipeline, name the table too (-Table arpTable), as a first unnamed value would be taken for the hostname.</para>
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

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Get-NBDeviceDataTable") is not { } r12) return;
        NetBrainDeviceTableQuery query = new() { TableName = Table, Hostname = Hostname, ManagementIp = ManagementIp, Vrf = Vrf, SubTableName = SubTable };
        _ = TryWriteEach(async ct => Rows(await r12.Devices.GetTableDataAsync(query, ct).ConfigureAwait(false)), target: Hostname ?? ManagementIp?.ToString());
    }

    private static IReadOnlyList<PSObject> Rows(NetBrainDeviceDataTable table)
    {
        // A header that repeats gets a number, as a property name must be unique.
        List<string> names = [];
        foreach (string column in table.Columns)
        {
            string name = column;
            for (int n = 2; names.Contains(name, StringComparer.OrdinalIgnoreCase); n++) name = column + " (" + n.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")";
            names.Add(name);
        }
        return [.. table.Rows.Select(row =>
        {
            PSObject result = new();
            for (int i = 0; i < names.Count; i++) result.Properties.Add(new PSNoteProperty(names[i], i < row.Count ? NetBrainPowerShellJson.ToPowerShell(row[i]) : null));
            return result;
        })];
    }
}
