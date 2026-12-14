<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 0001. Repository layout and names

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

The project replaces an earlier pair, `NetBrain.Api` and `NetBrain.Api.PowerShell` (net8.0), with an SDK and module
built to the same standards as the maintainers' other SDKs (Community.Zabbix, Fathom).

## Decision

1. Project folders are `NetBrain.<Part>`; assemblies and packages are `Community.NetBrain.<Part>`; the root namespace
   is `Community.NetBrain`, and a file's namespace is its folder (IDE0130 is an error).
2. `src/NetBrain.Sdk` is the SDK: one folder per documentation area (`Devices`, `DeviceGroups`, `Discovery`,
   `Tenants`, `Topology`), `Services` for the per-family services (ADR 0002), `Catalog` for the endpoint catalog, and
   `Http` (internal) for the transport and wire shapes.
3. `src/NetBrain.PowerShell` is the module `Community.NetBrain` (binary cmdlets, `Commands/VerbNBNounCommand.cs`). The
   `NB` noun prefix is kept so scripts written for the earlier module keep working.
4. Libraries target the latest LTS and STS (net10.0, net11.0); the module and its tests target the LTS, which
   PowerShell 7.6 runs on.
5. Public surface is tracked in `PublicAPI.*.txt`; build policy, analyzers and banned APIs are those of the
   maintainers' other SDKs.

## Rejected

- **Partial classes per documentation area** (the earlier module): one large type that every release would have to copy.
