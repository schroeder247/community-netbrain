// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Text.Json;
using Community.NetBrain.Topology;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>The topology and trigger cmdlets' typed parameters (ADR 0009): addresses, MACs, networks and durations from text.</summary>
public sealed class PathAndTopologyCommandTests
{
    private static async Task<SmaPowerShell> ScriptAsync(string script, NetBrainConnection connection)
    {
        SmaPowerShell shell = Shell();
        shell.AddCommand("Import-Module").AddParameter("Name", Path.Combine(Path.GetDirectoryName(typeof(NetBrainCmdlet).Assembly.Location)!, "Community.NetBrain.psd1"));
        await shell.InvokeAsync();
        shell.Commands.Clear();
        shell.AddScript(script).AddArgument(connection);
        return shell;
    }

    [Fact]
    public async Task A_MAC_and_a_LAN_segment_typed_as_text_are_sent_as_NetBrain_writes_them()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Topology/OneIPTable", "\"OneIPList\":[],\"paging\":{\"hasMore\":false}");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell rows = Command("Get-NBOneIpEntry", await ConnectAsync(client));
        rows.AddParameter("Mac", "00-50-56-a1-2b-3c").AddParameter("LanSegment", "10.1.1.0/24");

        await InvokeAsync(rows);

        Assert.False(rows.HadErrors, string.Join("; ", rows.Streams.Error));
        string query = Uri.UnescapeDataString(Assert.Single(server.Calls("GET", "/V1/CMDB/Topology/OneIPTable")).Query);
        Assert.Contains("mac=0050.56A1.2B3C", query, StringComparison.Ordinal);
        Assert.Contains("lan=10.1.1.0/24", query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_One_IP_row_piped_on_binds_its_address_to_the_switch_port_lookup()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Topology/OneIPTable", "\"OneIPList\":[{\"ip\":\"20.10.14.1\",\"mac\":\"0022.bdf8.19ff\",\"source\":\"ARP Table\"}],\"paging\":{\"hasMore\":false}");
        server.Answer("GET", "/V1/CMDB/Topology/Devices/20.10.14.1/ConnectedSwitchPort", "\"hostname\":\"US-BOS-SW3\",\"interface\":\"Ethernet0\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = await ScriptAsync("param($c) Get-NBOneIpEntry 20.10.14.1 -Connection $c | Get-NBDeviceConnectedSwitchPort -Connection $c", await ConnectAsync(client));

        PSObject[] output = await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        NetBrainConnectedSwitchPort port = (NetBrainConnectedSwitchPort)Assert.Single(output).BaseObject;
        Assert.Equal((IPAddress.Parse("20.10.14.1"), "US-BOS-SW3"), (port.EndSystem, port.Hostname));
    }

    [Fact]
    public async Task A_trigger_s_map_is_made_from_a_hashtable_and_its_wait_takes_hours_by_its_old_name()
    {
        using ModuleServer server = new();
        server.Reply("POST", "/V1/Triggers/Run", "{\"mapId\":\"m-1\",\"mapName\":\"SW4\",\"mapType\":1}");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = await ScriptAsync(
            "param($c) Invoke-NBTrigger stub1 -TenantId t-1 -DomainId d-1 -User netops -MaxWaitingHours 2 -Map ([Community.NetBrain.Triggers.NetBrainTriggerSiteMap]@{ Device = 'SW4' }) -Confirm:$false -Connection $c",
            await ConnectAsync(client));

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        JsonElement body = JsonElement.Parse(server.Body("POST", "/V1/Triggers/Run"));
        Assert.Equal(2, body.GetProperty("basic_setting").GetProperty("stub_setting").GetProperty("max_waiting_hours").GetInt32());
        Assert.Equal("SW4", body.GetProperty("map_setting").GetProperty("map_device_sitemap_para").GetProperty("device").GetString());
    }

    [Fact]
    public async Task A_topology_build_waits_with_a_poll_interval_in_seconds_and_a_timeout_with_units()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/CMDB/Topology/Tasks/L3", "\"taskId\":\"tb-1\"");
        server.Answer("GET", "/V1/CMDB/Topology/Tasks/tb-1/Status", "\"status\":\"finished\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell build = Command("Start-NBTopologyBuild", await ConnectAsync(client));
        build.AddParameter("Topology", "Layer3").AddParameter("Wait").AddParameter("PollIntervalSec", 1).AddParameter("Timeout", "5m").AddParameter("Confirm", false);

        PSObject[] output = await InvokeAsync(build);

        Assert.False(build.HadErrors, string.Join("; ", build.Streams.Error));
        Assert.Equal("tb-1", Assert.Single(output).BaseObject);
        Assert.Single(server.Calls("GET", "/V1/CMDB/Topology/Tasks/tb-1/Status"));
    }
}
