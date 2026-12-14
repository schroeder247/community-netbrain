<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 0005. Session lifetime

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

A NetBrain login creates a server session that lives until `DELETE /V1/Session` or the server's idle timeout. The
earlier module signed in and out around every command, so that closing a PowerShell window could not leave a session
behind. That cost two extra calls per command, and its domain was re-applied without waiting, so a command could run
before its domain was set.

## Decision

1. A client signs in on first need, once however many calls wait, and applies the working tenant and domain before any
   caller gets the token. When NetBrain ends the session it signs in again once.
2. `DisposeAsync` and `SignOutAsync` end the session. The module signs out on `Disconnect-NBServer`, `Remove-Module`
   and process exit (normal exit and closing the host), each bounded to five seconds.
3. `Connect-NBServer -SessionPerCommand` keeps the earlier guarantee for unattended jobs: each command signs in once
   and signs out when it ends, stopped or not.
4. OAuth client credentials and Token User tokens (R12 and later) create no session to leave behind, and are
   recommended for scheduled jobs.

## Consequences

A process that is killed cannot sign out; its session ends at the server's idle timeout. That is the case
`-SessionPerCommand` and OAuth exist for.

## Amendments

- **2026-12-14, by [0009](0009-typed-bcl-fluent-api.md), to 2.** A client an application's container made
  (`AddNetBrainClient`) is ended by the container, which signs it out when it is disposed; a caller's `Dispose` or
  `DisposeAsync` of that client leaves it running. A client from `NetBrainClient.CreateBuilder()` is the caller's, as
  before.

