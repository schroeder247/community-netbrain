// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.AuditLogs;
using Community.NetBrain.Benchmark;
using Community.NetBrain.Discovery;
using Community.NetBrain.Events;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>The Watch-NB* cmdlets: streams that run until the pipeline has enough.</summary>
public sealed class WatchCommandTests
{
    private static readonly DateTime s_since = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Watch_NBEvent_since_a_time_writes_what_is_there_with_its_level_and_stops_when_Select_Object_has_enough()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/EventConsole", "\"content\":[{\"eventId\":\"e-1\",\"device\":\"NY-core\",\"event\":\"Interface is down.\",\"count\":2,\"status\":true}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell watch = Command("Watch-NBEvent", connection);
        watch.AddParameter("Level", new[] { "Error" }).AddParameter("Since", s_since).AddCommand("Select-Object").AddParameter("First", 1);

        PSObject[] events = await InvokeAsync(watch);

        NetBrainEvent alert = Assert.IsType<NetBrainEvent>(Assert.Single(events).BaseObject);
        Assert.Equal(("e-1", NetBrainEventLevel.Error), (alert.EventId, alert.Level));
        Assert.Contains("eventLevel=2&startTime=2026-12-01T00%3A00%3A00.000Z", server.Calls("GET", "/V1/CMDB/EventConsole")[0].Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Watch_NBAuditLog_and_Watch_NBBenchmark_since_a_time_write_what_is_already_there_first()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/AuditLogs", "\"auditLogs\":[{\"time\":\"2026-12-02T08:00:00Z\",\"userName\":\"ana\",\"module\":\"Login\",\"message\":\"Logged in\"}]");
        server.Answer("GET", "/V1/CMDB/Benchmark/Tasks/Daily/Runs", "\"runs\":[{\"runId\":\"r-1\",\"startTime\":\"2026-12-02T02:00:00Z\",\"status\":20,\"isFinished\":true}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell audit = Command("Watch-NBAuditLog", connection);
        audit.AddParameter("Module", new[] { "Login" }).AddParameter("Since", s_since).AddCommand("Select-Object").AddParameter("First", 1);
        using SmaPowerShell benchmark = Command("Watch-NBBenchmark", connection);
        benchmark.AddParameter("Name", "Daily").AddParameter("Since", s_since).AddCommand("Select-Object").AddParameter("First", 1);

        PSObject[] entries = await InvokeAsync(audit);
        PSObject[] runs = await InvokeAsync(benchmark);

        Assert.Equal("ana", Assert.IsType<NetBrainAuditLog>(Assert.Single(entries).BaseObject).UserName);
        Assert.Equal(("r-1", NetBrainBenchmarkTaskStatus.Failed), Assert.IsType<NetBrainBenchmarkRun>(Assert.Single(runs).BaseObject) is var run ? (run.RunId, run.Status) : default);
        Assert.Equal("2026-12-01T00:00:00.000Z", Uri.UnescapeDataString(server.Calls("GET", "/V1/CMDB/AuditLogs")[0].Query).Split("From=")[1][..24]);
    }

    [Fact]
    public async Task Watch_NBDiscovery_Start_runs_the_task_and_with_Failures_writes_only_the_devices_it_could_not_reach()
    {
        using ModuleServer server = new();
        const string Task = "/V1/CMDB/Discovery/Tasks/nightly";
        server.Answer("GET", Task + "/Status", "\"taskStatus\":11");
        server.Answer("GET", Task + "/LiveAccessLog", "\"liveLogs\":[{\"mgmtIP\":\"10.0.0.1\",\"livelog\":\"SSH failed\"}]");
        server.Answer("GET", Task + "/Results", "\"devices\":[{\"mgmtIP\":\"10.0.0.1\",\"hostname\":\"r1\",\"ping\":\"Succeeded\",\"telnetSSH\":\"Failed\"},{\"mgmtIP\":\"10.0.0.2\",\"telnetSSH\":\"Succeeded\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell watch = Command("Watch-NBDiscovery", connection);
        watch.AddParameter("Task", "nightly").AddParameter("Start").AddParameter("Failures").AddParameter("PollIntervalSec", 1).AddParameter("Confirm", false);
        using SmaPowerShell whatIf = Command("Watch-NBDiscovery", connection);
        whatIf.AddParameter("Task", "nightly").AddParameter("Start").AddParameter("WhatIf");

        PSObject[] failed = await InvokeAsync(watch);
        await InvokeAsync(whatIf);

        Assert.False(watch.HadErrors, string.Join("; ", watch.Streams.Error));
        NetBrainDiscoveryDeviceOutcome outcome = Assert.IsType<NetBrainDiscoveryDeviceOutcome>(Assert.Single(failed).BaseObject);
        Assert.Equal(("10.0.0.1", NetBrainDiscoveryChecks.CliAccess), (outcome.Result.ManagementIp, outcome.Result.Failures));
        Assert.Single(server.Calls("POST", Task + "/Run"));
        Assert.False(watch.HadErrors, string.Join("; ", watch.Streams.Error));
    }

    [Fact]
    public async Task Watch_NBPluginLog_needs_R13_and_says_so_before_sending()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell watch = Command("Watch-NBPluginLog", connection);
        watch.AddParameter("ExecutionId", "8565");

        await InvokeAsync(watch);

        Assert.Equal(NetBrainApiErrorKind.NotSupported, Assert.IsType<NetBrainApiException>(Assert.Single(watch.Streams.Error).Exception).Kind);
        Assert.Empty(server.Calls("GET", "/V1/CMDB/Plugin/Log/8565"));
    }
}
