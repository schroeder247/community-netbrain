// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Topology;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>Commands that write a stream as it arrives, and the map export that writes a file.</summary>
public sealed class StreamCommandTests
{
    [Fact]
    public async Task A_device_table_is_read_in_pages_with_a_repeated_header_numbered()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Devices/DeviceTableData", "\"columns\":[\"Dest.Addr\",\"Mask\",\"Mask\"],\"rows\":[[\"0.0.0.0\",0,1],[\"10.0.0.0\",8,9]],\"isAllLoaded\":true");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell paged = Command("Get-NBDeviceDataTable", connection);
        paged.AddParameter("Hostname", "core1").AddParameter("Table", "routeTable").AddParameter("PageSize", 2);
        using SmaPowerShell whole = Command("Get-NBDeviceDataTable", connection);
        whole.AddParameter("Hostname", "core1").AddParameter("Table", "routeTable");

        PSObject[] rows = await InvokeAsync(paged);
        PSObject[] all = await InvokeAsync(whole);

        Assert.Equal(2, rows.Length);
        Assert.Equal(["Dest.Addr", "Mask", "Mask (2)"], rows[1].Properties.Select(p => p.Name));
        Assert.Equal(("10.0.0.0", 9), ((string)rows[1].Properties["Dest.Addr"].Value, Convert.ToInt32(rows[1].Properties["Mask (2)"].Value, System.Globalization.CultureInfo.InvariantCulture)));
        Assert.Equal(2, all.Length);
        IReadOnlyList<ModuleCall> calls = server.Calls("GET", "/V1/CMDB/Devices/DeviceTableData");
        Assert.Contains("pageSize=2", calls[0].Query, StringComparison.Ordinal);
        Assert.Contains("pageSize=0", calls[1].Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Neighbors_of_piped_devices_are_asked_for_once_and_written_as_they_arrive()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Topology/Devices/Neighbors", "\"topology\":[{\"hostname\":\"core1\",\"neighbors\":[{\"interface\":\"e0/0\",\"topology\":\"L3_Topo_Type\",\"connected_device\":{\"nbr_device\":\"core2\",\"nbr_intf\":\"e0/1\"}}]}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        using SmaPowerShell neighbors = Command("Get-NBNeighbor", await ConnectAsync(client));

        PSObject[] found = await InvokeAsync(neighbors, new { Hostname = new[] { "core1" } });

        NetBrainNeighbor neighbor = (NetBrainNeighbor)Assert.Single(found).BaseObject;
        Assert.Equal(("core1", "core2"), (neighbor.Device, neighbor.NeighborDevice));
        Assert.Single(server.Calls("GET", "/V1/CMDB/Topology/Devices/Neighbors"));
    }

    [Fact]
    public async Task A_map_is_exported_to_a_file_and_a_refused_export_leaves_none()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Maps", "\"fileData\":\"" + Convert.ToBase64String("PK-map"u8.ToArray()) + "\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        string folder = Directory.CreateTempSubdirectory("nb-map-").FullName;
        try
        {
            string file = Path.Combine(folder, "core.xmap");
            using SmaPowerShell export = Command("Export-NBMap", connection);
            export.AddParameter("Url", new Uri("https://netbrain.test/map.html?id=1")).AddParameter("Path", file).AddParameter("Confirm", false);

            PSObject[] written = await InvokeAsync(export);

            Assert.Equal(file, ((FileInfo)Assert.Single(written).BaseObject).FullName);
            Assert.Equal("PK-map", await File.ReadAllTextAsync(file, Ct));
            Assert.Equal([Path.GetFileName(file)], Directory.GetFiles(folder).Select(Path.GetFileName));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
