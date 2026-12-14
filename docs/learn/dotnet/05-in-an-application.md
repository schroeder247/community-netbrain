<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 5. In an application

In this lesson you register clients with dependency injection, turn on logging, test code that uses the SDK, and call
an endpoint the SDK has no method for.

## Dependency injection

[!code-csharp[](../../../samples/NetBrain.Samples/Production.cs#di)]

`AddNetBrainClient` registers one client per application, or one per name for several servers, resolved as keyed
services, and answers the client's builder: the same verbs as `NetBrainClient.CreateBuilder()`. The client is built on
first use from the container's HTTP client factory, logging, clock and metrics, and the container ends it, signing
out, when it is disposed; disposing it yourself leaves it running for the rest of the application. Its options are
checked when the host starts, so a missing endpoint or credential stops the application with every problem listed.

## Configuration

[!code-csharp[](../../../samples/NetBrain.Samples/Production.cs#configuration)]

`Bind` reads `Endpoint`, `UserName` and `Password`, `TokenUser`, or `ClientId` and `ClientSecret`, `Tenant` and
`Domain` (or their ids), `ServiceVersion`, `Timeout`, `MaxRetries` and `ApplicationName`. Keep the secret out of
the file: user secrets, environment variables or a vault supply it under the same section. A verb after `Bind`
overrides what it read.

## Health and metrics

`AddHealthChecks().AddNetBrain()` adds a check that signs in and reads the product version: healthy with the release
family and version, or the failure's kind. The client also records metrics on the meter `Community.NetBrain`:
`netbrain.client.request.duration` by endpoint, method, release family and error kind, `netbrain.client.sign_ins`,
and `netbrain.client.active_sessions`. OpenTelemetry collects them with `.AddMeter("Community.NetBrain")`, and
`dotnet-counters monitor --counters Community.NetBrain` shows them live. No tag holds a user, a host or a value.

## Logging and resilience

[!code-csharp[](../../../samples/NetBrain.Samples/Production.cs#logging)]

Each event has a fixed id, so an alert can match it. `WithMaxRetries` retries a read that failed transiently, such as
a dropped connection; a write is never retried.

## Test your code

The code under test takes a client:

[!code-csharp[](../../../samples/NetBrain.Samples/Testing.cs#code)]

Every client, service and area client has a protected constructor and virtual members, so a test double overrides
only what the code uses:

[!code-csharp[](../../../samples/NetBrain.Samples/Testing.cs#doubles)]

[!code-csharp[](../../../samples/NetBrain.Samples/Testing.cs#test)]

## The endpoints without a method

[!code-csharp[](../../../samples/NetBrain.Samples/Production.cs#untyped)]

`SendAsync` checks the call against the embedded endpoint catalog for the server's family, sends it in the
session, and checks NetBrain's status code; you read the reply as JSON.

## Exercises

1. Register two clients, resolve both, and print each server's family.
2. Move one client's settings to `appsettings.json` and read them with `Bind`.
3. Turn logging to Debug and find the event of one call.
4. Write a test with the doubles above for a method of your own.
5. Call an endpoint with `SendAsync` that a typed method also covers, and compare the two.

## Check yourself

<details><summary>What happens when you dispose a client the container made?</summary>

Nothing: the container owns it and ends it, signing out, when the container is disposed. A client from
`CreateBuilder()` is yours, and disposing it signs out.
</details>

<details><summary>Why are the SDK's members virtual?</summary>

So a test can replace only what the code under test uses, through the protected constructors, without a mocking
library or a fake server.
</details>

<details><summary>What does <code>SendAsync</code> check before it sends?</summary>

That the endpoint is documented for the server's release family, by the catalog built from NetBrain's documentation.
</details>

You have finished the path. The [how-to guides](../../guides/dotnet/index.md) cover single tasks, and
[How it works](../../concepts/index.md) explains the design.
