<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 0002. One service per release family, over a shared core

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

NetBrain publishes one documentation repository per release (18 from V7.1a1 to R13). Read side by side
([api-versions.md](../api-versions.md)), they show one breaking release, R10.1 (tenant and domain creation moved to
`/V3`; Calculate Path, Shared Device Settings and Trigger Run redesigned; group devices by query instead of path), and
from then on only additions: R11.1b 173 endpoints, R12.3a 228, R13 245. 128 endpoints are common to all families.

## Decision

1. A **release family** is a run of releases with one surface: `V8` (7.1–R10.0a), `R11` (R10.1–R11.1b), `R12`
   (R12–R12.3a), `R13`. `NetBrainServiceVersion` names them.
2. `NetBrainService` is the **core**: one client per area, with the calls every family shares. `NetBrainV8Service`
   derives from it and overrides the calls R10.1 changed. `NetBrainR11Service` derives from it; `NetBrainR12Service` from
   R11's, `NetBrainR13Service` from R12's, each adding what its release added. An override is a derived area client
   exposed through a covariant property (`NetBrainR12Service.Topology` is a `NetBrainR12TopologyClient`).
3. The client picks the service from `GET /V1/System/ProductVersion`, or from a family the caller pins.
   `GetServiceAsync<TService>()` answers a family's service when the server's family is that one or newer.
4. Every endpoint, typed or not, is reachable with `SendAsync`, refused before sending when the family's documentation
   does not have it (ADR 0003).
5. The generic envelope unwrap of the earlier SDK is kept: every reply derives from `NetBrainEnvelope`, and one
   `SendAsync<TEnvelope, TResult>` turns any reply into its result or a `NetBrainApiException`.

## Rejected

- **A full client per release**: the four families share 128 endpoints and each later one adds to the last, so copies
  would differ in a handful of calls.
- **One merged model with run-time gates on every member** (the Zabbix SDK's shape): NetBrain's changes are whole
  calls moving or redesigning, which a derived client says more plainly than a gate.

## Consequences

A family can only add or override, never remove; R10.1 onward has removed nothing, and `V8` branches off the core.

## Amendments

- **2026-12-11, to the context.** The catalog now reads 8.x Get Device Group as the list call its URL line and
  examples make, not the group name its heading adds (docs/upstream-defects.md, HEADING-URL-504c27): 129 endpoints are
  common to all families, 258 across all releases.
