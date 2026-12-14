<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Sessions and sign-in

A NetBrain sign-in creates a server session, and NetBrain allows each user only so many. The SDK and the module treat
a session as something to keep, share and always end.

- **One session, shared.** One client (or one PowerShell connection) keeps one session for every call. It signs in
  on first need, once however many calls are waiting, and applies the working tenant and domain before any call uses
  the session.
- **Signed in again once.** When NetBrain ends the session (an idle timeout, a restart), the next call signs in again
  once and carries on.
- **Always signed out.** Disposing the client, `Disconnect-NBServer`, removing the module and closing PowerShell all
  sign out, each bounded to five seconds.
- **No session at all.** On R12 and later, OAuth client credentials and Token User tokens create no session to leave
  behind: the right choice for a scheduled job.

## In C#

`await using` the client, or let the dependency injection container own it. Build one client per server and share
it: it is safe to use from many threads at once.

- Lesson: [1. A first client](../learn/dotnet/01-first-client.md) and [5. In an application](../learn/dotnet/05-in-an-application.md)
- Advanced: [Concurrency, lifetime and the HTTP pipeline](../advanced/dotnet/http-pipeline.md)

## In PowerShell

`Connect-NBServer` keeps the connection for the PowerShell session. For a scheduled job, connect with
`-ClientCredential` (no session), or add `-SessionPerCommand`: each command then signs in and out around itself, so a
killed job leaves nothing open.

- Lesson: [5. Automate](../learn/powershell/05-automate.md)
- Guide: [Work with several servers](../guides/powershell/several-servers.md)

The reasoning is in [ADR 0005](../adr/0005-sessions.md).
