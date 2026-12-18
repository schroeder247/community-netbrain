// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Telemetry;

/// <summary>
/// The names under which the SDK publishes traces and metrics, for OpenTelemetry or any
/// <see cref="System.Diagnostics.ActivityListener"/> and <see cref="System.Diagnostics.Metrics.MeterListener"/>.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="ActivitySourceName"/> traces one span per NetBrain call, named by its endpoint template.
/// <see cref="MeterName"/> measures each call's duration, and counts what the <c>WatchAsync</c> methods report: Event
/// Console events by level, audit log entries by module, discovered devices by outcome, benchmark runs by status and
/// plugin log entries by level. The instruments' names and tags are listed in the telemetry concept page.
/// </para>
/// <para>Log events come through the client's <c>ILoggerFactory</c>, under categories that start with <c>Community.NetBrain</c>.</para>
/// </remarks>
/// <example>
/// <code>
/// builder.Services.AddOpenTelemetry()
///     .WithTracing(t => t.AddSource(NetBrainDiagnostics.ActivitySourceName))
///     .WithMetrics(m => m.AddMeter(NetBrainDiagnostics.MeterName));
/// </code>
/// </example>
public static class NetBrainDiagnostics
{
    /// <summary>The name of the SDK's <see cref="System.Diagnostics.ActivitySource"/>.</summary>
    public const string ActivitySourceName = "Community.NetBrain.Api";

    /// <summary>The name of the SDK's <see cref="System.Diagnostics.Metrics.Meter"/>.</summary>
    public const string MeterName = "Community.NetBrain";
}
