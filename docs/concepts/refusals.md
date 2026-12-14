<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Refusals and errors

Every NetBrain reply carries a status code, 790200 for success, and NetBrain sends a refusal with HTTP 200 as often
as with an HTTP error. The SDK reads the code on every reply, whatever the HTTP status, and gives each refusal a
**kind**:

| Kind | Means |
|---|---|
| Validation | a value NetBrain does not accept |
| NotFound | the thing named is not there |
| AlreadyExists | the thing to create is there already |
| LoginFailed, InvalidToken | the sign-in failed, or the session ended |
| Permission | the account may not do this |
| Busy | NetBrain is doing something that blocks this; try later |
| NotEnabled | the feature is turned off on this server |
| ServerError | anything else NetBrain reports |
| NotSupported | your server's exact release does not document the call; refused here before sending, naming the release that added it |

## In C#

A refusal is a `NetBrainApiException` with `Kind`, NetBrain's `StatusCode` and `StatusDescription`, the
`HttpStatus`, and the call's `Method` and `Path`; catch it with `when (e.Kind == ...)`. The SDK's own refusals are the
same exception: a name that matches nothing has `Kind` `NotFound`, and a call the server's release lacks has `Kind`
`NotSupported` (nothing was sent). One `catch` handles them all.

- Lesson: [3. Changes and refusals](../learn/dotnet/03-changes-and-refusals.md)

## In PowerShell

A refusal is written as a warning and as an error whose id carries the kind, such as `NetBrainRefused.Permission`,
with a matching error category (`PermissionDenied`, `ObjectNotFound` and so on). Other failures have ids of their
own, such as `NetBrainUnreachable` and `NetBrainTimeout`. A release that lacks the command is
`NetBrainRefused.NotSupported`, and a name that matches nothing `NetBrainRefused.NotFound`.

- Lesson: [3. Change things safely](../learn/powershell/03-change-safely.md)
- Advanced: [Errors you can act on](../advanced/powershell/errors.md)
