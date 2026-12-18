<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# .NET recipes

Short answers to common jobs. Each assumes a `NetBrainService netbrain` from `await client.GetServiceAsync()` (see the
[quickstart](../docs/start/quickstart-dotnet.md)) and a `CancellationToken cancellationToken`. Every snippet is
compiled with the repository's samples. The [how-to guides](../docs/guides/dotnet/index.md) cover larger tasks start to
finish.

## Count devices by vendor

[!code-csharp[](../samples/NetBrain.Samples/Recipes.cs#count-by-vendor)]

## Save every configuration in a site

[!code-csharp[](../samples/NetBrain.Samples/Recipes.cs#export-configurations)]

## Set an attribute on many devices

[!code-csharp[](../samples/NetBrain.Samples/Recipes.cs#set-attribute)]

The query is immutable: `WithAttribute` answers a new query, so a shared base query is never changed by accident. See
[Fluent builders and queries](../docs/advanced/dotnet/builders.md).

## Find devices NetBrain has not discovered lately

[!code-csharp[](../samples/NetBrain.Samples/Recipes.cs#stale-devices)]

## Acknowledge today's errors

[!code-csharp[](../samples/NetBrain.Samples/Recipes.cs#acknowledge-errors)]

## Stop a long listing after a time limit

[!code-csharp[](../samples/NetBrain.Samples/Recipes.cs#time-limit)]

Cancelling stops the paging too: no further page is asked for.

## More

- Watch events, discovery runs and telemetry as they happen: [Live events and telemetry](../docs/concepts/live-events-and-telemetry.md).
- Change sites safely: [Change sites in a transaction](../docs/guides/dotnet/site-transactions.md).
- Call an endpoint with no typed method: [The endpoint catalog](../docs/concepts/endpoint-catalog.md).
