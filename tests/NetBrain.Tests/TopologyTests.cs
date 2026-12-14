// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Net.NetworkInformation;
using Community.NetBrain.Services;
using Community.NetBrain.Topology;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class TopologyTests
{
    private const string Neighbors = "/V1/CMDB/Topology/Devices/Neighbors";
    private const string OneIp = "/V1/CMDB/Topology/OneIPTable";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>One <c>topology</c> entry per device, each with one L3 neighbor named after it.</summary>
    private static (HttpStatusCode, string) Entries(IEnumerable<string> hostnames) => FakeNetBrain.Ok("\"topology\":["
        + string.Join(",", hostnames.Select(h => "{\"hostname\":\"" + h + "\",\"neighbors\":[{\"interface\":\"e0/0\",\"topology\":\"L3_Topo_Type\",\"connected_device\":{\"nbr_device\":\"" + h + "-peer\",\"nbr_intf\":\"e0/1\"}}]}"))
        + "]");

    private static int Number(FakeNetBrain.Recorded call, string name) => int.Parse(Assert.Single(call.QueryValues(name)), System.Globalization.CultureInfo.InvariantCulture);

    [Fact]
    public async Task Neighbors_of_more_than_100_devices_are_asked_for_100_at_a_time_and_none_is_lost()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Neighbors, call => Entries(call.QueryValues("hostname")));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        string[] hostnames = [.. Enumerable.Range(1, 130).Select(i => "sw" + i)];

        IReadOnlyList<NetBrainNeighbor> neighbors = await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).Topology.GetNeighborsAsync(hostnames, cancellationToken: Ct);

        Assert.Equal(hostnames, neighbors.Select(n => n.Device));
        Assert.Equal(("sw130-peer", NetBrainTopologyName.Layer3), (neighbors[^1].NeighborDevice, neighbors[^1].Topology));
        IReadOnlyList<FakeNetBrain.Recorded> calls = fake.Calls("GET", Neighbors);
        Assert.Equal([100, 30], calls.Select(c => c.QueryValues("hostname").Count));
        Assert.All(calls, c => Assert.Equal((0, 100), (Number(c, "skip"), Number(c, "limit"))));
        Assert.Equal(["1", "2"], calls[0].QueryValues("topoType"));
    }

    [Fact]
    public async Task A_server_that_answers_50_devices_a_page_is_paged_on_until_every_device_is_answered()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Neighbors, call => Entries(call.QueryValues("hostname").Skip(Number(call, "skip")).Take(50)));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        string[] hostnames = [.. Enumerable.Range(1, 100).Select(i => "dev" + i)];

        IReadOnlyList<NetBrainNeighbor> neighbors = await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).Topology.GetNeighborsAsync(hostnames, [NetBrainTopologyType.Layer2], Ct);

        Assert.Equal(hostnames, neighbors.Select(n => n.Device));
        Assert.Equal([0, 50], fake.Calls("GET", Neighbors).Select(c => Number(c, "skip")));
    }

    [Fact]
    public async Task A_name_NetBrain_does_not_know_ends_the_paging_at_the_first_page_that_adds_nothing()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Neighbors, call => Number(call, "skip") == 0 ? Entries(["core1", "core2"]) : Entries([]));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        IReadOnlyList<NetBrainNeighbor> neighbors = await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).Topology.GetNeighborsAsync(["core1", "core2", "nosuch"], cancellationToken: Ct);

        Assert.Equal(["core1", "core2"], neighbors.Select(n => n.Device));
        Assert.Equal([0, 2], fake.Calls("GET", Neighbors).Select(c => Number(c, "skip")));
    }

    [Fact]
    public async Task A_server_that_ignores_skip_is_asked_once_more_and_no_device_is_answered_twice()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Neighbors, _ => Entries(["core1"]));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        IReadOnlyList<NetBrainNeighbor> neighbors = await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).Topology.GetNeighborsAsync(["core1", "core2"], cancellationToken: Ct);

        Assert.Equal(["core1"], neighbors.Select(n => n.Device));
        Assert.Equal(2, fake.Calls("GET", Neighbors).Count);
    }

    [Fact]
    public async Task The_One_IP_table_is_paged_by_index_when_the_server_answers_no_cursor_as_R12_0_does()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Topology/OneIPTable", call =>
        {
            int begin = call.QueryValues("beginIndex") is [string b] ? int.Parse(b, System.Globalization.CultureInfo.InvariantCulture) : 0;
            string entries = string.Join(",", Enumerable.Range(begin, begin == 0 ? 10 : 3).Select(i => "{\"ip\":\"10.0.0." + i + "\"}"));
            return FakeNetBrain.Ok("\"OneIPList\":[" + entries + "]");
        });
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR12Service r12 = await client.GetServiceAsync<NetBrainR12Service>(Ct);

        List<NetBrainOneIpEntry> rows = await r12.Topology.EnumerateOneIpTableAsync(new NetBrainOneIpQuery { PageSize = 10 }, Ct).ToListAsync(Ct);

        Assert.Equal(13, rows.Count);
        Assert.Equal([[], ["10"]], fake.Calls("GET", "/V1/CMDB/Topology/OneIPTable").Select(c => c.QueryValues("beginIndex")));
    }

    [Fact]
    public async Task A_One_IP_row_reads_its_address_network_MAC_time_and_source_typed_and_what_is_empty_as_none()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", OneIp, _ => FakeNetBrain.Ok("\"OneIPList\":["
            + "{\"lanSegment\":\"20.10.14.0/24\",\"ip\":\"20.10.14.1\",\"mac\":\"0022.bdf8.19ff\",\"gateway\":\"NBLEAF-2.Vlan53\",\"updateTime\":\"2025-05-12T20:52:13Z\",\"source\":\"Device Interface\"},"
            + "{\"lanSegment\":\"\",\"ip\":\"\",\"mac\":\"\",\"updateTime\":\"\",\"source\":\"\"},"
            + "{\"ip\":\"123.20.1.11\",\"mac\":\"AABB.CC80.1300\",\"updateTime\":\"2/1/2019 7:13:05 PM\",\"source\":\"Learned Elsewhere\"}],"
            + "\"paging\":{\"limit\":100,\"hasMore\":false}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainR12Service r12 = await client.GetServiceAsync<NetBrainR12Service>(Ct);

        List<NetBrainOneIpEntry> rows = await r12.Topology.EnumerateOneIpTableAsync(IPAddress.Parse("20.10.14.1"), Ct).ToListAsync(Ct);

        Assert.Equal((IPAddress.Parse("20.10.14.1"), IPNetwork.Parse("20.10.14.0/24"), PhysicalAddress.Parse("00-22-BD-F8-19-FF")), (rows[0].Ip, rows[0].LanSegment, rows[0].Mac));
        Assert.Equal((new DateTimeOffset(2025, 5, 12, 20, 52, 13, TimeSpan.Zero), NetBrainOneIpSource.DeviceInterface, "NBLEAF-2.Vlan53"), (rows[0].UpdateTime, rows[0].Source, rows[0].Gateway));
        Assert.Null(rows[1].Ip);
        Assert.Null(rows[1].LanSegment);
        Assert.Null(rows[1].Mac);
        Assert.Null(rows[1].UpdateTime);
        Assert.Equal(default, rows[1].Source);
        Assert.Equal((new DateTimeOffset(2019, 2, 1, 19, 13, 5, TimeSpan.Zero), "Learned Elsewhere"), (rows[2].UpdateTime, rows[2].Source.ToString()));
        Assert.Equal(PhysicalAddress.Parse("AA-BB-CC-80-13-00"), rows[2].Mac);
        Assert.Equal(["20.10.14.1"], Assert.Single(fake.Calls("GET", OneIp)).QueryValues("ip"));
    }

    [Fact]
    public async Task A_One_IP_query_sends_its_network_its_MAC_as_NetBrain_writes_it_and_its_source()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", OneIp, _ => FakeNetBrain.Ok("\"OneIPList\":[],\"paging\":{\"hasMore\":false}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainR12Service r12 = await client.GetServiceAsync<NetBrainR12Service>(Ct);
        NetBrainOneIpQuery query = new() { LanSegment = IPNetwork.Parse("10.1.1.0/24"), Mac = PhysicalAddress.Parse("00-50-56-A1-2B-3C"), Source = NetBrainOneIpSource.ArpTable };

        await r12.Topology.EnumerateOneIpTableAsync(query, Ct).ToListAsync(Ct);
        await r12.Topology.EnumerateOneIpTableAsync(PhysicalAddress.Parse("0050.56a1.2b3c"), Ct).ToListAsync(Ct);

        IReadOnlyList<FakeNetBrain.Recorded> calls = fake.Calls("GET", OneIp);
        Assert.Equal(["10.1.1.0/24"], calls[0].QueryValues("lan"));
        Assert.Equal(["0050.56A1.2B3C"], calls[0].QueryValues("mac"));
        Assert.Equal(["ARP Table"], calls[0].QueryValues("source"));
        Assert.Empty(calls[0].QueryValues("ip"));
        Assert.Equal(["0050.56A1.2B3C"], calls[1].QueryValues("mac"));
        Assert.Empty(calls[1].QueryValues("source"));
    }

    [Fact]
    public void A_One_IP_source_and_a_topology_name_keep_text_no_page_lists_and_compare_ignoring_case()
    {
        NetBrainOneIpSource elsewhere = new("Learned Elsewhere");

        Assert.Equal(NetBrainOneIpSource.ArpTable, NetBrainOneIpSource.Parse("arp table"));
        Assert.Equal(NetBrainOneIpSource.ArpTable.GetHashCode(), NetBrainOneIpSource.Parse("ARP TABLE").GetHashCode());
        Assert.Equal(("ARP Table", "NDP & MAC table", "Learned Elsewhere"), (NetBrainOneIpSource.ArpTable.ToString(), NetBrainOneIpSource.NdpAndMacTable.ToString(), elsewhere.ToString()));
        Assert.True(elsewhere != NetBrainOneIpSource.Auto && elsewhere == new NetBrainOneIpSource("learned elsewhere"));
        Assert.Equal(string.Empty, default(NetBrainOneIpSource).ToString());
        Assert.False(NetBrainOneIpSource.TryParse(" ", out _));
        Assert.Throws<FormatException>(() => NetBrainOneIpSource.Parse(string.Empty));
        Assert.Throws<ArgumentException>(() => new NetBrainOneIpSource(string.Empty));
        Assert.Equal(NetBrainTopologyName.Layer3, Parse<NetBrainTopologyName>("l3_topo_type"));
        Assert.Equal(("L2_Overlay_Topo_Type", "VPN_Topo_Type"), (NetBrainTopologyName.Layer2Overlay.ToString(), NetBrainTopologyName.Vpn.ToString()));
        Assert.Equal("IPv4 L3 Topo", Parse<NetBrainTopologyName>("IPv4 L3 Topo").ToString());
    }

    [Fact]
    public async Task The_switch_port_of_an_address_is_asked_by_its_text_and_Find_is_null_where_NetBrain_finds_no_switch()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Topology/Devices/10.8.1.25/ConnectedSwitchPort", _ => FakeNetBrain.Ok("\"hostname\":\"US-BOS-SW3\",\"interface\":\"Ethernet0\""));
        fake.On("GET", "/V1/CMDB/Topology/Devices/192.168.28.204/ConnectedSwitchPort", _ => FakeNetBrain.Refuse(792011, "Cannot find the connected switches by the input IP address."));
        fake.On("GET", "/V1/CMDB/Topology/Devices/10.9.9.9/ConnectedSwitchPort", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTopologyClient topology = (await client.GetServiceAsync(Ct)).Topology;

        NetBrainConnectedSwitchPort port = await topology.GetConnectedSwitchPortAsync(IPAddress.Parse("10.8.1.25"), Ct);

        Assert.Equal((IPAddress.Parse("10.8.1.25"), "US-BOS-SW3", "Ethernet0"), (port.EndSystem, port.Hostname, port.Interface));
        Assert.Equal(port, await topology.FindConnectedSwitchPortAsync(IPAddress.Parse("10.8.1.25"), Ct));
        Assert.Null(await topology.FindConnectedSwitchPortAsync(IPAddress.Parse("192.168.28.204"), Ct));
        Assert.Null(await topology.FindConnectedSwitchPortAsync(IPAddress.Parse("10.9.9.9"), Ct));
        NetBrainApiException refused = await Assert.ThrowsAsync<NetBrainApiException>(() => topology.GetConnectedSwitchPortAsync(IPAddress.Parse("192.168.28.204"), Ct));
        NetBrainNotFoundException none = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => topology.GetConnectedSwitchPortAsync(IPAddress.Parse("10.9.9.9"), Ct));
        Assert.Equal(792011, refused.StatusCode);
        Assert.Contains("10.9.9.9", none.Message, StringComparison.Ordinal);
    }

    private static T Parse<T>(string text)
        where T : IParsable<T> => T.Parse(text, null);
}
