<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
<!-- Written by tools/update-log-events.py from the SDK's [LoggerMessage] declarations. -->
# Log events

Every event the SDK logs, by id. An id never changes meaning, so an alert or a query can match it. No message
carries a token, a password, a secret or a request or reply body.

In C#, the events go to the `ILoggerFactory` given to `UseLogging` (or the container's, with `AddNetBrainClient`),
under the category `Community.NetBrain`. In PowerShell, Information events are written to the verbose stream
(`-Verbose`), Debug events to the debug stream (`-Debug`), and Warning events and above as warnings.

52 events.

| Id | Level | PowerShell stream | Message |
|---|---|---|---|
| 1000 | Debug | Debug | Sending {Method} {Endpoint} |
| 1001 | Debug | Debug | {Method} {Endpoint} answered HTTP {HttpStatus}, NetBrain status {StatusCode}, in {ElapsedMilliseconds} ms |
| 1002 | Warning | Warning | NetBrain refused {Method} {Endpoint}: {StatusCode} {StatusDescription} ({Kind}) |
| 1003 | Information | Verbose | Signed in to {Server} with a {CredentialKind} |
| 1004 | Information | Verbose | Signed out of {Server} |
| 1005 | Information | Verbose | NetBrain ended the session on {Server} ({StatusCode}); signing in again |
| 1006 | Information | Verbose | Working in tenant {TenantId}, domain {DomainId} |
| 1007 | Warning | Warning | The TLS certificate of {Server} is not validated (SkipCertificateCheck): anyone on the path can read the credential |
| 1008 | Information | Verbose | {Server} runs NetBrain {ProductVersion}: the {ServiceVersion} service |
| 1009 | Warning | Warning | Signing out of {Server} failed: {Reason} |
| 1010 | Debug | Debug | Discovery task {Task} is {Status} |
| 1011 | Debug | Debug | {Method} {Path} is not in the endpoint catalog; sent without a version check |
| 1012 | Information | Verbose | {Server} does not serve Get Product Version, which NetBrain documents from 8.02 on: taking it for 7.1 to 8.01, the {ServiceVersion} service (WithServiceVersion pins another) |
| 1013 | Warning | Warning | {Method} {Path} is documented from {Since}, not on the server's {ProductVersion}: refused before sending |
| 1100 | Debug | Debug | Began a site transaction on {Server}; heartbeat every {HeartbeatInterval} |
| 1101 | Warning | Warning | A site transaction heartbeat to {Server} failed: {Reason} |
| 1102 | Information | Verbose | Committed the site transaction on {Server} (site rebuild: {RebuildSite}) |
| 1103 | Debug | Debug | Released NetBrain's site lock on {Server} after the commit |
| 1104 | Information | Verbose | Discarded an uncommitted site transaction on {Server}: its changes were dropped |
| 1105 | Warning | Warning | Ending the site transaction on {Server} failed: {Reason}; NetBrain drops it 30 seconds after its last call |
| 1200 | Debug | Debug | Path calculation {TaskId} is {Status} |
| 1201 | Debug | Debug | Calculating the path with the {Form} body, the form in which the server resolved its gateway |
| 1202 | Warning | Warning | NetBrain refused {Method} {Endpoint}: {Error} |
| 1203 | Debug | Debug | Path calculation {TaskId} started |
| 1300 | Information | Verbose | NetBrain answered {Method} {Endpoint} with HTTP 404; sending it once more as {Corrected}, the corrected spelling (docs/upstream-defects.md, NB-API-004) |
| 1301 | Information | Verbose | NetBrain answered DELETE {Endpoint} with HTTP 404; sending it once more as {Alone}, the form of 7.1a1 and 8.0 |
| 1400 | Information | Verbose | Started a {Topology} topology build, task {TaskId} |
| 1401 | Debug | Debug | Topology build {TaskId} is {Status} |
| 1402 | Debug | Debug | Benchmark task {Task} is {Status} |
| 1403 | Information | Verbose | Benchmark task {Task} ran as {RunId} and ended {Status} |
| 1500 | Information | Verbose | NetBrain answered {Method} {Endpoint} with HTTP 404; sending it once more as {Retried}, the path R10 and R10.0a document for it |
| 1600 | Information | Verbose | NetBrain has no device for {Count} of the names asked for: {Names} |
| 1700 | Debug | Debug | Tune task {Task} is {Status} |
| 1800 | Information | Verbose | NetBrain answered {Method} {Endpoint} with HTTP 404; sending it once more as {Retried}, the path most of the pages' headings give (docs/upstream-defects.md, NB-API-071) |
| 1801 | Debug | Debug | Change Management execution {Task} is {Status} |
| 1900 | Debug | Debug | TAF task {Task} is {Status} |
| 1901 | Debug | Debug | TAF Lite task {Task} is {Status} |
| 2000 | Debug | Debug | Change Analysis export {Task} has processed {Processed} of {Total} files |
| 2001 | Debug | Debug | NetBrain Download library {Library} is {Activity} |
| 2002 | Debug | Debug | Assessment Library task {Task} is {Status} |
| 2003 | Debug | Debug | Plugin run {Execution} is {Status} |
| 2100 | Error | Warning | NetBrain event on {Device}: {Description} (event {EventId}, from {FromTask}, seen {Count} times) |
| 2101 | Warning | Warning | NetBrain event on {Device}: {Description} (event {EventId}, from {FromTask}, seen {Count} times) |
| 2102 | Information | Verbose | NetBrain event on {Device}: {Description} (event {EventId}, from {FromTask}, seen {Count} times) |
| 2103 | Information | Verbose | NetBrain audit: {UserName} {AuditMessage} in {Module} from {IpAddress} at {AuditTime} |
| 2104 | Information | Verbose | Discovery task {Task} is {Status} |
| 2105 | Warning | Warning | Discovery task {Task} failed at {ManagementIp} ({Hostname}): {FailedChecks} |
| 2106 | Debug | Debug | Discovery task {Task} discovered {ManagementIp} ({Hostname}) |
| 2107 | Trace | Debug | Discovery task {Task}, {ManagementIp}: {Line} |
| 2108 | Information | Verbose | Benchmark task {Task} run {RunId} is {Status} |
| 2109 | Warning | Warning | Benchmark task {Task} run {RunId} ended {Status} |
| 2110 | Warning | Warning | Watching {Source} failed; starting again in {Retry}: {Reason} |
