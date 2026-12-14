<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# 1. A first client

In this lesson you build a client, get the service for your server's release, and see how the release family shows
in the types.

> [!NOTE]
> Scripting in PowerShell instead? The same lesson for the module is [1. Connect and look around](../powershell/01-connect.md).
> The ideas behind this lesson: [Release families](../../concepts/release-families.md), [Sessions and sign-in](../../concepts/sessions.md).

## Build a client

[!code-csharp[](../../../samples/NetBrain.Samples/FirstClient.cs#connect)]

`NetBrainClient` holds the connection settings and one NetBrain session. It signs in on first use, once however
many calls wait, and applies the working tenant and domain before any call uses the session. Dispose it to sign
out: `await using` does that for you.

`GetServiceAsync` asks the server which release it runs and answers that **release family's** service. NetBrain
changed its API once, at R10.1, and only added to it since, so the SDK has a service per family, each derived from
the one before:

| Service | NetBrain releases |
|---|---|
| `NetBrainService` | every release: the core every family shares |
| `NetBrainV8Service` | 7.1 to R10.0a |
| `NetBrainR11Service` | R10.1 to R11.1b |
| `NetBrainR12Service` | R12 to R12.3a |
| `NetBrainR13Service` | R13 |

## Ask for the family you need

[!code-csharp[](../../../samples/NetBrain.Samples/FirstClient.cs#family)]

`GetServiceAsync<TService>()` checks the family by type: on an older server it throws
`NetBrainApiException` with `Kind` `NotSupported` before your code calls anything that server lacks.

## Pin the family, sign in without a password

[!code-csharp[](../../../samples/NetBrain.Samples/FirstClient.cs#pinned)]

`WithServiceVersion` skips the release check when you know the server. On R12 and later, `WithClientSecret`
(OAuth client credentials) and `WithTokenUser` sign in without a user's password; client credentials create no
NetBrain session at all.

## Exercises

1. Build a client for your lab server and print its product version and family.
2. Ask for `NetBrainR13Service` and catch the exception if your server is older.
3. Rebuild the client with `WithServiceVersion` and check that the family no longer needs the server's answer.

## Check yourself

<details><summary>Why does <code>GetServiceAsync</code> answer a different type on different servers?</summary>

Each release family has its own service type, derived from the family before it; the client picks the one for the
release the server reports.
</details>

<details><summary>What does disposing the client do?</summary>

It signs out of the NetBrain session the client opened. A client that signed in with client credentials has no
session to end.
</details>

Next: [2. Read data](02-read-data.md).
