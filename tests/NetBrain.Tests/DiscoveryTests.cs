// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Discovery;
using Community.NetBrain.Services;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class DiscoveryTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task RunAndWait_does_not_take_the_previous_run_s_outcome_for_this_one_s()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        // The last run's Succeeded is still reported once after the start, then the new run shows Running, then ends.
        Queue<int> states = new([10, 2, 2, 11]);
        fake.On("POST", "/V1/CMDB/Discovery/Tasks/nightly/Run", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/nightly/Status", _ =>
        {
            // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"taskStatus\":" + states.Dequeue());
        });
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/nightly/Results", _ => FakeNetBrain.Ok("\"devices\":[{\"mgmtIP\":\"10.0.0.1\",\"hostname\":\"r1\",\"telnetSSH\":\"Success\",\"frontServerOrGroupId\":\"fs1\"}]"));
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();

        IReadOnlyList<NetBrainDiscoveryResult> results = await (await client.GetServiceAsync(Ct)).Discovery.RunAndWaitAsync("nightly", cancellationToken: Ct);

        Assert.Equal(4, fake.Calls("GET", "/V1/CMDB/Discovery/Tasks/nightly/Status").Count);
        Assert.Equal(("r1", "Success", "fs1"), (results.Single().Hostname, results.Single().TelnetSsh, results.Single().FrontServer));
    }

    [Fact]
    public async Task Removing_seeds_sends_a_delete_never_an_add()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/Discovery/Tasks/nightly/Seeds", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        await (await client.GetServiceAsync(Ct)).Discovery.RemoveSeedsAsync("nightly", ["10.0.0.1", "10.0.0.2"], Ct);

        Assert.Empty(fake.Calls("POST", "/V1/CMDB/Discovery/Tasks/nightly/Seeds"));
        Assert.Equal(["10.0.0.1", "10.0.0.2"], fake.Calls("DELETE", "/V1/CMDB/Discovery/Tasks/nightly/Seeds").Single().QueryValues("ips"));
    }

    [Fact]
    public async Task A_seed_s_secrets_are_sent_with_NetBrain_s_field_names_but_never_printed()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Discovery/Tasks/nightly/Seeds", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDiscoverySeed seed = new("10.0.0.1") { CliType = NetBrainCliType.Ssh, UserName = "netops", Password = "pw1", PrivilegeUserName = "en", PrivilegePassword = "pw2", SnmpCommunity = "c0mm" };

        await (await client.GetServiceAsync(Ct)).Discovery.AddSeedsAsync("nightly", [seed], Ct);

        string body = fake.Calls("POST", "/V1/CMDB/Discovery/Tasks/nightly/Seeds").Single().Body;
        Assert.Contains("\"mgmtIP\":\"10.0.0.1\"", body, StringComparison.Ordinal);
        Assert.Contains("\"privilegeUsername\":\"en\"", body, StringComparison.Ordinal);
        Assert.Contains("\"snmpCommunityString\":\"c0mm\"", body, StringComparison.Ordinal);
        Assert.Contains("\"cliType\":1", body, StringComparison.Ordinal);
        Assert.DoesNotContain("pw1", seed.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("c0mm", seed.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_task_s_dates_and_schedule_are_written_the_same_in_every_culture()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Discovery/Tasks", _ => FakeNetBrain.Ok("\"taskID\":\"t-1\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDiscoveryTaskDefinition task = new("Weekly core", new DateOnly(2026, 12, 14), new DateOnly(2027, 12, 31),
            NetBrainDiscoverySchedule.Weekly(1, [DayOfWeek.Monday, DayOfWeek.Thursday], new TimeOnly(2, 30)));

        string id = await (await client.GetServiceAsync(Ct)).Discovery.CreateAsync(task, Ct);

        string body = fake.Calls("POST", "/V1/CMDB/Discovery/Tasks").Single().Body;
        Assert.Equal("t-1", id);
        Assert.Contains("\"startDate\":\"2026-12-14\"", body, StringComparison.Ordinal);
        Assert.Contains("\"schedule\":{\"frequency\":\"weekly\",\"interval\":\"1\",\"startTime\":[\"02:30:00\"],\"weekday\":[1,4],\"dayOfMonth\":\"\",\"months\":[]}", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Removing_no_seeds_is_refused_before_anything_is_sent_since_NetBrain_would_remove_them_all()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        await Assert.ThrowsAsync<ArgumentException>(async () => await service.Discovery.RemoveSeedsAsync("nightly", [], Ct));

        Assert.DoesNotContain(fake.Requests, r => r.Method == "DELETE");
    }

    [Fact]
    public async Task Removing_every_seed_is_its_own_call_with_no_address()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/Discovery/Tasks/nightly/Seeds", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        await (await client.GetServiceAsync(Ct)).Discovery.RemoveAllSeedsAsync("nightly", Ct);

        Assert.Empty(fake.Calls("DELETE", "/V1/CMDB/Discovery/Tasks/nightly/Seeds").Single().QueryValues("ips"));
    }
}
