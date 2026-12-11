#!/usr/bin/env bash
# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
#
# Rebuilds the endpoint catalog (schema/netbrain-api.json, embedded in the SDK), the version analysis
# (docs/api-versions.md, docs/api-versions.csv) and the upstream defects report (docs/upstream-defects.md,
# docs/upstream-defects.csv, from the mechanical checks plus the reviewed schema/upstream-defects.json) from the
# pinned NetBrain docs. Needs git and python3 only.
#
#   tools/regenerate-catalog.sh          regenerate
#   tools/regenerate-catalog.sh --check  regenerate, then fail if any generated file differs from the commit
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
sources="${NETBRAIN_SOURCES:-$root/.netbrain-sources}"
"$root/tools/fetch-netbrain-sources.sh"
python3 -I "$root/tools/NetBrainApiExtract/netbrain_api_extract.py" \
  --sources "$sources" \
  --lock "$root/tools/netbrain-sources.lock" \
  --catalog "$root/schema/netbrain-api.json" \
  --report "$root/docs/api-versions.md" \
  --csv "$root/docs/api-versions.csv"
python3 -I "$root/tools/NetBrainApiExtract/netbrain_api_defects.py" \
  --sources "$sources" \
  --lock "$root/tools/netbrain-sources.lock" \
  --known "$root/schema/upstream-defects.json" \
  --report "$root/docs/upstream-defects.md" \
  --csv "$root/docs/upstream-defects.csv"

if [ "${1:-}" = "--check" ]; then
  git -C "$root" diff --exit-code -- schema/netbrain-api.json docs/api-versions.md docs/api-versions.csv \
    docs/upstream-defects.md docs/upstream-defects.csv
fi
