<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 2. Read data

In this lesson you stream devices with filters NetBrain applies, take a handle on one device or site, read typed
values, and reach every attribute a device has.

## Filter on the server

[!code-csharp[](../../../samples/NetBrain.Samples/ReadingData.cs#filter)]

The predicate is translated to NetBrain's own filter: only matching devices cross the network. Results are an
`IAsyncEnumerable<T>` read page by page as you go.

## Build a query

[!code-csharp[](../../../samples/NetBrain.Samples/ReadingData.cs#query)]

`NetBrainDeviceQuery` names hostnames, management addresses and attribute values. Leaving the loop stops the
paging: no page past the last you read is fetched.

## One device: a handle

[!code-csharp[](../../../samples/NetBrain.Samples/ReadingData.cs#handles)]

`netbrain.Devices["core1"]` makes no call: the handle's methods do. `GetAsync` throws `NetBrainNotFoundException`
when there is no such device; `FindAsync` answers `null` instead. A device's management address is an `IPAddress` and
its site a `NetBrainSitePath`, with `Name` and `Parent`; dates are `DateTimeOffset` and durations `TimeSpan`.

## Sites

[!code-csharp[](../../../samples/NetBrain.Samples/ReadingData.cs#sites)]

`netbrain.Sites["My Network/US/HQ"]` is a handle on one site by path. The area's own methods take a
`NetBrainSiteSelector` (`ByPath` or `ById`), for a site known by id. Changes to sites go through a transaction
(`BeginTransactionAsync`), which the SDK keeps alive and always ends.

## Every attribute

[!code-csharp[](../../../samples/NetBrain.Samples/ReadingData.cs#extra)]

Records name the fields NetBrain documents and keep the rest: a device's `Attributes`, and most records'
`AdditionalProperties`, hold what the server sent as `JsonElement` values.

## Exercises

1. Count the devices of one vendor with a predicate, then with a query.
2. Read the first ten devices of a large domain and check, with logging at Debug, that only one page was fetched.
3. List a site's devices through its handle, then through the area with `NetBrainSiteSelector.ById`.
4. Read a device that does not exist with `GetAsync`, then with `FindAsync`, and compare.

## Check yourself

<details><summary>What does <code>break</code> in an <code>await foreach</code> over devices save?</summary>

Every page after the current one: the SDK fetches the next page only when you ask for its first device.
</details>

<details><summary>Where is an attribute the SDK has no property for?</summary>

In the device's `Attributes` dictionary, as NetBrain sent it.
</details>

Next: [3. Changes and refusals](03-changes-and-refusals.md).
