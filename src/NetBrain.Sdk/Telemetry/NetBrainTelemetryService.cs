// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.AuditLogs;
using Community.NetBrain.Benchmark;
using Community.NetBrain.Discovery;
using Community.NetBrain.Events;
using Community.NetBrain.Http;
using Community.NetBrain.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Telemetry;

/// <summary>Runs the configured watches side by side and logs what they report; the watches themselves count it.</summary>
internal sealed class NetBrainTelemetryService(NetBrainClient client, NetBrainTelemetryBuilder builder, ILogger logger, TimeProvider time) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        Task.WhenAll(builder.Sources.Select(source => KeepWatchingAsync(source, stoppingToken)));

    private async Task KeepWatchingAsync(NetBrainTelemetrySource source, CancellationToken stoppingToken)
    {
        await Task.Yield();
        NetBrainWatchOptions options = new() { Interval = builder.Interval };
        TimeSpan retry = builder.Interval ?? TimeSpan.FromSeconds(30);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                NetBrainService service = await client.GetServiceAsync(stoppingToken).ConfigureAwait(false);
                await WatchAsync(service, source, options, stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception failure) when (failure is NetBrainApiException or HttpRequestException or TimeoutException or InvalidDataException or System.Text.Json.JsonException)
            {
                NetBrainLog.WatchFailed(logger, source.Name, retry, failure.Message);
            }
            try
            {
                await Task.Delay(retry, time, stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    private async Task WatchAsync(NetBrainService service, NetBrainTelemetrySource source, NetBrainWatchOptions options, CancellationToken stoppingToken)
    {
        switch (source)
        {
            case NetBrainTelemetrySource.EventConsole events:
                await foreach (NetBrainEvent e in service.EventConsole.WatchAsync(events.Query, options, stoppingToken).ConfigureAwait(false))
                    NetBrainLog.EventObserved(logger, e);
                break;
            case NetBrainTelemetrySource.AuditLogs audit:
                await foreach (NetBrainAuditLog entry in service.AuditLogs.WatchAsync(audit.Filter, options, stoppingToken).ConfigureAwait(false))
                    NetBrainLog.AuditLogged(logger, entry.UserName, entry.Message, entry.Module, entry.IpAddress, entry.Time);
                break;
            case NetBrainTelemetrySource.Discovery discovery:
                await foreach (NetBrainDiscoveryUpdate update in service.Discovery.WatchAsync(discovery.Task, options, stoppingToken).ConfigureAwait(false))
                {
                    switch (update)
                    {
                        case NetBrainDiscoveryStatusChange change:
                            NetBrainLog.DiscoveryStatus(logger, change.Task, change.Status);
                            break;
                        case NetBrainDiscoveryDeviceOutcome { Result: var result } when result.Failures != NetBrainDiscoveryChecks.None:
                            NetBrainLog.DiscoveryDeviceFailed(logger, update.Task, result.ManagementIp, result.Hostname, result.Failures);
                            break;
                        case NetBrainDiscoveryDeviceOutcome { Result: var result }:
                            NetBrainLog.DiscoveryDeviceSucceeded(logger, update.Task, result.ManagementIp, result.Hostname);
                            break;
                        case NetBrainDiscoveryLogLine line:
                            NetBrainLog.DiscoveryLogLine(logger, line.Task, line.ManagementIp, line.Text);
                            break;
                    }
                }
                break;
            case NetBrainTelemetrySource.Benchmark benchmark:
                await foreach (NetBrainBenchmarkRun run in service.Benchmark.WatchAsync(benchmark.Task, options, stoppingToken).ConfigureAwait(false))
                {
                    if (run.Status is NetBrainBenchmarkTaskStatus.Failed or NetBrainBenchmarkTaskStatus.AutomaticallyStopped)
                        NetBrainLog.BenchmarkRunFailed(logger, benchmark.Task, run.RunId, run.Status);
                    else
                        NetBrainLog.BenchmarkRun(logger, benchmark.Task, run.RunId, run.Status);
                }
                break;
        }
    }
}
