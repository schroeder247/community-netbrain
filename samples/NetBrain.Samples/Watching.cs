// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Discovery;
using Community.NetBrain.Events;
using Community.NetBrain.Services;
using Community.NetBrain.Telemetry;
using Microsoft.Extensions.DependencyInjection;

namespace Community.NetBrain.Samples;

/// <summary>The live events and telemetry page's code: watches, and forwarding them as logs and metrics.</summary>
internal static class Watching
{
    internal static async Task EventsAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region watch-events
        // Every error and warning from the last hour, then each new or changed one as it happens, until cancelled.
        NetBrainEventQuery alerts = new() { Levels = [NetBrainEventLevel.Error, NetBrainEventLevel.Warning] };
        NetBrainWatchOptions options = new() { Since = DateTimeOffset.UtcNow.AddHours(-1), Interval = TimeSpan.FromSeconds(15) };
        await foreach (NetBrainEvent alert in netbrain.EventConsole.WatchAsync(alerts, options, cancellationToken))
            Console.WriteLine($"{alert.LastTime:u} {alert.Level} {alert.Device}: {alert.Description} (x{alert.Count})");
        #endregion
    }

    internal static async Task DiscoveryAsync(NetBrainService netbrain, CancellationToken cancellationToken)
    {
        #region watch-discovery
        // Run the task now and follow that run to its end: state changes, each device's access log, then each outcome.
        await foreach (NetBrainDiscoveryUpdate update in netbrain.Discovery.RunAndWatchAsync("Nightly core", cancellationToken: cancellationToken))
        {
            switch (update)
            {
                case NetBrainDiscoveryStatusChange change:
                    Console.WriteLine($"Task is {change.Status}");
                    break;
                case NetBrainDiscoveryLogLine line:
                    Console.WriteLine($"  {line.ManagementIp}: {line.Text}");
                    break;
                case NetBrainDiscoveryDeviceOutcome { Result: var device } when device.Failures != NetBrainDiscoveryChecks.None:
                    Console.WriteLine($"FAILED {device.ManagementIp} ({device.Hostname}): {device.Failures}");
                    break;
            }
        }
        #endregion
    }

    internal static ServiceProvider Telemetry(string clientId, string secret)
    {
        #region telemetry
        ServiceCollection services = new();
        services.AddLogging();
        services.AddNetBrainClient(netbrain => netbrain
            .WithEndpoint("netbrain.example.com")
            .WithClientSecret(clientId, secret));
        // A hosted service: the host starts it, and it logs what each watch reports and counts it as metrics.
        services.AddNetBrainTelemetry(telemetry => telemetry
            .WatchEventConsole(new() { Levels = [NetBrainEventLevel.Warning, NetBrainEventLevel.Error] })
            .WatchAuditLogs()
            .WatchDiscovery("Nightly core")
            .WatchBenchmark("Daily"));
        return services.BuildServiceProvider();
        #endregion
    }
}
