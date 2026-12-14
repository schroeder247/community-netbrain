#!/usr/bin/env bash
# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. If a copy of the MPL was not distributed with this
# file, You can obtain one at https://mozilla.org/MPL/2.0/.
# SPDX-FileCopyrightText: 2026 Community NetBrain contributors
# SPDX-License-Identifier: MPL-2.0
#
# Brings each library's PublicAPI.Unshipped.txt in line with its public surface: builds, then adds every symbol RS0016
# reports and removes every one RS0017 reports (a symbol already shipped is marked *REMOVED* instead), sorted, so a
# change to the surface is a reviewed diff. Repeats until the build reports neither, then fails unless the build passes.
#
#   tools/refresh-public-api.sh            every library under src/ that tracks its API
#   tools/refresh-public-api.sh src/X/X.csproj
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
if [ $# -gt 0 ]; then projects=("$@"); else projects=("$root/src/NetBrain.Sdk/NetBrain.Sdk.csproj" "$root/src/NetBrain.PowerShell/NetBrain.PowerShell.csproj"); fi
for project in "${projects[@]}"; do
  dir="$(cd "$(dirname "$project")" && pwd)"
  for _ in 1 2 3 4; do
    log="$(mktemp)"
    dotnet build "$project" -nologo -v q >"$log" 2>&1 || true
    if ! grep -qE 'RS001[67]' "$log"; then rm -f "$log"; break; fi
    python3 -I - "$dir/PublicAPI.Unshipped.txt" "$log" <<'PY'
import re, sys
path = sys.argv[1]
log = open(sys.argv[2], encoding='utf-8', errors='replace').read()
shipped_path = path.replace('PublicAPI.Unshipped.txt', 'PublicAPI.Shipped.txt')
shipped = set(open(shipped_path, encoding='utf-8').read().splitlines())
lines = [l for l in open(path, encoding='utf-8').read().splitlines() if l and l != '#nullable enable']
add = set(re.findall(r"RS0016: Symbol '(.+?)' is not part of the declared public API", log))
remove = set(re.findall(r"RS0017: Symbol '(.+?)' is part of the declared API", log))
# A symbol that shipped is removed by marking it, as the analyzer expects; one only in Unshipped is simply dropped.
add |= {'*REMOVED*' + r for r in remove if r in shipped}
kept = sorted((set(lines) - remove) | add, key=lambda s: (s.lower(), s))
open(path, 'w', encoding='utf-8', newline='\n').write('#nullable enable\n' + '\n'.join(kept) + '\n')
print(f'+{len(add)} -{len(remove)}')
PY
    rm -f "$log"
  done
  log="$(mktemp)"
  if ! dotnet build "$project" -nologo -v q >"$log" 2>&1; then
    echo "the build of ${dir#"$root"/} still fails; nothing more to refresh:" >&2
    grep -E ' error ' "$log" | sed -E 's/ \[.*//' | sort -u | head -20 >&2
    rm -f "$log"
    exit 1
  fi
  rm -f "$log"
  echo "refreshed ${dir#"$root"/} ($(grep -vc '^#' "$dir/PublicAPI.Unshipped.txt") entries)"
done
