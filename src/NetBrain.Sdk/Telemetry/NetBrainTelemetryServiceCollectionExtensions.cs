// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Community.NetBrain.Telemetry;

/// <summary>Registers the service that forwards NetBrain's events, logs and task outcomes as logs and metrics.</summary>
public static class NetBrainTelemetryServiceCollectionExtensions
{
    /// <summary>
    /// Registers a hosted service that runs the watches <paramref name="configure"/> names for as long as the host runs, and
    /// writes what they report as structured log events (category <c>Community.NetBrain.Telemetry</c>, ids 2100 to 2199)
    /// and as the <see cref="NetBrainDiagnostics.MeterName"/> meter's counters. With OpenTelemetry's logging and metrics,
    /// NetBrain's events reach any exporter, such as OTLP, with nothing more.
    /// </summary>
    /// <param name="services">The services; a <see cref="NetBrainClient"/> must be registered too (<c>AddNetBrainClient</c>).</param>
    /// <param name="configure">Names the watches, and optionally the client and the interval.</param>
    /// <returns>The services.</returns>
    /// <remarks>
    /// A watch that fails (NetBrain unreachable, a session refused) is logged as a warning and started again after its
    /// interval; one watch failing does not stop the others.
    /// </remarks>
    public static IServiceCollection AddNetBrainTelemetry(this IServiceCollection services, Action<NetBrainTelemetryBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);
        NetBrainTelemetryBuilder builder = new();
        configure(builder);
        if (builder.Sources.Count == 0) throw new ArgumentException("Name at least one watch, such as WatchEventConsole().", nameof(configure));
        services.AddSingleton<IHostedService>(provider => new NetBrainTelemetryService(
            builder.ClientName is { } name ? provider.GetRequiredKeyedService<NetBrainClient>(name) : provider.GetRequiredService<NetBrainClient>(),
            builder,
            (provider.GetService<ILoggerFactory>() ?? NullLoggerFactory.Instance).CreateLogger("Community.NetBrain.Telemetry"),
            provider.GetService<TimeProvider>() ?? TimeProvider.System));
        return services;
    }
}
