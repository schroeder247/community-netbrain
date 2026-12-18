// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Events;
using Community.NetBrain.Telemetry;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class TelemetryServiceTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task The_telemetry_service_logs_events_at_their_level_and_failed_devices_as_warnings_and_outlives_a_failed_poll()
    {
        FakeTimeProvider time = new(new DateTimeOffset(2026, 12, 18, 12, 0, 0, TimeSpan.Zero));
        using FakeNetBrain fake = new();
        int errorPolls = 0;
        fake.On("GET", "/V1/CMDB/EventConsole", call =>
        {
            if (call.QueryValues("eventLevel").Single() != "2") return FakeNetBrain.Ok("\"content\":[]");
            return ++errorPolls switch
            {
                1 => FakeNetBrain.Ok("\"content\":[]"),
                2 => FakeNetBrain.Refuse(791000, "Busy."),
                3 => FakeNetBrain.Ok("\"content\":[]"),
                _ => FakeNetBrain.Ok("\"content\":[{\"eventId\":\"e-9\",\"device\":\"NY-core\",\"event\":\"BGP down.\",\"count\":1,\"status\":true}]"),
            };
        });
        Queue<int> states = new([2, 20]);
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/nightly/Status", _ =>
        {
            // The discovery watch keeps polling, and each poll moves the clock: every pause, the retry's included, ends.
            time.Advance(TimeSpan.FromSeconds(5));
            lock (states) return FakeNetBrain.Ok("\"taskStatus\":" + (states.Count > 0 ? states.Dequeue() : 20));
        });
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/nightly/LiveAccessLog", _ => FakeNetBrain.Ok("\"liveLogs\":[]"));
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/nightly/Results", _ => FakeNetBrain.Ok("\"devices\":[{\"mgmtIP\":\"10.0.0.7\",\"hostname\":\"r7\",\"telnetSSH\":\"Failed\"}]"));
        FakeLogCollector collector = new();
        ServiceCollection services = new();
        services.AddSingleton<TimeProvider>(time);
        services.AddLogging(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(new FakeLoggerProvider(collector)));
        services.AddNetBrainClient("lab", b => b.WithEndpoint("https://netbrain.test").WithLogin("automation", "s3cret-pass").WithMaxRetries(0)
            .WithServiceVersion(NetBrainServiceVersion.R12).ConfigureHttpClientBuilder(http => http.ConfigurePrimaryHttpMessageHandler(() => fake)));
        services.AddNetBrainTelemetry(t => t.UseClient("lab").WithInterval(TimeSpan.FromSeconds(5)).WatchEventConsole(new() { Levels = [NetBrainEventLevel.Error] }).WatchDiscovery("nightly"));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IHostedService service = Assert.Single(provider.GetServices<IHostedService>());

        using CancellationTokenSource limit = CancellationTokenSource.CreateLinkedTokenSource(Ct);
        limit.CancelAfter(TimeSpan.FromSeconds(30));
        await service.StartAsync(Ct);
        await foreach (FakeLogRecord record in collector.GetLogsAsync(cancellationToken: limit.Token))
            if (record.Id.Id == 2100) break;
        await service.StopAsync(Ct);

        IReadOnlyList<FakeLogRecord> logs = collector.GetSnapshot();
        FakeLogRecord error = Assert.Single(logs, r => r.Id.Id == 2100);
        Assert.Equal((LogLevel.Error, "Community.NetBrain.Telemetry"), (error.Level, error.Category));
        Assert.Contains("NY-core: BGP down.", error.Message, StringComparison.Ordinal);
        Assert.Contains(logs, r => r.Id.Id == 2110 && r.Level == LogLevel.Warning && r.Message.Contains("Event Console", StringComparison.Ordinal));
        FakeLogRecord device = Assert.Single(logs, r => r.Id.Id == 2105);
        Assert.Contains("10.0.0.7 (r7): CliAccess", device.Message, StringComparison.Ordinal);
        Assert.Contains(logs, r => r.Id.Id == 2104 && r.Message.EndsWith("Failed", StringComparison.Ordinal));
    }

    [Fact]
    public void Telemetry_needs_a_watch_and_its_builder_refuses_what_cannot_work()
    {
        ServiceCollection services = new();

        Assert.Throws<ArgumentException>(() => services.AddNetBrainTelemetry(_ => { }));
        Assert.Throws<ArgumentException>(() => services.AddNetBrainTelemetry(t => t.WatchDiscovery(" ")));
        Assert.Throws<ArgumentOutOfRangeException>(() => services.AddNetBrainTelemetry(t => t.WatchAuditLogs().WithInterval(TimeSpan.Zero)));
        Assert.Empty(services);
    }
}
