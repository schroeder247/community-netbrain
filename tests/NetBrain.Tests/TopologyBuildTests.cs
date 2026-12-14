// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Topology;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class TopologyBuildTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(NetBrainServiceVersion.V8, NetBrainTopologyType.Layer2, "/V1/CMDB/Topology/Tasks/L2")]
    [InlineData(NetBrainServiceVersion.R11, NetBrainTopologyType.Layer3, "/V1/CMDB/Topology/Tasks/L3")]
    [InlineData(NetBrainServiceVersion.R13, NetBrainTopologyType.Layer3, "/V1/CMDB/Topology/Tasks/L3")]
    public async Task A_build_is_started_at_its_layer_s_path_in_every_family(NetBrainServiceVersion family, NetBrainTopologyType topology, string path)
    {
        using FakeNetBrain fake = new();
        fake.On("POST", path, _ => FakeNetBrain.Ok("\"taskId\":\"ae33ffb1\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(family).Build();

        string taskId = await (await client.GetServiceAsync(Ct)).Topology.StartBuildAsync(topology, Ct);

        Assert.Equal("ae33ffb1", taskId);
        Assert.Single(fake.Calls("POST", path));
    }

    [Fact]
    public async Task A_topology_NetBrain_does_not_build_on_request_is_refused_before_sending()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTopologyClient topology = (await client.GetServiceAsync(Ct)).Topology;

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => topology.StartBuildAsync(NetBrainTopologyType.Ipv6Layer3, Ct));
        Assert.Empty(fake.Requests);
    }

    [Theory]
    [InlineData("\"finished\"", NetBrainTopologyBuildStatus.Finished)]
    [InlineData("\"Running\"", NetBrainTopologyBuildStatus.Running)]
    [InlineData("2", NetBrainTopologyBuildStatus.Finished)]
    [InlineData("\"queued\"", NetBrainTopologyBuildStatus.Unknown)]
    public async Task A_build_s_state_is_read_as_the_sample_s_word_or_the_table_s_code(string status, NetBrainTopologyBuildStatus expected)
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Topology/Tasks/t-1/Status", _ => FakeNetBrain.Ok("\"status\":" + status));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        Assert.Equal(expected, await (await client.GetServiceAsync(Ct)).Topology.GetBuildStatusAsync("t-1", Ct));
    }

    [Fact]
    public async Task RunBuildAndWait_waits_through_a_task_not_started_yet_until_it_finishes()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<(System.Net.HttpStatusCode, string)> states = new([
            FakeNetBrain.Refuse(791006, "Topo build task with Id: t-9 does not exist.  or this task is not started yet!"),
            FakeNetBrain.Ok("\"status\":\"running\""),
            FakeNetBrain.Ok("\"status\":\"finished\""),
        ]);
        fake.On("POST", "/V1/CMDB/Topology/Tasks/L2", _ => FakeNetBrain.Ok("\"taskId\":\"t-9\""));
        fake.On("GET", "/V1/CMDB/Topology/Tasks/t-9/Status", _ =>
        {
            // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
            time.Advance(TimeSpan.FromSeconds(10));
            return states.Dequeue();
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R11).Build();

        string taskId = await (await client.GetServiceAsync(Ct)).Topology.RunBuildAndWaitAsync(NetBrainTopologyType.Layer2, cancellationToken: Ct);

        Assert.Equal("t-9", taskId);
        Assert.Equal(3, fake.Calls("GET", "/V1/CMDB/Topology/Tasks/t-9/Status").Count);
    }

    [Fact]
    public async Task RunBuildAndWait_gives_up_at_its_timeout()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Topology/Tasks/L3", _ => FakeNetBrain.Ok("\"taskId\":\"t-3\""));
        fake.On("GET", "/V1/CMDB/Topology/Tasks/t-3/Status", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(30));
            return FakeNetBrain.Ok("\"status\":\"running\"");
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTopologyClient topology = (await client.GetServiceAsync(Ct)).Topology;

        await Assert.ThrowsAsync<TimeoutException>(() => topology.RunBuildAndWaitAsync(NetBrainTopologyType.Layer3, TimeSpan.FromSeconds(30), TimeSpan.FromMinutes(2), Ct));

        Assert.Equal(4, fake.Calls("GET", "/V1/CMDB/Topology/Tasks/t-3/Status").Count);
    }
}
