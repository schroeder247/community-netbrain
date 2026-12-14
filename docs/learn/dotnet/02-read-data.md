<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# 2. Read data

In this lesson you stream devices with filters NetBrain applies, read sites, and reach every attribute a device has.

> [!NOTE]
> Scripting in PowerShell instead? The same lesson for the module is [2. Find and read](../powershell/02-find-and-read.md).
> The ideas behind this lesson: [Reading, filtering and paging](../../concepts/reading-and-paging.md).

## Filter on the server

[!code-csharp[](../../../samples/NetBrain.Samples/ReadingData.cs#filter)]

The predicate is translated to NetBrain's own filter: only matching devices cross the network. Results are an
`IAsyncEnumerable<T>` read page by page as you go.

## Build a query

[!code-csharp[](../../../samples/NetBrain.Samples/ReadingData.cs#query)]

`NetBrainDeviceQuery` names hostnames, management addresses and attribute values. Leaving the loop stops the
paging: no page past the last you read is fetched.

## Sites

[!code-csharp[](../../../samples/NetBrain.Samples/ReadingData.cs#sites)]

A site is named by path or id with `NetBrainSiteSelector`. Changes to sites go through a transaction
(`BeginTransactionAsync`), which the SDK keeps alive and always ends.

## Every attribute

[!code-csharp[](../../../samples/NetBrain.Samples/ReadingData.cs#extra)]

Records name the fields NetBrain documents and keep the rest: a device's `Attributes`, and most records'
`AdditionalProperties`, hold what the server sent as `JsonElement` values.

## Exercises

1. Count the devices of one vendor with a predicate, then with a query.
2. Read the first ten devices of a large domain and check, with logging at Debug, that only one page was fetched.
3. List a site's devices by path, then by id.

## Check yourself

<details><summary>What does <code>break</code> in an <code>await foreach</code> over devices save?</summary>

Every page after the current one: the SDK fetches the next page only when you ask for its first device.
</details>

<details><summary>Where is an attribute the SDK has no property for?</summary>

In the device's `Attributes` dictionary, as NetBrain sent it.
</details>

Next: [3. Changes and refusals](03-changes-and-refusals.md).
