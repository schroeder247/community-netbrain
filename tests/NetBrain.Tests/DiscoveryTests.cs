// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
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
        NetBrainDiscoverySeed seed = new() { ManagementIp = "10.0.0.1", CliType = NetBrainCliType.Ssh, UserName = "netops", Password = "pw1", PrivilegeUserName = "en", PrivilegePassword = "pw2", SnmpCommunity = "c0mm" };

        await (await client.GetServiceAsync(Ct)).Discovery.AddSeedsAsync("nightly", [seed], Ct);

        string body = fake.Calls("POST", "/V1/CMDB/Discovery/Tasks/nightly/Seeds").Single().Body;
        Assert.Contains("\"mgmtIP\":\"10.0.0.1\"", body, StringComparison.Ordinal);
        Assert.Contains("\"privilegeUsername\":\"en\"", body, StringComparison.Ordinal);
        Assert.Contains("\"snmpCommunityString\":\"c0mm\"", body, StringComparison.Ordinal);
        Assert.Contains("\"cliType\":1", body, StringComparison.Ordinal);
        Assert.DoesNotContain("pw1", seed.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("c0mm", seed.ToString(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(NetBrainServiceVersion.V8, true, false)]
    [InlineData(NetBrainServiceVersion.R11, true, false)]
    [InlineData(NetBrainServiceVersion.R12, true, true)]
    [InlineData(NetBrainServiceVersion.R13, false, true)]
    public async Task A_seed_s_front_server_goes_by_the_name_each_family_documents(NetBrainServiceVersion family, bool alias, bool id)
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Discovery/Tasks/nightly/Seeds", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(family).Build();

        await (await client.GetServiceAsync(Ct)).Discovery.AddSeedsAsync("nightly", [new NetBrainDiscoverySeed { ManagementIp = "10.0.0.1", FrontServerOrGroupId = "fs-1" }], Ct);

        string body = fake.Calls("POST", "/V1/CMDB/Discovery/Tasks/nightly/Seeds").Single().Body;
        Assert.Equal(alias, body.Contains("\"frontServerOrGroupAlias\":\"fs-1\"", StringComparison.Ordinal));
        Assert.Equal(id, body.Contains("\"frontServerOrGroupId\":\"fs-1\"", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_task_s_dates_and_schedule_are_written_the_same_in_every_culture()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Discovery/Tasks", _ => FakeNetBrain.Ok("\"taskID\":\"t-1\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDiscoveryTaskDefinition task = new()
        {
            Name = "Weekly core",
            StartDate = new DateOnly(2026, 12, 14),
            EndDate = new DateOnly(2027, 12, 31),
            Schedule = NetBrainDiscoverySchedule.Weekly(1, [DayOfWeek.Monday, DayOfWeek.Thursday], new TimeOnly(2, 30)),
        };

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

    [Fact]
    public async Task A_task_s_next_run_and_last_run_span_are_read_in_the_documented_forms_and_nothing_else_is_lost()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Discovery/Tasks", _ => FakeNetBrain.Ok("""
            "tasks":[{"id":"t-1","name":"Weekly","enable":true,"lastStatus":"","lastRunSpan":"00:00:00","curStatus":"Not Started","nextRunTime":"1/30/2019,2:00:00 PM","frequency":"Weekly"},
              {"id":"t-2","name":"Once","lastRunSpan":75,"nextRunTime":"1/2/3000,12:00:00 AM"},
              {"id":"t-3","name":"Odd","lastRunSpan":"","nextRunTime":"soon"}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        IReadOnlyList<NetBrainDiscoveryTask> tasks = await (await client.GetServiceAsync(Ct)).Discovery.GetAllAsync(Ct);

        Assert.Equal((TimeSpan.Zero, new DateTimeOffset(2019, 1, 30, 14, 0, 0, TimeSpan.Zero)), (tasks[0].LastRunSpan!.Value, tasks[0].NextRunTime!.Value));
        Assert.Equal(("Not Started", NetBrainDiscoveryFrequency.Weekly, "Weekly"), (tasks[0].CurrentStatus, tasks[0].Frequency, tasks[0].Frequency.ToString()));
        Assert.Equal(default, tasks[1].Frequency);
        Assert.Equal((TimeSpan.FromSeconds(75), new DateTimeOffset(3000, 1, 2, 0, 0, 0, TimeSpan.Zero)), (tasks[1].LastRunSpan!.Value, tasks[1].NextRunTime!.Value));
        Assert.Equal(("Odd", (TimeSpan?)null, (DateTimeOffset?)null), (tasks[2].Name, tasks[2].LastRunSpan, tasks[2].NextRunTime));
    }

    [Fact]
    public async Task Results_and_live_logs_read_management_addresses_and_are_asked_for_by_address()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/nightly/Results", _ => FakeNetBrain.Ok("\"devices\":[{\"mgmtIP\":\"123.20.1.3\",\"source\":\"Scan 123.20.1.3/32\"},{\"mgmtIP\":\"\"}]"));
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/nightly/LiveAccessLog", _ => FakeNetBrain.Ok("\"liveLogs\":[{\"mgmtIP\":\"10.1.14.2\",\"livelog\":\"12:08:56 Ping\"},{\"livelog\":\"none\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDiscoveryClient discovery = (await client.GetServiceAsync(Ct)).Discovery;

        IReadOnlyList<NetBrainDiscoveryResult> results = await discovery.GetResultsAsync("nightly", [IPAddress.Parse("123.20.1.3"), IPAddress.Parse("10.1.1.1")], Ct);
        IReadOnlyList<NetBrainDiscoveryLiveLog> logs = await discovery.GetLiveAccessLogAsync("nightly", cancellationToken: Ct);

        Assert.Equal([IPAddress.Parse("123.20.1.3"), null], results.Select(r => r.ManagementIp));
        Assert.Equal("Scan 123.20.1.3/32", results[0].Source);
        Assert.Equal([IPAddress.Parse("10.1.14.2"), null], logs.Select(l => l.ManagementIp));
        Assert.Equal(["123.20.1.3", "10.1.1.1"], fake.Calls("GET", "/V1/CMDB/Discovery/Tasks/nightly/Results").Single().QueryValues("ips"));
        Assert.Empty(fake.Calls("GET", "/V1/CMDB/Discovery/Tasks/nightly/LiveAccessLog").Single().QueryValues("ips"));
    }

    [Fact]
    public async Task A_task_handle_makes_no_call_until_asked_and_sends_its_key_to_each_call()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Discovery/Tasks/Nightly/Seeds", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/Nightly/Seeds", _ => FakeNetBrain.Ok("\"IPs\":[\"10.1.13.2\",\"10.1.4.0/24\"]"));
        fake.On("DELETE", "/V1/CMDB/Discovery/Tasks/Nightly/Seeds", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/Nightly/Status", _ => FakeNetBrain.Ok("\"taskStatus\":2"));
        fake.On("POST", "/V1/CMDB/Discovery/Tasks/Nightly/Run", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/Discovery/Tasks/Nightly", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);
        int before = fake.Requests.Count;

        NetBrainDiscoveryTaskClient nightly = netbrain.Discovery["Nightly"];

        Assert.Equal((before, "Nightly", "Nightly"), (fake.Requests.Count, nightly.IdOrName, nightly.ToString()));
        Assert.Throws<ArgumentException>(() => netbrain.Discovery[" "]);
        await nightly.AddSeedsAsync(["10.1.13.2", "10.1.4.0/24"], Ct);
        IReadOnlyList<string> seeds = await nightly.GetSeedsAsync(Ct);
        await nightly.RemoveSeedsAsync(["10.1.13.2"], Ct);
        NetBrainDiscoveryTaskStatus status = await nightly.GetStatusAsync(Ct);
        await nightly.StartAsync(Ct);
        await nightly.DeleteAsync(Ct);

        Assert.Equal("{\"seeds\":[{\"mgmtIP\":\"10.1.13.2\"},{\"mgmtIP\":\"10.1.4.0/24\"}]}", fake.Calls("POST", "/V1/CMDB/Discovery/Tasks/Nightly/Seeds").Single().Body);
        Assert.Equal(["10.1.13.2", "10.1.4.0/24"], seeds);
        Assert.Equal(NetBrainDiscoveryTaskStatus.Running, status);
        Assert.Equal(["10.1.13.2"], fake.Calls("DELETE", "/V1/CMDB/Discovery/Tasks/Nightly/Seeds").Single().QueryValues("ips"));
        Assert.Single(fake.Calls("POST", "/V1/CMDB/Discovery/Tasks/Nightly/Run"));
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Discovery/Tasks/Nightly"));
    }

    [Fact]
    public async Task A_task_NetBrain_does_not_list_is_null_to_Find_and_an_error_to_Get_and_one_it_lists_is_found_by_id_or_name()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Discovery/Tasks", _ => FakeNetBrain.Ok("\"tasks\":[{\"id\":\"e86e\",\"name\":\"Scheduled System Discovery\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);

        Assert.Null(await netbrain.Discovery["Ghost"].FindAsync(Ct));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => netbrain.Discovery["Ghost"].GetAsync(Ct));
        Assert.Contains("Ghost", missing.Message, StringComparison.Ordinal);
        Assert.Equal("Scheduled System Discovery", (await netbrain.Discovery["e86e"].GetAsync(Ct)).Name);
        Assert.Equal("e86e", (await netbrain.Discovery.FindAsync("Scheduled System Discovery", Ct))!.Id);
    }

    [Fact]
    public void A_frequency_is_its_text_whatever_its_case_and_one_NetBrain_adds_later_is_kept()
    {
        NetBrainDiscoveryFrequency later = NetBrainDiscoveryFrequency.Parse("Fortnightly");

        Assert.Equal(["once", "hourly", "daily", "weekly", "monthly"], new[] { NetBrainDiscoveryFrequency.Once, NetBrainDiscoveryFrequency.Hourly, NetBrainDiscoveryFrequency.Daily, NetBrainDiscoveryFrequency.Weekly, NetBrainDiscoveryFrequency.Monthly }.Select(f => f.ToString()));
        Assert.True(new NetBrainDiscoveryFrequency("Once") == NetBrainDiscoveryFrequency.Once);
        Assert.Equal(NetBrainDiscoveryFrequency.Once.GetHashCode(), new NetBrainDiscoveryFrequency("ONCE").GetHashCode());
        Assert.Equal("Fortnightly", later.ToString());
        Assert.True(later != NetBrainDiscoveryFrequency.Weekly);
        Assert.Equal(string.Empty, default(NetBrainDiscoveryFrequency).ToString());
        Assert.False(NetBrainDiscoveryFrequency.TryParse(" ", out _));
        Assert.Throws<FormatException>(() => NetBrainDiscoveryFrequency.Parse(""));
    }
}
