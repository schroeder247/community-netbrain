<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Fluent builders and queries

The SDK uses two kinds of fluent API, for two different jobs:

- **The client builder** is a mutable builder: each `With` call changes it and returns it, and `Build` makes the
  client. It is used once, at start-up.
- **Queries** are immutable records: each `With` call answers a new query and leaves the old one as it was. A query
  can be kept in a field, shared between threads and refined without surprises.

## The client builder

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#builder)]

| Method | Does |
|---|---|
| `WithEndpoint` | the server, as a host name or a URL; a bare host name means HTTPS |
| `WithLogin`, `WithTokenUser`, `WithClientSecret`, `WithCredential` | how to sign in (see [Sessions and sign-in](../../concepts/sessions.md)) |
| `WithDomain`, `WithDomainId` | the working tenant and domain, applied before the first call that needs them |
| `WithServiceVersion` | pins the [release family](../../concepts/release-families.md) and skips the release question |
| `WithTimeout` | each attempt's timeout (100 seconds unless set) |
| `WithMaxRetries` | retries of a read on a transient failure (3 unless set); a write is never retried |
| `WithApplicationName` | added to the User-Agent, so NetBrain's logs show which application called |
| `UseLogging`, `UseTimeProvider` | the logger factory, and the clock every wait reads (a fake one in tests) |
| `SkipCertificateCheck`, `AllowUnencryptedCredentials` | lab-only escapes; the first is logged as a warning |
| `Configure` | sets `NetBrainClientOptions` directly, such as from your own configuration |
| `ConfigureHttpClientBuilder` | changes the HTTP pipeline: see [Concurrency, lifetime and the HTTP pipeline](http-pipeline.md) |

`Build` checks the result: no server, no credential, or a credential that would travel unencrypted is an
`InvalidOperationException` there, not a surprise at the first call. Nothing is sent until the first call.

With dependency injection, `AddNetBrainClient` takes the same builder as a lambda, and uses the container's logging.

## Immutable queries

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#queries)]

`NetBrainDeviceQuery` names hostnames, management addresses and attribute values, and how to read them:
`IgnoringCase`, `WithAllAttributes`, `WithPageSize` (10 to 100, NetBrain's range). `Where` adds a LINQ predicate to
a query, translated as on [LINQ and the server](linq.md), so the two styles mix.

Because each method answers a copy, `cisco` above is unchanged by the queries made from it, and one query can be
read by many calls at once.

Other requests follow the same pattern, as records with required values in the constructor and the rest in
`init` properties, such as `new NetBrainPathRequest(source, gateway, destination) { DestinationPort = 443 }`
([4. Long-running work](../../learn/dotnet/04-long-running-work.md)).
