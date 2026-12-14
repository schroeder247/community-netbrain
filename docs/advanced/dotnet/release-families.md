<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Write for several releases

The SDK models NetBrain's releases with inheritance. Read [Release families](../../concepts/release-families.md) first
for the families and their hierarchy; this page is about writing code that uses it well.

## Ask for the lowest family you need

A method that needs R12's device search says so in its parameter type; a method that uses only the shared core takes
`NetBrainService`, and works on every release:

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#lowest-family)]

The compiler then holds every caller to the method's needs. A caller with an 8.x server cannot call
`CountMatchesAsync` by mistake: it has no `NetBrainR12Service` to pass.

## Get there from a client

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#families)]

- **Pattern matching** (`is NetBrainR12Service r12`, or a `switch` over several) branches on what the server is, with
  no cast that can fail. The [several releases guide](../../guides/dotnet/several-releases.md) has a full `switch`.
- **`GetServiceAsync<TService>()`** answers the service when the server's family is that one or newer, and throws
  `NetBrainApiException` with `Kind` `NotSupported` otherwise. Use it where an older server is an error, not a branch.
- **Covariant overrides** give each family's areas their own types: `r12.Devices` is a `NetBrainR12DevicesClient`
  (with R12's device table calls), `r12.Topology` a `NetBrainR12TopologyClient` (with R12's
extra neighbor options). Code typed against the base
  `NetBrainDevicesClient` still works on them, and every family sends its own form of the call.

## Releases inside a family

A family is a run of releases, and a later release in it can add calls: R12.1 added Automation Data Tables, for
example. The client also checks each call against the exact release the server reports, and refuses one that release
does not document with a `NetBrainApiException` of kind `NotSupported`, naming the release that added it, before it
is sent. `WithReleaseCheck(false)` turns the check off for a server running ahead of its documentation, such as one
with a hotfix. [SDK coverage by release](../../sdk-coverage.md) shows which calls each release has.

## Pin the family, or ask

`WithServiceVersion` pins the family and skips the release question at sign-in. Pin it when the server is known and
fixed, such as a client per server in configuration; leave it out when the same code meets servers on different
releases. The client trusts a pin: a family newer than the server sends
calls the server does not have, and NetBrain refuses them.

## Calls without a method

`SendAsync` on any service reaches every endpoint NetBrain documents, checked first against the catalog for the
service's family ([5. In an application](../../learn/dotnet/05-in-an-application.md)). Use the
[catalog](linq.md#the-catalog-is-data-too) to find which family first documents a call before you depend on it.
