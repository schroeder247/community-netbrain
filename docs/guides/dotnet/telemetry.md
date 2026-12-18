<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Send NetBrain's events to OpenTelemetry

This guide turns NetBrain's Event Console, audit log, discovery outcomes and benchmark runs into logs and metrics that
any OpenTelemetry backend can store, chart and alert on. It needs an application with a host, such as a worker
service or ASP.NET Core, and a NetBrain client registered with `AddNetBrainClient`.

## 1. Name what to watch

`AddNetBrainTelemetry` registers a hosted service that runs each watch you name for as long as the host runs:

```csharp
builder.Services
    .AddNetBrainClient(builder.Configuration.GetSection("NetBrain"))
    .AddNetBrainTelemetry(telemetry => telemetry
        .WatchEventConsole(new() { Levels = [NetBrainEventLevel.Warning, NetBrainEventLevel.Error] })
        .WatchAuditLogs(new() { Modules = ["Login"] })
        .WatchDiscovery("Nightly core")
        .WatchBenchmark("Daily")
        .WithInterval(TimeSpan.FromMinutes(1)));
```

`UseClient("lab")` watches a keyed client instead of the default one. A watch that fails (the server unreachable, a
session refused) is logged as warning 2110 and started again after the interval; the others carry on.

## 2. Export logs, metrics and traces

With the OpenTelemetry packages (`OpenTelemetry.Extensions.Hosting` and an exporter, such as
`OpenTelemetry.Exporter.OpenTelemetryProtocol`), add the SDK's meter and activity source, and OpenTelemetry's logging:

```csharp
builder.Logging.AddOpenTelemetry(logging => logging.IncludeFormattedMessage = true);
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddSource(NetBrainDiagnostics.ActivitySourceName))
    .WithMetrics(metrics => metrics.AddMeter(NetBrainDiagnostics.MeterName))
    .UseOtlpExporter();
```

Each Event Console event is now a log record at its own level, with `Device`, `Description`, `EventId`, `FromTask` and
`Count` as attributes. Each device a discovery run failed to reach is a warning with `ManagementIp`, `Hostname` and
`FailedChecks`. Every NetBrain call is a span, and the meter's counters and call durations are metrics.

## 3. Alert

Some useful rules, in whatever your backend calls them:

- `netbrain.discovery.devices` with `netbrain.discovery.outcome = failed` above zero after the nightly run: devices
  NetBrain could no longer reach, grouped by `netbrain.discovery.failed_checks`.
- `netbrain.events` with `netbrain.event.level = Error`, rising: new Event Console errors.
- `netbrain.benchmark.runs` with `netbrain.benchmark.status = Failed`.
- The 95th percentile of `netbrain.client.request.duration` by `url.template`: NetBrain slowing down.

The [live events and telemetry](../../concepts/live-events-and-telemetry.md) page lists every instrument and tag.
