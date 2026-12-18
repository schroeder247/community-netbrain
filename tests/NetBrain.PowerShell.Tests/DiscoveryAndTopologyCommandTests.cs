// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Discovery;
using Community.NetBrain.Topology;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class DiscoveryAndTopologyCommandTests
{
    [Fact]
    public async Task A_discovery_s_live_access_log_is_read_for_the_piped_addresses()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Discovery/Tasks/Nightly/LiveAccessLog", "\"liveLogs\":[{\"mgmtIP\":\"10.1.1.1\",\"livelog\":\"SSH login failed\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("Get-NBDiscoveryLiveLog", connection);
        shell.AddParameter("Task", "Nightly");

        PSObject[] output = await InvokeAsync(shell, new NetBrainDiscoveryResult { ManagementIp = "10.1.1.1" });

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        NetBrainDiscoveryLiveLog log = Assert.IsType<NetBrainDiscoveryLiveLog>(Assert.Single(output).BaseObject);
        Assert.Equal("SSH login failed", log.Log);
        Assert.Contains("ips=10.1.1.1", Assert.Single(server.Calls("GET", "/V1/CMDB/Discovery/Tasks/Nightly/LiveAccessLog")).Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Neighbors_are_read_on_R11_and_leaving_out_shared_links_is_one_version_error()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Topology/Devices/Neighbors", "\"topology\":[{\"hostname\":\"core1\",\"neighbors\":[{\"interface\":\"e0/0\",\"connected_device\":{\"nbr_device\":\"core2\",\"nbr_intf\":\"e0/1\"}}]}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R11);
        NetBrainConnection connection = await ConnectAsync(client);

        using SmaPowerShell plain = Command("Get-NBNeighbor", connection);
        plain.AddParameter("Hostname", new[] { "core1" });
        PSObject[] output = await InvokeAsync(plain);
        using SmaPowerShell excluding = Command("Get-NBNeighbor", connection);
        excluding.AddParameter("Hostname", new[] { "core1" }).AddParameter("ExcludeSharedLink");
        await InvokeAsync(excluding);

        Assert.False(plain.HadErrors, string.Join("; ", plain.Streams.Error));
        Assert.Equal("core2", Assert.IsType<NetBrainNeighbor>(Assert.Single(output).BaseObject).NeighborDevice);
        Assert.StartsWith("NetBrainRefused.NotSupported", Assert.Single(excluding.Streams.Error).FullyQualifiedErrorId, StringComparison.Ordinal);
        Assert.Single(server.Calls("GET", "/V1/CMDB/Topology/Devices/Neighbors"));
    }

    [Fact]
    public async Task Hostnames_piped_as_text_are_asked_for_their_neighbors_in_one_call()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Topology/Devices/Neighbors", "\"topology\":[]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Get-NBNeighbor", await ConnectAsync(client));

        await InvokeAsync(shell, "core1", "core2");

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        string query = Assert.Single(server.Calls("GET", "/V1/CMDB/Topology/Devices/Neighbors")).Query;
        Assert.Contains("core1", query, StringComparison.Ordinal);
        Assert.Contains("core2", query, StringComparison.Ordinal);
    }
}
