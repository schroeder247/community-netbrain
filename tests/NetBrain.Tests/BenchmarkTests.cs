// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.Benchmark;
using Community.NetBrain.Discovery;
using Community.NetBrain.Services;
using Community.NetBrain.Sites;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class BenchmarkTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static NetBrainBenchmarkTaskDefinition Nightly => new()
    {
        Name = "Nightly core",
        StartDate = new DateOnly(2026, 12, 14),
        Schedule = NetBrainDiscoverySchedule.Daily(1, new TimeOnly(2, 0)),
        Scope = NetBrainBenchmarkScope.DeviceGroups("Public/Core", "Private/Lab"),
    };

    private static string Run(string id, int status, bool finished) =>
        "{\"runId\":\"" + id + "\",\"startTime\":\"2026-12-11T02:00:00Z\"" + (finished ? ",\"endTime\":\"2026-12-11T02:10:00Z\"" : string.Empty)
        + ",\"status\":" + status + ",\"isFinished\":" + (finished ? "true" : "false") + "}";

    [Fact]
    public async Task A_new_task_is_sent_with_NetBrain_s_flag_names_including_isRecalculateSite()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Benchmark/Tasks", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainBenchmarkTaskDefinition task = Nightly with
        {
            TimeLimit = TimeSpan.FromMinutes(90.5),
            CliCommands = ["show version"],
            BuildIpv4Layer3Topology = true,
            BuildIpsecVpnTopology = false,
            RecalculateSites = true,
            RecalculateMplsVirtualRouteTables = true,
            BuildDefaultDeviceDataView = true,
            Enabled = false,
        };

        await (await client.GetServiceAsync(Ct)).Benchmark.CreateAsync(task, Ct);

        JsonElement body = JsonElement.Parse(fake.Calls("POST", "/V1/CMDB/Benchmark/Tasks").Single().Body);
        Assert.Equal(("Nightly core", "2026-12-14", "91"), (body.GetProperty("taskName").GetString(), body.GetProperty("startDate").GetString(), body.GetProperty("limitRunMins").GetString()));
        Assert.Equal("{\"scopeType\":\"deviceGroup\",\"scopes\":[\"Public/Core\",\"Private/Lab\"]}", body.GetProperty("deviceScope").GetRawText());
        Assert.Equal(("daily", "02:00:00"), (body.GetProperty("schedule").GetProperty("frequency").GetString(), body.GetProperty("schedule").GetProperty("startTime")[0].GetString()));
        Assert.True(body.GetProperty("isBuildIPv4L3Topo").GetBoolean());
        Assert.False(body.GetProperty("isBuildIPsecVPNTopology").GetBoolean());
        Assert.True(body.GetProperty("isRecalculateSite").GetBoolean());
        Assert.True(body.GetProperty("isRecalculateMPLSVirtualRouteTables").GetBoolean());
        Assert.True(body.GetProperty("isbuildDefaultDeviceDataView").GetBoolean());
        Assert.False(body.GetProperty("isEnable").GetBoolean());
        Assert.False(body.TryGetProperty("isBuildL2Topo", out _));
        Assert.False(body.TryGetProperty("newTaskName", out _));
    }

    [Fact]
    public async Task A_task_covering_every_device_sends_the_all_scope_without_paths()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Benchmark/Tasks", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();

        await (await client.GetServiceAsync(Ct)).Benchmark.CreateAsync(Nightly with { Scope = NetBrainBenchmarkScope.AllDevices }, Ct);

        Assert.Contains("\"deviceScope\":{\"scopeType\":\"all\"}", fake.Calls("POST", "/V1/CMDB/Benchmark/Tasks").Single().Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_new_task_without_its_schedule_is_refused_before_sending()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        await Assert.ThrowsAsync<ArgumentException>(() => service.Benchmark.CreateAsync(Nightly with { Schedule = null }, Ct));
        Assert.Empty(fake.Requests);
    }

    [Fact]
    public async Task R13_fields_are_refused_before_R13_and_sent_on_R13()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Benchmark/Tasks", _ => FakeNetBrain.Ok());
        await using NetBrainClient r12 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        await using NetBrainClient r13 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainBenchmarkTaskDefinition task = Nightly with
        {
            RetrieveData = ["config", "arpTable"],
            PluginStages =
            [
                new()
                {
                    ExecutionPoint = "AfterRetrieve",
                    Plugins = [new() { Path = "My Plugins/interface_capacity?domainId=d-1", Input = "threshold=80" }],
                    RunInParallel = true,
                },
            ],
        };

        await Assert.ThrowsAsync<NetBrainVersionException>(async () => await (await r12.GetServiceAsync(Ct)).Benchmark.CreateAsync(task, Ct));
        Assert.Empty(fake.Calls("POST", "/V1/CMDB/Benchmark/Tasks"));
        NetBrainR13Service service = await r13.GetServiceAsync<NetBrainR13Service>(Ct);
        await service.Benchmark.CreateAsync(task, Ct);

        JsonElement body = JsonElement.Parse(fake.Calls("POST", "/V1/CMDB/Benchmark/Tasks").Single().Body);
        Assert.Equal(["config", "arpTable"], body.GetProperty("retrieveData").EnumerateArray().Select(e => e.GetString()));
        Assert.Equal("{\"execPoint\":\"AfterRetrieve\",\"isParallel\":true,\"plugins\":[{\"path\":\"My Plugins/interface_capacity?domainId=d-1\",\"input\":\"threshold=80\",\"enabled\":true}]}",
            body.GetProperty("pluginExecPoints")[0].GetRawText());
    }

    [Fact]
    public async Task A_change_sends_only_what_it_sets_from_R10_1_and_the_whole_task_on_8x()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V1/CMDB/Benchmark/Tasks", _ => FakeNetBrain.Ok());
        await using NetBrainClient v8 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        await using NetBrainClient r11 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainBenchmarkTaskDefinition disable = new() { Name = "Nightly core", Enabled = false };

        await (await r11.GetServiceAsync(Ct)).Benchmark.UpdateAsync(disable, "Nightly core (old)", Ct);
        NetBrainService old = await v8.GetServiceAsync(Ct);
        await Assert.ThrowsAsync<ArgumentException>(() => old.Benchmark.UpdateAsync(disable, cancellationToken: Ct));
        await old.Benchmark.UpdateAsync(Nightly with { Enabled = false }, cancellationToken: Ct);

        IReadOnlyList<FakeNetBrain.Recorded> calls = fake.Calls("PUT", "/V1/CMDB/Benchmark/Tasks");
        Assert.Equal(2, calls.Count);
        Assert.Equal("{\"taskName\":\"Nightly core\",\"newTaskName\":\"Nightly core (old)\",\"isEnable\":false}", calls[0].Body);
        Assert.IsType<NetBrainV8BenchmarkClient>(old.Benchmark);
        Assert.Contains("\"deviceScope\":", calls[1].Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_task_is_deleted_run_and_read_by_its_name_in_the_path()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/Benchmark/Tasks/Nightly core", _ => FakeNetBrain.Ok());
        fake.On("POST", "/V1/CMDB/Benchmark/Tasks/Nightly core/Run", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/Benchmark/Tasks/Nightly core/Status", _ => FakeNetBrain.Ok("\"taskStatus\":11"));
        fake.On("GET", "/V1/CMDB/Benchmark/Tasks/Nightly core/Runs", _ => FakeNetBrain.Ok("\"runs\":[" + Run("r-1", 10, true) + "," + "{\"runId\":\"r-2\",\"status\":2,\"isFinished\":false,\"isStopByUser\":true}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainBenchmarkClient benchmark = (await client.GetServiceAsync(Ct)).Benchmark;

        await benchmark.StartAsync("Nightly core", Ct);
        NetBrainBenchmarkTaskStatus status = await benchmark.GetStatusAsync("Nightly core", Ct);
        IReadOnlyList<NetBrainBenchmarkRun> runs = await benchmark.GetRunsAsync("Nightly core", Ct);
        await benchmark.DeleteAsync("Nightly core", Ct);

        Assert.Equal(NetBrainBenchmarkTaskStatus.SucceededWithWarnings, status);
        Assert.Equal((new DateTimeOffset(2026, 12, 11, 2, 10, 0, TimeSpan.Zero), NetBrainBenchmarkTaskStatus.Succeeded), (runs[0].EndTime, runs[0].Status));
        Assert.Equal((null, NetBrainBenchmarkTaskStatus.Running, true), (runs[1].EndTime, runs[1].Status, runs[1].IsStoppedByUser));
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Benchmark/Tasks/Nightly core"));
    }

    [Fact]
    public async Task RunAndWait_answers_the_run_it_started_not_the_previous_one()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        // The previous run's Succeeded is still reported once after the start, while only the previous run is listed;
        // then the new run shows Running, and ends listed under its own id.
        Queue<int> states = new([10, 2, 10]);
        int runsAsked = 0;
        fake.On("GET", "/V1/CMDB/Benchmark/Tasks/nightly/Runs", _ => ++runsAsked <= 2
            ? FakeNetBrain.Ok("\"runs\":[" + Run("old", 10, true) + "]")
            : FakeNetBrain.Ok("\"runs\":[" + Run("old", 10, true) + "," + Run("new", 11, true) + "]"));
        fake.On("POST", "/V1/CMDB/Benchmark/Tasks/nightly/Run", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/Benchmark/Tasks/nightly/Status", _ =>
        {
            // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"taskStatus\":" + states.Dequeue());
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R11).Build();

        NetBrainBenchmarkRun run = await (await client.GetServiceAsync(Ct)).Benchmark.RunAndWaitAsync("nightly", cancellationToken: Ct);

        Assert.Equal(("new", NetBrainBenchmarkTaskStatus.SucceededWithWarnings), (run.RunId, run.Status));
        Assert.Equal(3, fake.Calls("GET", "/V1/CMDB/Benchmark/Tasks/nightly/Status").Count);
        Assert.Equal(3, runsAsked);
    }

    [Fact]
    public async Task RunAndWait_throws_when_the_new_run_failed()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        int runsAsked = 0;
        fake.On("GET", "/V1/CMDB/Benchmark/Tasks/nightly/Runs", _ => ++runsAsked == 1
            ? FakeNetBrain.Refuse(791006, "No run.")
            : FakeNetBrain.Ok("\"runs\":[" + Run("first", 20, true) + "]"));
        fake.On("POST", "/V1/CMDB/Benchmark/Tasks/nightly/Run", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/Benchmark/Tasks/nightly/Status", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"taskStatus\":20");
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainBenchmarkClient benchmark = (await client.GetServiceAsync(Ct)).Benchmark;

        NetBrainApiException failure = await Assert.ThrowsAsync<NetBrainApiException>(() => benchmark.RunAndWaitAsync("nightly", cancellationToken: Ct));

        Assert.Contains("Failed", failure.Message, StringComparison.Ordinal);
        Assert.Contains("first", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_run_s_result_devices_and_details_are_asked_with_the_sample_s_field_names_from_R10_1()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Benchmark/Result/DeviceList", _ => FakeNetBrain.Ok("\"devices\":[\"US-BOS-R1\",\"US-BOS-R2\"]"));
        fake.On("POST", "/V1/CMDB/Benchmark/Result/DeviceInfo", _ => FakeNetBrain.Ok("\"deviceInfos\":[{\"deviceId\":\"450b\",\"deviceName\":\"US-BOS-R2\",\"config\":\"Failed\","
            + "\"cliConfig\":null,\"bgpNbrTable\":\"N/A\",\"nctTable\":[{\"name\":\"GRE Tunnels\",\"status\":\"Succeed\"}],\"log\":\"timeout\",\"spendSecond\":54,\"deviceSubType\":2},"
            + "{\"deviceName\":\"US-BOS-R1\",\"spendSecond\":\"\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainR11Service service = await client.GetServiceAsync<NetBrainR11Service>(Ct);

        IReadOnlyList<string> devices = await service.Benchmark.GetResultDevicesAsync("Basic System Benchmark", "run-7", NetBrainBenchmarkResultFilter.RetrievalFailed, excludeDeviceGroup: "Public/Lab", cancellationToken: Ct);
        IReadOnlyList<NetBrainBenchmarkDeviceResult> details = await service.Benchmark.GetResultDetailsAsync("Basic System Benchmark", devices, cancellationToken: Ct);

        Assert.Equal("{\"task\":\"Basic System Benchmark\",\"runId\":\"run-7\",\"filterBy\":1,\"excludeDeviceGroup\":\"Public/Lab\"}", fake.Calls("POST", "/V1/CMDB/Benchmark/Result/DeviceList").Single().Body);
        Assert.Equal("{\"task\":\"Basic System Benchmark\",\"devices\":[\"US-BOS-R1\",\"US-BOS-R2\"]}", fake.Calls("POST", "/V1/CMDB/Benchmark/Result/DeviceInfo").Single().Body);
        NetBrainBenchmarkDeviceResult r2 = details[0];
        Assert.Null(details[1].Spent);
        Assert.Equal(("US-BOS-R2", "Failed", null, "N/A", "timeout", TimeSpan.FromSeconds(54)), (r2.DeviceName, r2.Configuration, r2.CliConfiguration, r2.BgpNeighborTable, r2.Log, r2.Spent));
        Assert.Equal(("GRE Tunnels", "Succeed"), (r2.NctTables.Single().Name, r2.NctTables.Single().Status));
        Assert.Equal(2, r2.AdditionalProperties["deviceSubType"].GetInt32());
    }

    [Fact]
    public async Task The_run_results_are_on_R11_s_client_and_not_on_8x()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient v8 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        await using NetBrainClient r13 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainService old = await v8.GetServiceAsync(Ct);
        NetBrainService newest = await r13.GetServiceAsync(Ct);

        Assert.IsNotType<NetBrainR11BenchmarkClient>(old.Benchmark, exactMatch: false);
        Assert.IsType<NetBrainR13BenchmarkClient>(newest.Benchmark);
        Assert.IsType<NetBrainR11BenchmarkClient>(newest.Benchmark, exactMatch: false);
    }

    [Fact]
    public async Task A_run_s_times_are_read_in_any_documented_form_and_an_unknown_one_is_null()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Benchmark/Tasks/nightly/Runs", _ => FakeNetBrain.Ok("""
            "runs":[{"runId":"r-1","startTime":"1/25/2019 2:31:35 PM","endTime":"","status":10,"isFinished":true},{"runId":"r-2","startTime":"not yet"}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        IReadOnlyList<NetBrainBenchmarkRun> runs = await (await client.GetServiceAsync(Ct)).Benchmark.GetRunsAsync("nightly", Ct);

        Assert.Equal((new DateTimeOffset(2019, 1, 25, 14, 31, 35, TimeSpan.Zero), (DateTimeOffset?)null), (runs[0].StartTime!.Value, runs[0].EndTime));
        Assert.Equal(("r-2", (DateTimeOffset?)null), (runs[1].RunId, runs[1].StartTime));
    }

    [Fact]
    public async Task A_task_handle_makes_no_call_until_asked_and_sends_its_name_to_each_call()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Benchmark/Tasks/Nightly core/Run", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/Benchmark/Tasks/Nightly core/Status", _ => FakeNetBrain.Ok("\"taskStatus\":2"));
        fake.On("GET", "/V1/CMDB/Benchmark/Tasks/Nightly core/Runs", _ => FakeNetBrain.Ok("\"runs\":[" + Run("r-1", 10, true) + "]"));
        fake.On("DELETE", "/V1/CMDB/Benchmark/Tasks/Nightly core", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);
        int before = fake.Requests.Count;

        NetBrainBenchmarkTaskClient nightly = netbrain.Benchmark["Nightly core"];

        Assert.Equal((before, "Nightly core", "Nightly core"), (fake.Requests.Count, nightly.Name, nightly.ToString()));
        Assert.IsNotType<NetBrainR11BenchmarkTaskClient>(nightly, exactMatch: false);
        Assert.Throws<ArgumentException>(() => netbrain.Benchmark[""]);
        await nightly.StartAsync(Ct);
        NetBrainBenchmarkTaskStatus status = await nightly.GetStatusAsync(Ct);
        IReadOnlyList<NetBrainBenchmarkRun> runs = await nightly.GetRunsAsync(Ct);
        await nightly.DeleteAsync(Ct);

        Assert.Equal((NetBrainBenchmarkTaskStatus.Running, "r-1"), (status, runs.Single().RunId));
        Assert.Single(fake.Calls("POST", "/V1/CMDB/Benchmark/Tasks/Nightly core/Run"));
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Benchmark/Tasks/Nightly core"));
    }

    [Fact]
    public async Task An_R11_task_handle_reads_its_run_results_by_its_name()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Benchmark/Result/DeviceList", _ => FakeNetBrain.Ok("\"devices\":[\"US-BOS-R1\"]"));
        fake.On("POST", "/V1/CMDB/Benchmark/Result/DeviceInfo", _ => FakeNetBrain.Ok("\"deviceInfos\":[{\"deviceName\":\"US-BOS-R1\",\"spendSecond\":3}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainR11Service netbrain = await client.GetServiceAsync<NetBrainR11Service>(Ct);
        int before = fake.Requests.Count;

        NetBrainR11BenchmarkTaskClient basic = netbrain.Benchmark["Basic System Benchmark"];
        NetBrainBenchmarkTaskClient same = ((NetBrainBenchmarkClient)netbrain.Benchmark)["Basic System Benchmark"];

        Assert.Equal(before, fake.Requests.Count);
        Assert.IsType<NetBrainR11BenchmarkTaskClient>(same);
        IReadOnlyList<string> devices = await basic.GetResultDevicesAsync(filter: NetBrainBenchmarkResultFilter.HostnameChanged, cancellationToken: Ct);
        IReadOnlyList<NetBrainBenchmarkDeviceResult> details = await basic.GetResultDetailsAsync(devices, "run-7", Ct);

        Assert.Equal("{\"task\":\"Basic System Benchmark\",\"filterBy\":3}", fake.Calls("POST", "/V1/CMDB/Benchmark/Result/DeviceList").Single().Body);
        Assert.Equal("{\"task\":\"Basic System Benchmark\",\"runId\":\"run-7\",\"devices\":[\"US-BOS-R1\"]}", fake.Calls("POST", "/V1/CMDB/Benchmark/Result/DeviceInfo").Single().Body);
        Assert.Equal(TimeSpan.FromSeconds(3), details.Single().Spent);
    }

    [Fact]
    public async Task A_site_scope_takes_site_paths_and_sends_them_as_text()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Benchmark/Tasks", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        await (await client.GetServiceAsync(Ct)).Benchmark.CreateAsync(Nightly with { Scope = NetBrainBenchmarkScope.Sites(new NetBrainSitePath("My Network/US/Boston")), TimeLimit = TimeSpan.FromSeconds(90) }, Ct);

        JsonElement body = JsonElement.Parse(fake.Calls("POST", "/V1/CMDB/Benchmark/Tasks").Single().Body);
        Assert.Equal("{\"scopeType\":\"site\",\"scopes\":[\"My Network/US/Boston\"]}", body.GetProperty("deviceScope").GetRawText());
        Assert.Equal("2", body.GetProperty("limitRunMins").GetString());
        Assert.Throws<ArgumentException>(() => NetBrainBenchmarkScope.Sites(default(NetBrainSitePath)));
    }
}
