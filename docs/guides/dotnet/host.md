<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Run in a host: configuration, health and metrics

A worker service or a web application registers its clients with the container, reads their settings from
configuration, and reports their health and metrics like the rest of the application.

## Register the clients

[!code-csharp[](../../../samples/NetBrain.Samples/Production.cs#di)]

`AddNetBrainClient` answers the client's builder: the verbs are those of `NetBrainClient.CreateBuilder()`. A client
without a name is resolved as `NetBrainClient`; a named one as a keyed service, `[FromKeyedServices("lab")]`. Each
client uses the container's `IHttpClientFactory`, logging, `TimeProvider` and `IMeterFactory`, and the container ends
it, signing out, when the host stops. A client you resolve and dispose keeps running.

## Read the settings from configuration

[!code-csharp[](../../../samples/NetBrain.Samples/Production.cs#configuration)]

| Key | Value |
| --- | --- |
| `Endpoint` | The server: `netbrain.example.com` (https) or a full address |
| `UserName`, `Password`, `AuthenticationServer` | A NetBrain user, local or external |
| `TokenUser` | A Token User's token (R12 and later) |
| `ClientId`, `ClientSecret` | OAuth client credentials (R12 and later) |
| `Tenant`, `Domain` or `TenantId`, `DomainId` | The working tenant and domain |
| `ServiceVersion` | `V8`, `R11`, `R12` or `R13`, so the client doesn't ask the server |
| `Timeout` | One attempt's time: `00:01:40` or a number of seconds |
| `MaxRetries` | 0 to 10 retries of a read that failed transiently |
| `ApplicationName` | Your tool's name in the User-Agent header |
| `SkipCertificateCheck`, `AllowUnencryptedCredentials` | `true` for a lab server only |

The options are checked when the host starts: a missing endpoint or credential, or a credential that would travel
over plain HTTP, stops it with every problem listed. A value of the wrong kind names its key.

## Report health

`services.AddHealthChecks().AddNetBrain()` (or `.AddNetBrain("lab")` for a named client) adds a check that signs in
if it must and reads the product version. It is healthy with the version and release family in its data, or reports
its registration's failure status with the error's kind, such as `Permission` or `LoginFailed`. Map it with
`app.MapHealthChecks("/healthz")`, filter it by `tags`, and give it a `timeout` below your probe's.

## Collect metrics and traces

The client records on the meter `Community.NetBrain` and traces on the activity source `Community.NetBrain.Api`:

| Instrument | Unit | Tags |
| --- | --- | --- |
| `netbrain.client.request.duration` | seconds | `netbrain.endpoint` (the route, such as `/V1/CMDB/Devices`), `http.request.method`, `netbrain.release_family`, `error.type` on a failure |
| `netbrain.client.sign_ins` | sign-ins | `netbrain.credential` (`login`, `token_user`, `client_secret`), `netbrain.outcome` |
| `netbrain.client.active_sessions` | sessions | none |

OpenTelemetry collects them with `.AddMeter("Community.NetBrain")` in its metrics and `.AddSource("Community.NetBrain.Api")`
in its tracing. `dotnet-counters monitor --counters Community.NetBrain -n <process>` shows the instruments live. No tag holds a user,
a host or a value from a reply. The HTTP client's own metrics, `http.client.request.duration` on the meter
`System.Net.Http`, sit beside them.
