<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Contributing

Everyone taking part follows the [Code of Conduct](CODE_OF_CONDUCT.md). Report security issues privately, as
[SECURITY.md](SECURITY.md) describes, never in a public issue.

## Gates

Every change passes, in this order:

```bash
dotnet build NetBrain.slnx -warnaserror
dotnet format whitespace NetBrain.slnx --verify-no-changes
dotnet test --solution NetBrain.slnx
tools/regenerate-catalog.sh --check
python3 -I tools/update-log-events.py --check
python3 -I tools/sdk-coverage.py --check
shellcheck tools/*.sh
dotnet tool restore
dotnet pwsh tools/update-help.ps1 -Check
dotnet docfx docfx.json --warningsAsErrors
```

A change to a public member is followed by `tools/refresh-public-api.sh`, and its `PublicAPI.Unshipped.txt` diff is
part of the review. A new or renamed cmdlet is followed by `python3 -I tools/update-module-manifest.py`.

## Continuous integration

`.github/workflows/ci.yml` runs the gates on every pull request to main and every push to it: the build and both test
suites on Linux (Release, then the format, clean-tree and help checks and a pack, which runs package validation) and on
Windows and macOS (Debug), each suite held to its test floor, and, in a job without .NET, shellcheck, the catalog check
against NetBrain's pinned docs and the log event check. A test floor (`NetBrainTestFloor` in each test project, per
system) is the number of tests that suite executes today; a run that executes fewer fails, so a removed or undiscovered
test is a deliberate edit of that number. Raise the floor in the change that adds tests; `-p:NetBrainInnerLoop=true`
skips it for a filtered local run. `docs.yml` builds the site strictly when what it reads changes. No job talks to a
NetBrain server.
Two repository variables turn on what needs a setting first: `DEPLOY_PAGES` set to `true` publishes the site from main
to GitHub Pages (Settings > Pages > Source: GitHub Actions), at https://schroeder247.github.io/community-netbrain/, and `CODE_SCANNING` set to `true` runs CodeQL on the C#
and the workflows (a private repository needs GitHub Advanced Security). Dependabot proposes NuGet and action updates
weekly; the runtime family, PowerShell past 7.6 and the local tools move by hand (`.github/dependabot.yml` says why).
Actions are pinned by commit, with the tag in a comment.
Each place has one job: the README (what, install, a one-minute start), the wiki (learning paths, tutorials, recipes,
FAQ, troubleshooting) and the site (the complete guide and reference). Edit wiki pages under `wiki/`, never in the
wiki itself: `wiki.yml` publishes them on every push to main with `tools/build-wiki.py`, which writes compiled sample
regions inline and points `../docs/...` links at the site.

## Documentation

The site is built by docfx from `docfx.json` ([ADR 0008](docs/adr/0008-documentation-site.md)):
`dotnet docfx docfx.json --serve` builds it into `_site/` and serves it locally. Pages are in four forms: learning
paths (`docs/learn`), how-to guides (`docs/guides`), reference, and explanation (`docs/concepts`); PowerShell pages
hold no C#. C# on a page is included from `samples/NetBrain.Samples` by region, never pasted, and PowerShell on a
page must bind to the module (`dotnet test` checks it). After adding or changing a `[LoggerMessage]`, run
`python3 -I tools/update-log-events.py`.

## Help

The cmdlet help is platyPS Markdown in `docs/reference/Community.NetBrain/`, shipped as MAML in
`src/NetBrain.PowerShell/en-US/` ([ADR 0007](docs/adr/0007-cmdlet-help.md)). After changing a cmdlet or its doc
comments, build and run `dotnet pwsh tools/update-help.ps1`: it writes each page's synopsis, description and parameter text
from the doc comments, gives a new cmdlet its page, and exports the MAML and the about topic. A new page needs its
examples written by hand, and `dotnet test` checks that each one binds. The script needs PowerShell 7.6 and
Microsoft.PowerShell.PlatyPS 1.0 (`Install-PSResource Microsoft.PowerShell.PlatyPS -Version 1.0.4`); `dotnet tool
restore` provides PowerShell itself as `dotnet pwsh`.

## Rules

- Public API is fluent and type-safe and follows the Framework Design Guidelines; [ADR 0009](docs/adr/0009-api-design-principles.md)
  says what that means here, and a pull request that departs from it says why.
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
   Then run `python3 -I tools/sdk-coverage.py --summary`: it lists every endpoint the release added that has no typed
   method yet, which `--check` (and CI) fails on until each is typed or listed in its `ALLOW_UNTYPED` with a reason.
3. Add or override in the family's service and area clients what the release changed; commit the lock, the
   regenerated files and the code together.
