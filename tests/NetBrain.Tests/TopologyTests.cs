// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.Services;
using Community.NetBrain.Topology;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class TopologyTests
{
    private const string Neighbors = "/V1/CMDB/Topology/Devices/Neighbors";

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
        Assert.Equal("sw130-peer", neighbors[^1].NeighborDevice);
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

    [Theory]
    [InlineData(NetBrainServiceVersion.V8)]
    [InlineData(NetBrainServiceVersion.R11)]
    public async Task Neighbors_are_read_before_R12_in_the_version_1_form_without_filterBus(NetBrainServiceVersion version)
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Neighbors, call => Entries(call.QueryValues("hostname")));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(version).Build();

        IReadOnlyList<NetBrainNeighbor> neighbors = await (await client.GetServiceAsync(Ct)).Topology.GetNeighborsAsync(["core1"], cancellationToken: Ct);

        Assert.Equal("core1-peer", Assert.Single(neighbors).NeighborDevice);
        FakeNetBrain.Recorded call = Assert.Single(fake.Calls("GET", Neighbors));
        Assert.Equal(["1"], call.QueryValues("version"));
        Assert.Empty(call.QueryValues("filterBus"));
    }

    [Fact]
    public async Task R12_can_leave_out_neighbors_on_a_shared_link()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Neighbors, call => Entries(call.QueryValues("hostname")));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).Topology.GetNeighborsAsync(["core1"], null, excludeSharedLinks: true, Ct);

        Assert.Equal(["true"], Assert.Single(fake.Calls("GET", Neighbors)).QueryValues("filterBus"));
    }

    [Fact]
    public async Task On_8x_the_One_IP_table_is_asked_for_once_without_paging_and_its_codes_are_read()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Topology/OneIPTable", _ => FakeNetBrain.Ok("\"OneIPList\":["
            + string.Join(",", Enumerable.Range(0, 10).Select(i => "{\"ip\":\"10.0.0." + i + "\",\"userFlag\":6,\"switchType\":1009,\"serverType\":2}")) + "]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        List<NetBrainOneIpEntry> rows = await (await client.GetServiceAsync(Ct)).Topology.EnumerateOneIpTableAsync(new NetBrainOneIpQuery { PageSize = 10 }, Ct).ToListAsync(Ct);

        Assert.Equal(10, rows.Count);
        Assert.Equal((6, 1009, 2), (rows[0].UserFlag, rows[0].SwitchType, rows[0].ServerType));
        FakeNetBrain.Recorded call = Assert.Single(fake.Calls("GET", "/V1/CMDB/Topology/OneIPTable"));
        Assert.Empty(call.QueryValues("count"));
        Assert.Empty(call.QueryValues("beginIndex"));
    }

    [Fact]
    public async Task On_R11_the_One_IP_table_is_paged_by_index_and_its_VLAN_group_read()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Topology/OneIPTable", call =>
        {
            int begin = call.QueryValues("beginIndex") is [string b] ? int.Parse(b, System.Globalization.CultureInfo.InvariantCulture) : 0;
            string entries = string.Join(",", Enumerable.Range(begin, begin == 0 ? 10 : 2).Select(i => "{\"ip\":\"10.0.0." + i + "\",\"vlanGroup\":\"g1\"}"));
            return FakeNetBrain.Ok("\"OneIPList\":[" + entries + "]");
        });
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();

        List<NetBrainOneIpEntry> rows = await (await client.GetServiceAsync(Ct)).Topology.EnumerateOneIpTableAsync(new NetBrainOneIpQuery { PageSize = 10 }, Ct).ToListAsync(Ct);

        Assert.Equal(12, rows.Count);
        Assert.Equal("g1", rows[^1].VlanGroup);
    }

    [Fact]
    public async Task On_R11_a_One_IP_server_that_ignores_count_is_read_once_not_forever()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Topology/OneIPTable", _ =>
            FakeNetBrain.Ok("\"OneIPList\":[" + string.Join(",", Enumerable.Range(0, 25).Select(i => "{\"ip\":\"10.0.0." + i + "\"}")) + "]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();

        List<NetBrainOneIpEntry> rows = await (await client.GetServiceAsync(Ct)).Topology.EnumerateOneIpTableAsync(new NetBrainOneIpQuery { PageSize = 10 }, Ct).Take(100).ToListAsync(Ct);

        Assert.Equal(25, rows.Count);
        Assert.Single(fake.Calls("GET", "/V1/CMDB/Topology/OneIPTable"));
    }
}
