// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.AuditLogs;
using Community.NetBrain.Events;

namespace Community.NetBrain.Telemetry;

/// <summary>
/// Says what <see cref="NetBrainTelemetryServiceCollectionExtensions.AddNetBrainTelemetry"/> watches and forwards as logs
/// and metrics: Event Console, the audit log, discovery tasks and benchmark tasks, on one client.
/// </summary>
/// <example>
/// <code>
/// builder.Services
///     .AddNetBrainClient(builder.Configuration.GetSection("NetBrain"))
///     .AddNetBrainTelemetry(t => t
///         .WatchEventConsole(new() { Levels = [NetBrainEventLevel.Warning, NetBrainEventLevel.Error] })
///         .WatchAuditLogs()
///         .WatchDiscovery("Nightly core")
///         .WatchBenchmark("Daily"));
/// </code>
/// </example>
public sealed class NetBrainTelemetryBuilder
{
    private readonly List<NetBrainTelemetrySource> _sources = [];

    internal NetBrainTelemetryBuilder()
    {
    }

    internal IReadOnlyList<NetBrainTelemetrySource> Sources => _sources;

    internal string? ClientName { get; private set; }

    internal TimeSpan? Interval { get; private set; }

    /// <summary>Forwards Event Console events as they appear or change, logged at their own level.</summary>
    /// <param name="query">Whose events and which levels; every scope and level when <see langword="null"/>.</param>
    /// <returns>This builder.</returns>
    public NetBrainTelemetryBuilder WatchEventConsole(NetBrainEventQuery? query = null)
    {
        _sources.Add(new NetBrainTelemetrySource.EventConsole(query));
        return this;
    }

    /// <summary>Forwards audit log entries as they are written, logged as information.</summary>
    /// <param name="filter">A tenant, a domain and modules; all of them when <see langword="null"/>.</param>
    /// <returns>This builder.</returns>
    public NetBrainTelemetryBuilder WatchAuditLogs(NetBrainAuditLogFilter? filter = null)
    {
        _sources.Add(new NetBrainTelemetrySource.AuditLogs(filter));
        return this;
    }

    /// <summary>Forwards a discovery task's runs: state changes, and each device a run ends with, failures as warnings.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <returns>This builder.</returns>
    public NetBrainTelemetryBuilder WatchDiscovery(string task)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        _sources.Add(new NetBrainTelemetrySource.Discovery(task));
        return this;
    }

    /// <summary>Forwards a benchmark task's runs as they start and end, failed runs as warnings.</summary>
    /// <param name="task">The task's name.</param>
    /// <returns>This builder.</returns>
    public NetBrainTelemetryBuilder WatchBenchmark(string task)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        _sources.Add(new NetBrainTelemetrySource.Benchmark(task));
        return this;
    }

    /// <summary>Uses the keyed client registered under this name, instead of the default one.</summary>
    /// <param name="name">The name the client was registered with (<c>AddNetBrainClient(name, ...)</c>).</param>
    /// <returns>This builder.</returns>
    public NetBrainTelemetryBuilder UseClient(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ClientName = name;
        return this;
    }

    /// <summary>Polls every watch at this interval, instead of each area's default.</summary>
    /// <param name="interval">The time between two polls; more than zero.</param>
    /// <returns>This builder.</returns>
    public NetBrainTelemetryBuilder WithInterval(TimeSpan interval)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero);
        Interval = interval;
        return this;
    }
}

/// <summary>One watch the telemetry service runs.</summary>
internal abstract record NetBrainTelemetrySource(string Name)
{
    public sealed record EventConsole(NetBrainEventQuery? Query) : NetBrainTelemetrySource("Event Console");

    public sealed record AuditLogs(NetBrainAuditLogFilter? Filter) : NetBrainTelemetrySource("the audit log");

    public sealed record Discovery(string Task) : NetBrainTelemetrySource("discovery task '" + Task + "'");

    public sealed record Benchmark(string Task) : NetBrainTelemetrySource("benchmark task '" + Task + "'");
}
