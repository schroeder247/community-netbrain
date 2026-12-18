<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Live events and telemetry

NetBrain records what happens on the network and in itself in several places: Event Console (the alerts that Qapps,
monitors, benchmarks and triggered diagnoses raise), the audit log, each discovery run's live access log and results,
benchmark runs, and plugin run logs. The SDK and the module can follow each of them live, and the SDK can forward all
of them to your logging and metrics.

## Watches poll, and report only what changed

NetBrain's REST API has no push channel: no webhooks, no server-sent events, no subscriptions. A watch therefore polls,
and reports only what is new or changed since its previous poll, so you see each event once (and again only when it
changes). Every watch works the same way:

- **It starts from now.** The first poll is a baseline and reports nothing. Give a start time (`Since` in C#,
  `-Since` in PowerShell) to report what NetBrain already holds from that time first.
- **It runs until you stop it.** Cancel the token in C#; press Ctrl+C, or let `Select-Object -First` stop it, in
  PowerShell. A watch that follows one run (a discovery run started by the watch, a plugin run's log) ends with it.
- **It polls at an interval** you can change: 30 seconds for Event Console, the audit log and benchmarks, 10 for
  discovery, 3 for plugin logs.
- **A failed poll ends the watch** with the usual exception or error, after the transport's own retries.

| What | C# | PowerShell | Reports |
|---|---|---|---|
| Event Console | `EventConsole.WatchAsync` | `Watch-NBEvent` | Each new event, and each whose count, last time, acknowledgement or state changes, with its level |
| Audit log | `AuditLogs.WatchAsync` | `Watch-NBAuditLog` | Each entry once, reading back 10 minutes each poll so late entries are not missed |
| Discovery | `Discovery.WatchAsync`, `RunAndWatchAsync` | `Watch-NBDiscovery` | State changes, each device's access log line by line, and each device's outcome with its failed checks |
| Benchmark | `Benchmark.WatchAsync` | `Watch-NBBenchmark` | Each run when it starts and again when its state changes, scheduled runs included |
| Plugin run log | `Plugins.WatchRunLogAsync` (R13) | `Watch-NBPluginLog` | Each log entry as the run writes it, until the run ends |

Event Console's reply does not say an event's level, so a watch asks once per level and sets `Level` on each event.
A discovery device's `Failures` names the checks that failed (`Ping`, `Configuration`, `CliAccess`), so device
errors can be counted and alerted on.

## In C#

A watch is an `IAsyncEnumerable<T>`: consume it with `await foreach`, and stop it with the token.

[!code-csharp[](../../samples/NetBrain.Samples/Watching.cs#watch-events)]

A discovery watch reports three kinds of update; switch on the type.

[!code-csharp[](../../samples/NetBrain.Samples/Watching.cs#watch-discovery)]

- Guide: [Send NetBrain's events to OpenTelemetry](../guides/dotnet/telemetry.md)

## In PowerShell

Each `Watch-NB*` command writes objects as they arrive, so the rest of the pipeline sees them at once.

```powershell
Watch-NBEvent -Level Error, Warning | Format-Table LastTime, Level, Device, Description
```

```powershell
Watch-NBDiscovery 'Nightly core' -Start -Failures | ForEach-Object Result |
    Format-Table ManagementIp, Hostname, Failures
```

```powershell
Watch-NBAuditLog -Module Login -Since (Get-Date).Date | Export-Csv logins.csv -Append
```

## Telemetry: traces, metrics and logs

The SDK publishes through .NET's own diagnostics APIs, so OpenTelemetry, `dotnet-counters` or any listener picks it
up without an SDK-specific package. `NetBrainDiagnostics` names the sources.

- **Traces** (`ActivitySource` `Community.NetBrain.Api`): one client span per NetBrain call, named by its endpoint
  template, with the HTTP status and NetBrain's status code.
- **Metrics** (`Meter` `Community.NetBrain`):

| Instrument | Unit | Tags | Measures |
|---|---|---|---|
| `netbrain.client.request.duration` | s | `http.request.method`, `url.template`, `http.response.status_code`, `netbrain.status_code`, `error.type` | How long each call took, refusals included |
| `netbrain.events` | {event} | `netbrain.event.level`, `netbrain.event.task_type` | Event Console events a watch reported |
| `netbrain.audit_log.entries` | {entry} | `netbrain.audit_log.module` | Audit log entries a watch reported |
| `netbrain.discovery.devices` | {device} | `netbrain.discovery.task`, `netbrain.discovery.outcome`, `netbrain.discovery.failed_checks` | Devices a watched discovery run ended with |
| `netbrain.benchmark.runs` | {run} | `netbrain.benchmark.task`, `netbrain.benchmark.status` | Benchmark runs a watch saw end |
| `netbrain.plugin.log_entries` | {entry} | `netbrain.plugin.log_level` | Plugin log entries a watch reported |

- **Logs**: `AddNetBrainTelemetry` runs watches in a hosted service and writes what they report as log events 2100 to
  2110 (category `Community.NetBrain.Telemetry`): Event Console events at their own level, failed discovery devices
  and failed benchmark runs as warnings. The [log events](../reference/log-events.md) page lists them.

[!code-csharp[](../../samples/NetBrain.Samples/Watching.cs#telemetry)]

The counters count what watches report, so they move only while a watch runs: in your own `await foreach`, or in the
telemetry service.

- Lessons: [5. In an application](../learn/dotnet/05-in-an-application.md), [5. Automate](../learn/powershell/05-automate.md)
- Guide: [Log and diagnose](../guides/dotnet/logging.md)
