<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# How it works

The ideas behind the SDK and the module, for developers and administrators alike. The
[decision records](../adr/README.md) hold the reasoning in full.

## Release families

NetBrain's REST API had one breaking release, R10.1, and every release since only adds endpoints. The project
groups releases into four **families**: 8.x (7.1 to R10.0a), R11 (R10.1 to R11.1b), R12 (R12 to R12.3a) and R13. A
client asks the server its release (Get Product Version) and uses its family's form of each call; you can also name
the family and skip the question.

In C#, each family is a service type derived from the one before, so code that needs R12 says so in a type and the
compiler holds it to that. In PowerShell, a command your server's release lacks stops with an error naming the
release it needs. ([ADR 0002](../adr/0002-version-services.md))

## Sessions

A NetBrain sign-in creates a server session. One client or connection keeps one session for every call, signs in
once however many calls wait, applies the working tenant and domain before any call uses it, and signs in again once
when NetBrain ends it. Disposing the client, `Disconnect-NBServer`, removing the module and closing PowerShell sign
out. Scheduled jobs use OAuth client credentials, which make no session, or sign in per command.
([ADR 0005](../adr/0005-sessions.md))

## The endpoint catalog

The project reads NetBrain's REST documentation of every release, pinned by commit, into a catalog of each
endpoint and the releases that document it ([endpoints by release](../api-versions.md)). The catalog ships inside the
SDK: every call, typed or sent with `SendAsync` and `Invoke-NBApi`, is checked against the release your server
reports before it is sent, so a call that release does not document is refused here (kind NotSupported, naming the
release that added it) rather than by an obscure error there. `WithReleaseCheck(false)` turns the check off for a
server running ahead of its documentation. ([ADR 0003](../adr/0003-upstream-pinning.md))

## NetBrain's own documentation

NetBrain's documentation disagrees with itself in thousands of places: a heading names one path and the example
calls another, a table spells a field one way and the example another, a status code means two things. Each defect
the project found and confirmed is recorded, with the evidence and how the SDK copes
([defects in NetBrain's documentation](../upstream-defects.md)). Where pages disagree, the SDK reads both spellings,
or sends the call where the examples send it and falls back on HTTP 404 to where the heading says.

NetBrain's documentation carries no licence, so none of its text is copied here; facts are cited by release, page
and line.

## Refusals

Every NetBrain reply carries a status code, 790200 for success, and NetBrain sends refusals with HTTP 200 as often
as with an HTTP error. The SDK reads the code on every reply and turns a refusal into `NetBrainApiException` with a
**kind** (Validation, NotFound, AlreadyExists, LoginFailed, InvalidToken, Permission, Busy, NotEnabled,
ServerError, and NotSupported for a call refused before sending); PowerShell errors carry the same kind in their id, such as `NetBrainRefused.Permission`.

## Secrets and logs

Secrets enter only as a `SecureString` or `PSCredential` in PowerShell, and through the builder in C#. Records that
hold one leave it out of their text. No log event carries a token, a password, a secret or a body
([log events](../reference/log-events.md)).

## Output and help

Each record has a default PowerShell view of the columns an administrator scans for, never ids or secrets
([ADR 0006](../adr/0006-powershell-views.md)). Every command has help with examples that are checked against the
module at each build, and the same pages are the [cmdlet reference](../reference/Community.NetBrain/Community.NetBrain.md)
([ADR 0007](../adr/0007-cmdlet-help.md)).
