<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# 5. In an application

In this lesson you register clients with dependency injection, turn on logging, test code that uses the SDK, and call
an endpoint the SDK has no method for.

> [!NOTE]
> Scripting in PowerShell instead? The same lesson for the module is [5. Automate](../powershell/05-automate.md).
> The ideas behind this lesson: [Sessions and sign-in](../../concepts/sessions.md), [Secrets and logs](../../concepts/secrets-and-logs.md), [The endpoint catalog](../../concepts/endpoint-catalog.md).

## Dependency injection

[!code-csharp[](../../../samples/NetBrain.Samples/Production.cs#di)]

`AddNetBrainClient` registers one client per application (a singleton built on first use with the container's
logging), or one per name for several servers, resolved as keyed services.

## From configuration

[!code-csharp[](../../../samples/NetBrain.Samples/Production.cs#configuration)]

The section's keys are `NetBrainClientOptions`' property names, plus a `Credential` section that holds one way to
sign in: `UserName` and `Password`, `ClientId` and `ClientSecret`, or `Token`. Keep the secret out of the file: user
secrets, an environment variable or a vault fill the same key. A value that does not parse, or two ways to sign in,
fails when the client is first resolved and names the key. Pass a builder action as the second argument to add what
configuration cannot hold, such as a handler of your own. Outside a container,
`NetBrainClient.CreateBuilder().WithConfiguration(section)` reads the same keys.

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
2. Turn logging to Debug and find the event of one call.
3. Write a test with the doubles above for a method of your own.
4. Call an endpoint with `SendAsync` that a typed method also covers, and compare the two.

## Check yourself

<details><summary>Why are the SDK's members virtual?</summary>

So a test can replace only what the code under test uses, through the protected constructors, without a mocking
library or a fake server.
</details>

<details><summary>What does <code>SendAsync</code> check before it sends?</summary>

That the endpoint is documented for the server's release family, by the catalog built from NetBrain's documentation.
</details>

You have finished the path. From here:

- the [how-to guides](../../guides/dotnet/index.md) cover single tasks;
- [How it works](../../concepts/index.md) explains the design;
- [Advanced .NET](../../advanced/dotnet/index.md) covers the builders, LINQ, release families and the HTTP pipeline
  in depth.
