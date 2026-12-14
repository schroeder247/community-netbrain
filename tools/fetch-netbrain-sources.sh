#!/usr/bin/env bash
# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. If a copy of the MPL was not distributed with this
# file, You can obtain one at https://mozilla.org/MPL/2.0/.
# SPDX-FileCopyrightText: 2026 Community NetBrain contributors
# SPDX-License-Identifier: MPL-2.0
#
# Fetches the NetBrain API documentation pinned in tools/netbrain-sources.lock into $NETBRAIN_SOURCES
# (default .netbrain-sources/<doc-version>, git-ignored). Only the Markdown under "REST APIs Documentation" is checked
# out; nothing is executed. A checkout already at its pinned commit is kept.
#
#   tools/fetch-netbrain-sources.sh            every pinned version
#   tools/fetch-netbrain-sources.sh R12.3a R13 only those
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
lock="$root/tools/netbrain-sources.lock"
dest="${NETBRAIN_SOURCES:-$root/.netbrain-sources}"
mkdir -p "$dest"

wanted=" $* "
grep -v '^#' "$lock" | grep -v '^[[:space:]]*$' | while read -r version _ commit; do   # _: the family column
  if [ $# -gt 0 ] && [[ "$wanted" != *" $version "* ]]; then continue; fi
  dir="$dest/$version"
  url="https://github.com/NetBrainAPI/NetBrain-REST-API-$version.git"
  if [ -d "$dir/.git" ] && [ "$(git -C "$dir" rev-parse HEAD 2>/dev/null)" = "$commit" ]; then
    echo "kept    $version $commit"
    continue
  fi
  rm -rf "$dir"
  git init -q "$dir"
  git -C "$dir" remote add origin "$url"
  git -C "$dir" sparse-checkout set --no-cone '/REST APIs Documentation/**/*.md' '/README.md' >/dev/null
  git -C "$dir" fetch -q --depth 1 --filter=blob:none origin "$commit"
  git -C "$dir" -c advice.detachedHead=false checkout -q FETCH_HEAD
  actual="$(git -C "$dir" rev-parse HEAD)"
  if [ "$actual" != "$commit" ]; then
    echo "error: $version checked out $actual, the lock pins $commit" >&2
    exit 1
  fi
  echo "fetched $version $commit"
done
