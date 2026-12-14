// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.ChangeManagement;
using Community.NetBrain.Plugins;
using Community.NetBrain.Services;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>The one shape every long-running call shares: <see cref="NetBrainPollingOptions"/> and a resumable <c>WaitAsync</c>.</summary>
public sealed class PollingTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public void Options_refuse_an_interval_or_timeout_of_zero_or_less_but_take_an_infinite_timeout()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new NetBrainPollingOptions { Interval = TimeSpan.Zero });
        Assert.Throws<ArgumentOutOfRangeException>(() => new NetBrainPollingOptions { Timeout = TimeSpan.FromSeconds(-1) });

        NetBrainPollingOptions forever = new() { Timeout = Timeout.InfiniteTimeSpan };

        Assert.Equal(Timeout.InfiniteTimeSpan, forever.Timeout);
        Assert.Null(forever.Interval);
    }

    [Fact]
    public async Task A_plugin_run_started_elsewhere_is_waited_for_by_its_execution_id()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> states = new([-1, 4]);
        fake.On("GET", "/V1/CMDB/Plugin/Status/8565", _ =>
        {
            // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
            time.Advance(TimeSpan.FromSeconds(3));
            return FakeNetBrain.Ok("\"executionId\":\"8565\",\"status\":" + states.Dequeue());
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainPluginsClient plugins = (await client.GetServiceAsync<NetBrainR13Service>(Ct)).Plugins;

        NetBrainPluginRun run = await plugins.WaitAsync("8565", cancellationToken: Ct);

        Assert.Equal(new NetBrainPluginRun("8565", NetBrainPluginRunStatus.CompletedNormally), run);
        Assert.Equal(2, fake.Calls("GET", "/V1/CMDB/Plugin/Status/8565").Count);
    }

    [Fact]
    public async Task A_wait_times_out_after_the_caller_s_timeout_naming_the_work_and_its_last_state()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        fake.On("GET", "/V3/CM/Status/ex-1", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(20));
            return FakeNetBrain.Ok("\"taskStatus\":1,\"executionStatus\":[]");
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR12ChangeManagementClient cm = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ChangeManagement;

        TimeoutException timeout = await Assert.ThrowsAsync<TimeoutException>(
            () => cm.WaitAsync("ex-1", new() { Interval = TimeSpan.FromSeconds(20), Timeout = TimeSpan.FromMinutes(1) }, Ct));

        Assert.StartsWith("Change Management execution 'ex-1' was still ", timeout.Message, StringComparison.Ordinal);
        Assert.Equal(3, fake.Calls("GET", "/V3/CM/Status/ex-1").Count);
    }
}
