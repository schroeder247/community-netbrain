<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 3. Changes and refusals

In this lesson you make a change and handle what NetBrain says when it refuses.

## Refusals by kind

[!code-csharp[](../../../samples/NetBrain.Samples/ErrorsAndChanges.cs#refusals)]

NetBrain answers a refusal with its own status code, sometimes with HTTP 200 and sometimes with an HTTP error; its
documentation never says which. `NetBrainApiException` carries both, the call's method and path, and a
`Kind` that groups the codes: `Validation`, `NotFound`, `AlreadyExists`, `LoginFailed`, `InvalidToken`,
`Permission`, `Busy`, `NotEnabled` or `ServerError`. An expired session (`InvalidToken`) is signed in again
once for you.

## Not found

[!code-csharp[](../../../samples/NetBrain.Samples/ErrorsAndChanges.cs#notfound)]

Where a method looks something up by name, a name that matches nothing is `NetBrainNotFoundException`, a
`KeyNotFoundException`. Each read by key has a `FindAsync` beside its `GetAsync` that answers `null` instead, for code
that expects a miss; a handle such as `netbrain.Devices["core1"]` has both.

## Not on this release

[!code-csharp[](../../../samples/NetBrain.Samples/ErrorsAndChanges.cs#version)]

## Secrets and logs

Secrets go in through the builder or method parameters and never into a log: the SDK logs sign-ins, refusals and
calls by endpoint, never a token, a password or a body. Records that hold a secret (a portal ticket, a database
password) leave it out of `ToString()`.

## Exercises

1. Create a site that exists already and handle `AlreadyExists`.
2. Sign in with a user who lacks a privilege and handle `Permission`.
3. Delete a user name that does not exist and catch `NetBrainNotFoundException`.
4. Look up a hostname that does not exist with `FindAsync`, then with `GetAsync`, and compare.

## Check yourself

<details><summary>Why classify by <code>Kind</code> rather than by HTTP status?</summary>

NetBrain sends many refusals with HTTP 200; the kind comes from NetBrain's own status code, which every reply carries.
</details>

<details><summary>What happens when the session expires in the middle of a run?</summary>

The client signs in again once and repeats the call; a second refusal is thrown.
</details>

Next: [4. Long-running work](04-long-running-work.md).
