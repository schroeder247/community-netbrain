<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 0003. NetBrain's documentation pinned by commit, never vendored

- **Status:** Accepted
- **Date:** 2026-12-11

## Context

NetBrain describes its API only in Markdown pages (no OpenAPI). The repositories carry no licence and are edited in
place: R11.1b to R13 all changed on 2026-12-01.

## Decision

1. `tools/netbrain-sources.lock` pins each release's repository by commit and names the four service families' pins.
   `tools/fetch-netbrain-sources.sh` checks each commit out (Markdown only) into the git-ignored `.netbrain-sources/`.
2. `tools/regenerate-catalog.sh` reads them with `tools/NetBrainApiExtract` (Python, standard library) and writes
   `schema/netbrain-api.json` (embedded in the SDK), `docs/api-versions.*` and `docs/upstream-defects.*`. `--check`
   fails when they differ from the commit.
3. Only facts are kept; descriptions are this project's words.
4. Moving to a new release is one lock change, a regeneration and the code it calls for, in one commit.
