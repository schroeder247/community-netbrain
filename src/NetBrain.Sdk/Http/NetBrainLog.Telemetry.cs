// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Benchmark;
using Community.NetBrain.Discovery;
using Community.NetBrain.Events;
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Http;

/// <summary>What <c>AddNetBrainTelemetry</c> forwards: ids 2100–2199, category <c>Community.NetBrain.Telemetry</c>.</summary>
internal static partial class NetBrainLog
{
    [LoggerMessage(2100, LogLevel.Error, "NetBrain event on {Device}: {Description} (event {EventId}, from {FromTask}, seen {Count} times)")]
    public static partial void EventError(ILogger logger, string? device, string? description, string eventId, string? fromTask, int? count);

    [LoggerMessage(2101, LogLevel.Warning, "NetBrain event on {Device}: {Description} (event {EventId}, from {FromTask}, seen {Count} times)")]
    public static partial void EventWarning(ILogger logger, string? device, string? description, string eventId, string? fromTask, int? count);

    [LoggerMessage(2102, LogLevel.Information, "NetBrain event on {Device}: {Description} (event {EventId}, from {FromTask}, seen {Count} times)")]
    public static partial void EventInformation(ILogger logger, string? device, string? description, string eventId, string? fromTask, int? count);

    [LoggerMessage(2103, LogLevel.Information, "NetBrain audit: {UserName} {AuditMessage} in {Module} from {IpAddress} at {AuditTime}")]
    public static partial void AuditLogged(ILogger logger, string? userName, string? auditMessage, string? module, string? ipAddress, DateTimeOffset? auditTime);

    [LoggerMessage(2104, LogLevel.Information, "Discovery task {Task} is {Status}")]
    public static partial void DiscoveryStatus(ILogger logger, string task, NetBrainDiscoveryTaskStatus status);

    [LoggerMessage(2105, LogLevel.Warning, "Discovery task {Task} failed at {ManagementIp} ({Hostname}): {FailedChecks}")]
    public static partial void DiscoveryDeviceFailed(ILogger logger, string task, string managementIp, string? hostname, NetBrainDiscoveryChecks failedChecks);

    [LoggerMessage(2106, LogLevel.Debug, "Discovery task {Task} discovered {ManagementIp} ({Hostname})")]
    public static partial void DiscoveryDeviceSucceeded(ILogger logger, string task, string managementIp, string? hostname);

    [LoggerMessage(2107, LogLevel.Trace, "Discovery task {Task}, {ManagementIp}: {Line}")]
    public static partial void DiscoveryLogLine(ILogger logger, string task, string managementIp, string line);

    [LoggerMessage(2108, LogLevel.Information, "Benchmark task {Task} run {RunId} is {Status}")]
    public static partial void BenchmarkRun(ILogger logger, string task, string runId, NetBrainBenchmarkTaskStatus status);

    [LoggerMessage(2109, LogLevel.Warning, "Benchmark task {Task} run {RunId} ended {Status}")]
    public static partial void BenchmarkRunFailed(ILogger logger, string task, string runId, NetBrainBenchmarkTaskStatus status);

    [LoggerMessage(2110, LogLevel.Warning, "Watching {Source} failed; starting again in {Retry}: {Reason}")]
    public static partial void WatchFailed(ILogger logger, string source, TimeSpan retry, string reason);

    /// <summary>Logs an event at its own level; an event of unknown level is information.</summary>
    public static void EventObserved(ILogger logger, NetBrainEvent e)
    {
        switch (e.Level)
        {
            case NetBrainEventLevel.Error: EventError(logger, e.Device, e.Description, e.EventId, e.FromTask, e.Count); break;
            case NetBrainEventLevel.Warning: EventWarning(logger, e.Device, e.Description, e.EventId, e.FromTask, e.Count); break;
            default: EventInformation(logger, e.Device, e.Description, e.EventId, e.FromTask, e.Count); break;
        }
    }
}
