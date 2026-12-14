<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 0008. Documentation site

- **Status:** Accepted
- **Date:** 2026-12-12

## Context

The documentation was a README, a migration guide, decision records and two generated reports. Two kinds of reader
use the project and need different things: developers who write C# against the SDK, and NetBrain administrators who
script in PowerShell and do not read C#. Neither had a path from a first connection to unattended work, and the API
reference lived only in IntelliSense.

## Decision

1. **docfx builds one site** from the Markdown in the repository and the SDK's doc comments [S3, S4]: `docfx.json`
   at the root, output in `_site/`. The API reference documents the .NET 10 build of `Community.NetBrain.Sdk`
   (docfx documents one target framework [S3]); the cmdlet reference is the platyPS pages of
   [ADR 0007](0007-cmdlet-help.md). docfx and PowerShell are pinned as local tools in `.config/dotnet-tools.json`.
2. **The site follows Diátaxis's four forms** [S1, S2]: learning paths (tutorials, `docs/learn`), how-to guides
   (`docs/guides`), reference (the cmdlet and API references, the log events, the endpoint and defect reports) and
   explanation (`docs/concepts`). A tutorial teaches someone at study; a guide gets one task done for someone at
   work [S2], so the two are kept apart.
3. **Each audience has its own path and guides**: `docs/learn/powershell` and `docs/guides/powershell` hold no C#;
   `docs/learn/dotnet` and `docs/guides/dotnet` are for developers. Each path has five lessons, from a first
   connection to unattended work, and each lesson ends with exercises and questions with answers.
4. **No sample can drift from the code.** The C# on the site is included by region from `samples/NetBrain.Samples`,
   which the solution builds [S4]; the PowerShell on the site, in the about topic and in the README is parsed by
   `HelpTests`, and every command, parameter and position it uses must bind to the module as built. The log events
   page is written from the SDK's `[LoggerMessage]` declarations (`tools/update-log-events.py`) and checked by
   `LogEventTests`.
5. **Security advice is checked against the platform's own documentation**: for example, a credential saved with
   `Export-Clixml` is encrypted only on Windows [S5], so the pages recommend a secret vault for scheduled jobs.
6. **`dotnet docfx docfx.json --warningsAsErrors` is a gate**: a broken link or a missing snippet region fails it.

## Consequences

A new area of the SDK or module needs its reference only (doc comments, and the help page's examples); a new
concept needs a page in the right form. Samples are compiled but not run, as no NetBrain server is available to the
build. Pages included from samples show docfx's include syntax when read on GitHub rather than on the site.

## Sources

Read on 2026-12-12.

| | Source | What it settled |
|---|---|---|
| S1 | [Diátaxis](https://diataxis.fr/) | Four forms of documentation (tutorials, how-to guides, reference, explanation), organised around the reader's needs |
| S2 | Diátaxis, [The difference between a tutorial and how-to guide](https://diataxis.fr/tutorials-how-to/) | A tutorial serves someone at study, a how-to guide someone at work; the two are not to be mixed |
| S3 | docfx, [.NET API Docs](https://dotnet.github.io/docfx/docs/dotnet-api-docs.html) | API pages from projects; a multi-targeted project is documented for one framework, chosen with `TargetFramework` |
| S4 | docfx, [Markdown](https://dotnet.github.io/docfx/docs/markdown.html) | Code snippets included from source files by region (`[!code-csharp[](file#region)]`) |
| S5 | Microsoft Learn, [Export-Clixml](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/export-clixml) | Exported credentials are encrypted only on Windows; on Linux and macOS they are plain text |
