#!/usr/bin/env bash
# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. If a copy of the MPL was not distributed with this
# file, You can obtain one at https://mozilla.org/MPL/2.0/.
# SPDX-FileCopyrightText: 2026 Community NetBrain contributors
# SPDX-License-Identifier: MPL-2.0
#
# Rebuilds the endpoint catalog (schema/netbrain-api.json, embedded in the SDK), the version analysis
# (docs/api-versions.md, docs/api-versions.csv) and the upstream defects report (docs/upstream-defects.md,
# docs/upstream-defects.csv, from the mechanical checks plus the reviewed schema/upstream-defects.json) from the
# pinned NetBrain docs. Needs git and python3 only.
#
#   tools/regenerate-catalog.sh          regenerate
#   tools/regenerate-catalog.sh --check  generate into a temporary folder and fail if any file differs from the
#                                        working tree's; nothing in the working tree is written
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
sources="${NETBRAIN_SOURCES:-$root/.netbrain-sources}"
generated=(schema/netbrain-api.json docs/api-versions.md docs/api-versions.csv docs/upstream-defects.md docs/upstream-defects.csv)
out="$root"
if [ "${1:-}" = "--check" ]; then
  out="$(mktemp -d)"
  trap 'rm -rf "$out"' EXIT
  mkdir -p "$out/schema" "$out/docs"
fi
"$root/tools/fetch-netbrain-sources.sh"
python3 -I "$root/tools/NetBrainApiExtract/netbrain_api_extract.py" \
  --sources "$sources" \
  --lock "$root/tools/netbrain-sources.lock" \
  --catalog "$out/schema/netbrain-api.json" \
  --report "$out/docs/api-versions.md" \
  --csv "$out/docs/api-versions.csv"
python3 -I "$root/tools/NetBrainApiExtract/netbrain_api_defects.py" \
  --sources "$sources" \
  --lock "$root/tools/netbrain-sources.lock" \
  --known "$root/schema/upstream-defects.json" \
  --report "$out/docs/upstream-defects.md" \
  --csv "$out/docs/upstream-defects.csv"

if [ "${1:-}" = "--check" ]; then
  stale=0
  for file in "${generated[@]}"; do
    if ! cmp -s "$root/$file" "$out/$file"; then
      echo "out of date: $file (run tools/regenerate-catalog.sh)" >&2
      diff -u "$root/$file" "$out/$file" | head -20 >&2 || true
      stale=1
    fi
  done
  exit "$stale"
fi
