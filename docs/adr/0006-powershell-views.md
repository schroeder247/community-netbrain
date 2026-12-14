<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 0006. PowerShell default views

- **Status:** Accepted
- **Date:** 2026-12-12

## Context

The module writes 78 record types, and only six had a view. Without one, PowerShell lists a record's first properties,
or all of them as a list once there are more than four. An admin then sees GUIDs, raw payloads and empty extension
tables before a name. The views that did exist led with the tenant's and domain's GUIDs.

## Decision

1. Every type a command declares in `[OutputType]` has a view in `Community.NetBrain.format.ps1xml`. A view for a base
   type covers the types derived from it.
2. Columns are chosen for each record by what an admin scans for, not by a rule over property names. A view leads with
   the record's name (a device's hostname, a user's user name, an event's device), then its description, then the
   state, time and count fields that tell one row from the next. Lists show as a joined string or a count.
3. GUIDs, hashes, secrets and raw payloads stay off views. They remain on the object, and `Format-List *` and
   `Select-Object *` still show them. An id that people read and type is a name, and may be shown: incident numbers,
   AWS account numbers, VLAN ids, front server names and the portal id of an incident ticket.
4. Tables are the default. A record that is one wide object per call, such as the licence summary, is a list.
5. `ViewTests` checks that every output type has a view, that every column names a property of its type, that every
   script block parses, that no view shows a GUID id or a secret, and that each view formats an empty record without
   an error.

## Consequences

A property added to a record does not show until its view is changed, and a reviewer decides whether it should.
Scripts are unaffected: views change only what PowerShell prints, never what a pipeline passes on.
