// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.Metrics;
using Community.NetBrain.AuditLogs;
using Community.NetBrain.Benchmark;
using Community.NetBrain.Discovery;
using Community.NetBrain.Events;
using Community.NetBrain.Plugins;
using Community.NetBrain.Services;
using Community.NetBrain.Telemetry;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>The <c>WatchAsync</c> methods: polling that reports only what is new or changed, and the counters they feed.</summary>
public sealed class WatchTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string Event(string id, int count, bool open = true) =>
        "{\"eventId\":\"" + id + "\",\"device\":\"NY-core\",\"event\":\"Interface is down.\",\"lastTime\":\"2026-12-18T10:0" + count + ":00Z\",\"count\":" + count
        + ",\"acknowledged\":false,\"status\":" + (open ? "true" : "false") + ",\"taskType\":3}";

    [Fact]
    public void Options_refuse_an_interval_of_zero_or_less()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new NetBrainWatchOptions { Interval = TimeSpan.Zero });
        Assert.Null(new NetBrainWatchOptions().Since);
    }

    [Fact]
    public async Task An_Event_Console_watch_takes_a_baseline_then_reports_new_and_changed_events_once_each_with_their_level()
    {
        FakeTimeProvider time = new(new DateTimeOffset(2026, 12, 18, 12, 0, 0, TimeSpan.Zero));
        using FakeNetBrain fake = new();
        int errorPolls = 0;
        fake.On("GET", "/V1/CMDB/EventConsole", call =>
        {
            if (call.QueryValues("eventLevel").Single() != "2") return FakeNetBrain.Ok("\"content\":[]");
            time.Advance(TimeSpan.FromSeconds(30));
            return ++errorPolls switch
            {
                1 => FakeNetBrain.Ok("\"content\":[" + Event("e-1", 1) + "]"),
                2 => FakeNetBrain.Ok("\"content\":[" + Event("e-1", 1) + "]"),
                3 => FakeNetBrain.Ok("\"content\":[" + Event("e-1", 2) + "," + Event("e-2", 1) + "]"),
                _ => FakeNetBrain.Ok("\"content\":[" + Event("e-1", 2, open: false) + "," + Event("e-2", 1) + "]"),
            };
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainEventConsoleClient console = (await client.GetServiceAsync(Ct)).EventConsole;
        using MetricCollector events = new("netbrain.events");

        List<NetBrainEvent> seen = await console.WatchAsync(new() { Levels = [NetBrainEventLevel.Warning, NetBrainEventLevel.Error] }, cancellationToken: Ct).Take(3).ToListAsync(Ct);

        Assert.Equal([("e-1", 2, true), ("e-2", 1, true), ("e-1", 2, false)], seen.Select(e => (e.EventId, e.Count ?? 0, e.Open ?? false)));
        Assert.All(seen, e => Assert.Equal(NetBrainEventLevel.Error, e.Level));
        FakeNetBrain.Recorded first = fake.Calls("GET", "/V1/CMDB/EventConsole")[0];
        Assert.Equal(("1", "2026-12-17T12:00:00.000Z"), (first.QueryValues("eventLevel").Single(), first.QueryValues("startTime").Single()));
        Assert.Equal(8, fake.Calls("GET", "/V1/CMDB/EventConsole").Count);
        Assert.Equal(3, events.Total);
        Assert.Equal("Error", events.Tags("netbrain.event.level").Distinct().Single());
        Assert.Equal("Monitor", events.Tags("netbrain.event.task_type").Distinct().Single());
    }

    [Fact]
    public async Task An_Event_Console_watch_since_a_time_reports_what_is_already_there_and_a_single_level_call_names_its_level()
    {
        FakeTimeProvider time = new(new DateTimeOffset(2026, 12, 18, 12, 0, 0, TimeSpan.Zero));
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/EventConsole", _ => FakeNetBrain.Ok("\"content\":[" + Event("e-1", 1) + "]"));
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainEventConsoleClient console = (await client.GetServiceAsync(Ct)).EventConsole;

        NetBrainEvent first = await console.WatchAsync(new() { Levels = [NetBrainEventLevel.Warning] }, new() { Since = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero) }, Ct).FirstAsync(Ct);
        IReadOnlyList<NetBrainEvent> listed = await console.ListAsync(new() { Levels = [NetBrainEventLevel.Information] }, Ct);
        IReadOnlyList<NetBrainEvent> mixed = await console.ListAsync(cancellationToken: Ct);

        Assert.Equal(("e-1", NetBrainEventLevel.Warning), (first.EventId, first.Level));
        Assert.Equal("2026-12-01T00:00:00.000Z", fake.Calls("GET", "/V1/CMDB/EventConsole")[0].QueryValues("startTime").Single());
        Assert.Equal(NetBrainEventLevel.Information, listed[0].Level);
        Assert.Null(mixed[0].Level);
    }

    [Fact]
    public async Task An_audit_log_watch_reports_each_new_entry_once_reading_back_ten_minutes_each_poll()
    {
        FakeTimeProvider time = new(new DateTimeOffset(2026, 12, 18, 12, 0, 0, TimeSpan.Zero));
        using FakeNetBrain fake = new();
        static string Entry(string user, string at) => "{\"time\":\"" + at + "\",\"userName\":\"" + user + "\",\"module\":\"Login\",\"message\":\"Logged in\",\"ipAddress\":\"10.0.0.9\"}";
        int polls = 0;
        fake.On("GET", "/V1/CMDB/AuditLogs", _ =>
        {
            time.Advance(TimeSpan.FromMinutes(1));
            return ++polls switch
            {
                1 => FakeNetBrain.Ok("\"auditLogs\":[" + Entry("old", "2026-12-18T11:55:00Z") + "]"),
                2 => FakeNetBrain.Ok("\"auditLogs\":[" + Entry("old", "2026-12-18T11:55:00Z") + "," + Entry("ana", "2026-12-18T12:00:30Z") + "]"),
                _ => FakeNetBrain.Ok("\"auditLogs\":[" + Entry("ana", "2026-12-18T12:00:30Z") + "," + Entry("bo", "2026-12-18T12:01:30Z") + "]"),
            };
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainAuditLogsClient logs = (await client.GetServiceAsync(Ct)).AuditLogs;
        using MetricCollector entries = new("netbrain.audit_log.entries");

        List<NetBrainAuditLog> seen = await logs.WatchAsync(new() { Modules = ["Login"] }, new() { Interval = TimeSpan.FromMinutes(1) }, Ct).Take(2).ToListAsync(Ct);

        Assert.Equal(["ana", "bo"], seen.Select(e => e.UserName));
        IReadOnlyList<FakeNetBrain.Recorded> calls = fake.Calls("GET", "/V1/CMDB/AuditLogs");
        Assert.Equal(("2026-12-18T11:50:00.000Z", "2026-12-18T12:00:00.000Z"), (calls[0].QueryValues("From").Single(), calls[0].QueryValues("To").Single()));
        Assert.Equal("2026-12-18T11:50:00.000Z", calls[1].QueryValues("From").Single());
        Assert.Equal(["Login"], calls[2].QueryValues("modules"));
        Assert.Equal(2, entries.Total);
    }

    [Fact]
    public async Task A_discovery_run_is_started_and_followed_line_by_line_to_each_device_s_outcome_failures_included()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        const string Task = "/V1/CMDB/Discovery/Tasks/nightly";
        Queue<int> states = new([2, 2, 10]);
        Queue<string> logs = new(["Ping 10.0.0.1\\nSNMP", "Ping 10.0.0.1\\nSNMP ok\\nCLI", "Ping 10.0.0.1\\nSNMP ok\\nCLI failed"]);
        fake.On("POST", Task + "/Run", _ => FakeNetBrain.Ok());
        fake.On("GET", Task + "/Status", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"taskStatus\":" + states.Dequeue());
        });
        fake.On("GET", Task + "/LiveAccessLog", _ => FakeNetBrain.Ok("\"liveLogs\":[{\"mgmtIP\":\"10.0.0.1\",\"livelog\":\"" + logs.Dequeue() + "\"}]"));
        fake.On("GET", Task + "/Results", _ => FakeNetBrain.Ok("\"devices\":[{\"mgmtIP\":\"10.0.0.1\",\"hostname\":\"r1\",\"ping\":\"Succeeded\",\"config\":\"Failed\",\"telnetSSH\":\"failed\"},"
            + "{\"mgmtIP\":\"10.0.0.2\",\"hostname\":\"r2\",\"ping\":\"Succeeded\",\"config\":\"Succeeded\",\"telnetSSH\":\"Succeeded\"}]"));
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDiscoveryClient discovery = (await client.GetServiceAsync(Ct)).Discovery;
        using MetricCollector devices = new("netbrain.discovery.devices");

        List<NetBrainDiscoveryUpdate> updates = await discovery.RunAndWatchAsync("nightly", cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal(
            ["Running", "10.0.0.1: Ping 10.0.0.1", "10.0.0.1: SNMP ok", "Succeeded", "10.0.0.1: CLI failed", "10.0.0.1 Configuration, CliAccess", "10.0.0.2 None"],
            updates.Select(u => u switch
            {
                NetBrainDiscoveryStatusChange s => s.Status.ToString(),
                NetBrainDiscoveryLogLine l => l.ManagementIp + ": " + l.Text,
                NetBrainDiscoveryDeviceOutcome d => d.Result.ManagementIp + " " + d.Result.Failures,
                _ => "?",
            }));
        Assert.All(updates, u => Assert.Equal("nightly", u.Task));
        Assert.Single(fake.Calls("POST", Task + "/Run"));
        Assert.Equal(2, devices.Total);
        Assert.Equal(["failed", "succeeded"], devices.Tags("netbrain.discovery.outcome").Order());
    }

    [Fact]
    public async Task A_discovery_watch_follows_runs_it_did_not_start_and_reports_outcomes_only_for_runs_it_saw_running()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        const string Task = "/V1/CMDB/Discovery/Tasks/nightly";
        Queue<int> states = new([10, 10, 10, 2, 11]);
        fake.On("GET", Task + "/Status", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"taskStatus\":" + states.Dequeue());
        });
        fake.On("GET", Task + "/LiveAccessLog", _ => FakeNetBrain.Ok("\"liveLogs\":[]"));
        fake.On("GET", Task + "/Results", _ => FakeNetBrain.Ok("\"devices\":[{\"mgmtIP\":\"10.0.0.1\",\"ping\":\"Failed\"}]"));
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainDiscoveryClient discovery = (await client.GetServiceAsync(Ct)).Discovery;

        List<NetBrainDiscoveryUpdate> updates = await discovery.WatchAsync("nightly", cancellationToken: Ct).Take(4).ToListAsync(Ct);

        Assert.Equal([NetBrainDiscoveryTaskStatus.Succeeded, NetBrainDiscoveryTaskStatus.Running, NetBrainDiscoveryTaskStatus.SucceededWithWarnings],
            updates.OfType<NetBrainDiscoveryStatusChange>().Select(s => s.Status));
        Assert.Equal(NetBrainDiscoveryChecks.Ping, Assert.IsType<NetBrainDiscoveryDeviceOutcome>(updates[3]).Result.Failures);
        Assert.Empty(fake.Calls("POST", Task + "/Run"));
        Assert.Single(fake.Calls("GET", Task + "/Results"));
    }

    [Fact]
    public void Log_lines_wait_for_their_line_break_until_the_run_ends_and_a_log_that_restarted_is_read_whole()
    {
        Dictionary<string, string> known = [];
        DateTimeOffset now = DateTimeOffset.UnixEpoch;
        NetBrainDiscoveryLiveLog Log(string text) => new() { ManagementIp = "10.0.0.1", Log = text };

        Assert.Equal(["a"], NetBrainDiscoveryClient.NewLines("t", now, [Log("a\r\nb")], known, flush: false).Select(l => l.Text));
        Assert.Empty(NetBrainDiscoveryClient.NewLines("t", now, [Log("a\r\nb")], known, flush: false));
        Assert.Equal(["b"], NetBrainDiscoveryClient.NewLines("t", now, [Log("a\r\nb")], known, flush: true).Select(l => l.Text));
        Assert.Equal(["x", "y"], NetBrainDiscoveryClient.NewLines("t", now, [Log("x\ny\n")], known, flush: false).Select(l => l.Text));
    }

    [Fact]
    public async Task A_benchmark_watch_reports_runs_as_they_start_and_end_and_counts_those_that_ended()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        static string Run(string id, int status, bool finished) =>
            "{\"runId\":\"" + id + "\",\"startTime\":\"2026-12-11T02:00:00Z\",\"status\":" + status + ",\"isFinished\":" + (finished ? "true" : "false") + "}";
        int polls = 0;
        fake.On("GET", "/V1/CMDB/Benchmark/Tasks/Daily/Runs", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(30));
            return ++polls switch
            {
                1 => FakeNetBrain.Ok("\"runs\":[" + Run("old", 10, true) + "]"),
                2 => FakeNetBrain.Ok("\"runs\":[" + Run("old", 10, true) + "," + Run("new", 2, false) + "]"),
                _ => FakeNetBrain.Ok("\"runs\":[" + Run("old", 10, true) + "," + Run("new", 20, true) + "]"),
            };
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainBenchmarkClient benchmark = (await client.GetServiceAsync(Ct)).Benchmark;
        using MetricCollector runs = new("netbrain.benchmark.runs");

        List<NetBrainBenchmarkRun> seen = await benchmark.WatchAsync("Daily", cancellationToken: Ct).Take(2).ToListAsync(Ct);

        Assert.Equal([("new", NetBrainBenchmarkTaskStatus.Running), ("new", NetBrainBenchmarkTaskStatus.Failed)], seen.Select(r => (r.RunId, r.Status)));
        Assert.Equal(1, runs.Total);
        Assert.Equal("Failed", runs.Tags("netbrain.benchmark.status").Single());
    }

    [Fact]
    public async Task A_plugin_log_watch_reports_entries_as_they_are_written_and_ends_with_the_run()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        static string Entry(int n) => "{\"execId\":\"8565\",\"id\":\"l" + n + "\",\"level\":1,\"msg\":\"step " + n + "\"}";
        Queue<int> states = new([1, 1, 4]);
        Queue<string> logs = new(["", Entry(1), Entry(1) + "," + Entry(2) + "," + Entry(3)]);
        fake.On("GET", "/V1/CMDB/Plugin/Status/8565", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(3));
            return FakeNetBrain.Ok("\"executionId\":\"8565\",\"status\":" + states.Dequeue());
        });
        fake.On("GET", "/V1/CMDB/Plugin/Log/8565", _ => FakeNetBrain.Ok("\"logs\":[" + logs.Dequeue() + "]"));
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainPluginsClient plugins = (await client.GetServiceAsync<NetBrainR13Service>(Ct)).Plugins;

        List<NetBrainPluginLogEntry> entries = await plugins.WatchRunLogAsync("8565", cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal(["step 1", "step 2", "step 3"], entries.Select(e => e.Message));
        Assert.Equal(3, fake.Calls("GET", "/V1/CMDB/Plugin/Log/8565").Count);
    }

    [Fact]
    public async Task Every_call_is_measured_by_its_endpoint_template_and_a_refusal_names_the_running_task()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/GES/Assessment-Library/Uninstall", _ => (System.Net.HttpStatusCode.Conflict,
            "{\"runningTaskId\":\"5e4d3c2b\",\"statusCode\":794001,\"statusDescription\":\"Another task is already running. Task ID: 5e4d3c2b.\"}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        using MetricCollector duration = new("netbrain.client.request.duration");

        NetBrainR13Service r13 = await client.GetServiceAsync<NetBrainR13Service>(Ct);

        NetBrainApiException busy = await Assert.ThrowsAsync<NetBrainApiException>(() => r13.AssessmentLibrary.UninstallAsync(new() { AfIds = ["af-1"] }, Ct));

        Assert.Equal((NetBrainApiErrorKind.Busy, "5e4d3c2b"), (busy.Kind, busy.RunningTaskId));
        Assert.True(busy.AdditionalProperties.ContainsKey("runningTaskId"));
        Assert.Contains("/V1/GES/Assessment-Library/Uninstall", duration.Tags("url.template"));
        Assert.Contains("409", duration.Tags("error.type"));
        Assert.Null(new NetBrainApiException("x").RunningTaskId);
    }

    /// <summary>
    /// Collects one of the SDK's instruments for a test. The SDK's meter is process-wide and test classes run in parallel (the
    /// telemetry service tests report Event Console events too), so only measurements recorded on the collecting test's own
    /// async flow count: the constructor marks that flow, and the mark follows the test's awaits into the SDK.
    /// </summary>
    private sealed class MetricCollector : IDisposable
    {
        private static readonly AsyncLocal<MetricCollector?> s_owner = new();
        private readonly MeterListener _listener = new();
        private readonly List<(long Value, KeyValuePair<string, object?>[] Tags)> _measurements = [];

        public MetricCollector(string instrument)
        {
            _listener.InstrumentPublished = (i, l) =>
            {
                if (i.Meter.Name == NetBrainDiagnostics.MeterName && i.Name == instrument) l.EnableMeasurementEvents(i);
            };
            _listener.SetMeasurementEventCallback<long>((_, value, tags, _) => Add(value, tags));
            _listener.SetMeasurementEventCallback<double>((_, value, tags, _) => Add((long)value, tags));
            s_owner.Value = this;
            _listener.Start();
        }

        public long Total { get { lock (_measurements) return _measurements.Sum(m => m.Value); } }

        public IEnumerable<string?> Tags(string name)
        {
            lock (_measurements) return [.. _measurements.SelectMany(m => m.Tags).Where(t => t.Key == name).Select(t => Convert.ToString(t.Value, System.Globalization.CultureInfo.InvariantCulture))];
        }

        public void Dispose() => _listener.Dispose();

        private void Add(long value, ReadOnlySpan<KeyValuePair<string, object?>> tags)
        {
            if (!ReferenceEquals(s_owner.Value, this)) return;
            lock (_measurements) _measurements.Add((value, tags.ToArray()));
        }
    }
}
