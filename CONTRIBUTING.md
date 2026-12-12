<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Contributing

## Gates

Every change passes, in this order:

```bash
dotnet build NetBrain.slnx -warnaserror
dotnet format whitespace NetBrain.slnx --verify-no-changes
dotnet test --solution NetBrain.slnx
tools/regenerate-catalog.sh --check
pwsh tools/update-help.ps1 -Check
```

A change to a public member is followed by `tools/refresh-public-api.sh`, and its `PublicAPI.Unshipped.txt` diff is
part of the review. A new or renamed cmdlet is followed by `python3 -I tools/update-module-manifest.py`.

## Help

The cmdlet help is platyPS Markdown in `docs/reference/Community.NetBrain/`, shipped as MAML in
`src/NetBrain.PowerShell/en-US/` ([ADR 0007](docs/adr/0007-cmdlet-help.md)). After changing a cmdlet or its doc
comments, build and run `pwsh tools/update-help.ps1`: it writes each page's synopsis, description and parameter text
from the doc comments, gives a new cmdlet its page, and exports the MAML and the about topic. A new page needs its
examples written by hand, and `dotnet test` checks that each one binds. The script needs PowerShell 7.6 and
Microsoft.PowerShell.PlatyPS 1.0 (`Install-PSResource Microsoft.PowerShell.PlatyPS -Version 1.0.4`).

## Rules

- Async members take an optional `CancellationToken` last and `ConfigureAwait(false)` every await; time is read and
  waited on through the injected `TimeProvider`; logging is `[LoggerMessage]` only (`BannedSymbols.txt` enforces most of this).
- A log message never carries a token, a password, a secret or a request or reply body.
- One public type per file; a file's namespace is its folder; cmdlets are `Commands/VerbNBNounCommand.cs`.
- A behaviour change comes with a test and a CHANGELOG line.

## NetBrain's documentation

It carries no licence. Never paste its text, examples or code into this repository; cite it as
`<release>/<page>:<line>` and describe it in your own words. Only facts (methods, paths, field names, status codes)
are kept, and `schema/` and `docs/api-versions.*` are generated from the pinned commits.

## Moving to a new NetBrain release

1. Add the release to `tools/netbrain-sources.lock` with its commit (and its family, if it starts one).
2. Run `tools/regenerate-catalog.sh` and review the diff of `schema/netbrain-api.json`, `docs/api-versions.md` and
   `docs/upstream-defects.md`.
3. Add or override in the family's service and area clients what the release changed; commit the lock, the
   regenerated files and the code together.
