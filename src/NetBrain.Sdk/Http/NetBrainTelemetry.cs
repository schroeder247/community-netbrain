// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Diagnostics;
using System.Diagnostics.Metrics;
using Community.NetBrain.Telemetry;

namespace Community.NetBrain.Http;

/// <summary>The SDK's trace source and meter (<see cref="NetBrainDiagnostics"/> names them publicly).</summary>
internal static class NetBrainTelemetry
{
    private static readonly string? s_version = typeof(NetBrainTelemetry).Assembly.GetName().Version?.ToString();

    public static readonly ActivitySource Source = new(NetBrainDiagnostics.ActivitySourceName, s_version);

    public static readonly Meter Meter = new(NetBrainDiagnostics.MeterName, s_version);

    /// <summary>How long each NetBrain call took, refusals included.</summary>
    public static readonly Histogram<double> RequestDuration = Meter.CreateHistogram<double>(
        "netbrain.client.request.duration", "s", "How long a NetBrain call took, from sending to its answer.",
        advice: new InstrumentAdvice<double> { HistogramBucketBoundaries = [0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10, 30, 60] });

    /// <summary>Event Console events a watch reported, new or changed.</summary>
    public static readonly Counter<long> Events = Meter.CreateCounter<long>("netbrain.events", "{event}", "Event Console events a watch reported, new or changed.");

    /// <summary>Audit log entries a watch reported.</summary>
    public static readonly Counter<long> AuditLogEntries = Meter.CreateCounter<long>("netbrain.audit_log.entries", "{entry}", "Audit log entries a watch reported.");

    /// <summary>Devices a watched discovery run ended with.</summary>
    public static readonly Counter<long> DiscoveredDevices = Meter.CreateCounter<long>("netbrain.discovery.devices", "{device}", "Devices a watched discovery run ended with, by outcome.");

    /// <summary>Benchmark runs a watch saw end.</summary>
    public static readonly Counter<long> BenchmarkRuns = Meter.CreateCounter<long>("netbrain.benchmark.runs", "{run}", "Benchmark runs a watch saw end, by status.");

    /// <summary>Plugin log entries a watch reported.</summary>
    public static readonly Counter<long> PluginLogEntries = Meter.CreateCounter<long>("netbrain.plugin.log_entries", "{entry}", "Plugin run log entries a watch reported, by level.");
}
