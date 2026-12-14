<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 0007. Cmdlet help

- **Status:** Accepted
- **Date:** 2026-12-12

## Context

The module shipped no help files, so `Get-Help` showed auto-generated syntax with no descriptions [S4]. The cmdlets'
doc comments already gave every command a synopsis and description and every parameter a sentence, but nothing
reached the shell, and no command had an example. Microsoft's guidance for binary modules is to write help as
Markdown with Microsoft.PowerShell.PlatyPS and convert it to MAML, rather than hand-write XML [S1, S5].

## Decision

1. **platyPS 1.0 Markdown is the cmdlet reference**: one page per cmdlet and a module page in
   `docs/reference/Community.NetBrain/`, in platyPS's own schema, so `Update-MarkdownCommandHelp` can bring them in
   line with the module as it changes [S1, S2]. The same pages are the reference on the documentation site and on
   GitHub.
2. **What a command and its parameters are is written once, in code.** `tools/update-help.ps1` writes each page's
   synopsis, description and parameter text from the cmdlet's doc comments on every run (`<para type="synopsis">`,
   `<para type="description">`, the parameter's `<summary>`), and each output type's description from the SDK's
   doc comments. Inputs are described from the parameters that bind from the pipeline, aliases from the manifest.
3. **How a command is used is written in the page**: its examples, notes and related links. A run keeps them, and
   adds the commands of the same noun and the about topic to the related links.
4. **Help ships in the module**: `en-US/Community.NetBrain.PowerShell.dll-Help.xml`, exported by platyPS from the
   pages, and `en-US/about_Community.NetBrain.help.txt`, converted from `docs/reference/about_Community.NetBrain.md`
   because platyPS does not write about topics [S3, S6]. The conversion keeps the layout `Get-Help` needs (TOPIC, the
   name, SYNOPSIS, four-space indents), lines within 80 columns and UTF-8 with a byte order mark [S4].
5. **`Get-Help -Online` opens the page on the project's site**: each page's `HelpUri` is its GitHub address, which
   platyPS writes as the first related link [S5]. Related links to other pages keep their relative address in
   Markdown and lose it in the MAML, where `Get-Help` would take a relative address for the online page and fail.
6. **Every page has examples that work against the module as built.** `HelpTests` parses each example and checks
   that it calls its command, that every command it names exists, and that every parameter and positional value
   binds; it also checks that the MAML matches the pages and the doc comments, and that `Get-Help` reads both files.
   `tools/update-help.ps1 -Check` fails when a page or the MAML is out of date.

## Consequences

Changing a synopsis or parameter text means changing the doc comment and running `tools/update-help.ps1`; a page's
examples are edited in the page. The generator needs PowerShell 7.6 and platyPS 1.0 on the contributor's machine,
while the tests that guard the result run in `dotnet test`. Examples cannot run without a NetBrain server, so the
tests check that they bind, not what they return.

## Sources

Read on 2026-12-12.

| | Source | What it settled |
|---|---|---|
| S1 | Microsoft Learn, [Create new command help Markdown using Microsoft.PowerShell.PlatyPS](https://learn.microsoft.com/powershell/utility-modules/platyps/step-1-create-new-markdown-help) | Markdown templates per command and a module page, filled in by hand, then tested and converted to MAML |
| S2 | Microsoft Learn, [Update Markdown help files using Microsoft.PowerShell.PlatyPS](https://learn.microsoft.com/powershell/utility-modules/platyps/step-1-update-markdown-help) | `Update-MarkdownCommandHelp` keeps written content and adds what the module gained |
| S3 | Microsoft Learn, [Convert and publish the help files](https://learn.microsoft.com/powershell/utility-modules/platyps/step-4-convert-publish-help) | MAML and about files ship in a culture folder such as `en-US` beside the module |
| S4 | Microsoft Learn, [Writing Help for PowerShell Modules](https://learn.microsoft.com/powershell/scripting/developer/help/writing-help-for-windows-powershell-modules) | Auto-generated help without help files; the about topic's layout, line length and encoding |
| S5 | Microsoft Learn, [Supporting Online Help](https://learn.microsoft.com/powershell/scripting/developer/help/supporting-online-help) | `Get-Help -Online` takes the first related link's URI, then `HelpUri`; hand-written MAML is discouraged |
| S6 | Microsoft Learn, [Types of help in PowerShell](https://learn.microsoft.com/powershell/utility-modules/platyps/types-of-help) | platyPS writes command help, not about topics |
