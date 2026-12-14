#!/usr/bin/env pwsh
# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. If a copy of the MPL was not distributed with this
# file, You can obtain one at https://mozilla.org/MPL/2.0/.
# SPDX-FileCopyrightText: 2026 Community NetBrain contributors
# SPDX-License-Identifier: MPL-2.0

<#
.SYNOPSIS
    Brings the cmdlet help up to date: the platyPS markdown in docs/reference/Community.NetBrain and the MAML help that
    Get-Help reads, in src/NetBrain.PowerShell/en-US.

.DESCRIPTION
    The cmdlets' doc comments own what each command and parameter is. A run writes their synopsis, description and
    parameter text into the markdown, and each output type's summary from the SDK's doc comments. The markdown owns
    how a command is used: its examples, notes and related links, which a run keeps. A new cmdlet gets a page, a
    removed one loses its page, and the syntax and parameter tables follow the built module. Then the module page and
    the MAML are written from the markdown (docs/adr/0007-cmdlet-help.md).

    Needs PowerShell 7.6 or later, Microsoft.PowerShell.PlatyPS 1.0 (Install-PSResource Microsoft.PowerShell.PlatyPS
    -Version 1.0.4), and the module built: dotnet build NetBrain.slnx.

.PARAMETER Configuration
    The build configuration whose module is read. Debug by default.

.PARAMETER Check
    Changes no file: fails, listing the files a run would change, when the markdown or the MAML is out of date.

.EXAMPLE
    ./tools/update-help.ps1

    Brings every page and the MAML up to date after a cmdlet or its doc comments changed.

.EXAMPLE
    ./tools/update-help.ps1 -Check

    Fails when the help is out of date, as a gate before a commit.
#>
[CmdletBinding()]
param(
    [string] $Configuration = 'Debug',
    [switch] $Check
)

$ErrorActionPreference = 'Stop'

$moduleName = 'Community.NetBrain'
$root = Split-Path -Parent $PSScriptRoot
$build = Join-Path $root "src/NetBrain.PowerShell/bin/$Configuration/net10.0"
$committedDocs = Join-Path $root "docs/reference/$moduleName"
$committedHelp = Join-Path $root 'src/NetBrain.PowerShell/en-US'
$helpFile = 'Community.NetBrain.PowerShell.dll-Help.xml'

if (-not (Get-Module -ListAvailable Microsoft.PowerShell.PlatyPS | Where-Object { $_.Version.Major -eq 1 })) {
    throw 'Microsoft.PowerShell.PlatyPS 1.0 is needed: Install-PSResource Microsoft.PowerShell.PlatyPS -Version 1.0.4'
}
Import-Module Microsoft.PowerShell.PlatyPS -MinimumVersion 1.0.0 -MaximumVersion 1.999.999
if (-not (Test-Path (Join-Path $build "$moduleName.psd1"))) {
    throw "The module is not built in $build; run: dotnet build NetBrain.slnx -c $Configuration"
}
$module = Import-Module (Join-Path $build "$moduleName.psd1") -Force -PassThru

# A check works on copies, so nothing committed changes.
if ($Check) {
    $work = Join-Path ([IO.Path]::GetTempPath()) ("nb-help-" + [guid]::NewGuid().ToString('n'))
    $docsRoot = Join-Path $work 'docs'
    $docs = Join-Path $docsRoot $moduleName
    $help = Join-Path $work 'en-US'
    New-Item -ItemType Directory -Force $docs, $help | Out-Null
    if (Test-Path $committedDocs) { Copy-Item (Join-Path $committedDocs '*') $docs -Recurse }
    if (Test-Path $committedHelp) { Copy-Item (Join-Path $committedHelp '*') $help -Recurse }
}
else {
    $docsRoot = Split-Path -Parent $committedDocs
    $docs = $committedDocs
    $help = $committedHelp
    New-Item -ItemType Directory -Force $docs, $help | Out-Null
}

# The doc comments, by member name: the module's for commands and parameters, the SDK's for output types.
$comments = @{}
foreach ($file in "$build/Community.NetBrain.PowerShell.xml", "$build/Community.NetBrain.Sdk.xml") {
    foreach ($member in ([xml](Get-Content -Raw $file)).doc.members.member) { $comments[$member.name] = $member }
}

function ConvertTo-HelpText([System.Xml.XmlNode] $node) {
    if ($null -eq $node) { return '' }
    $text = $node.InnerXml
    $text = [regex]::Replace($text, '<see\s+langword="([^"]+)"\s*/>', { param($m) if ($m.Groups[1].Value -in 'null', 'true', 'false') { '$' + $m.Groups[1].Value } else { $m.Groups[1].Value } })
    $text = [regex]::Replace($text, '<see\s+cref="[A-Z]:([^"]+)"\s*/>', { param($m) ($m.Groups[1].Value -replace '\(.*$', '' -split '\.')[-1] -replace '`\d+$', '' })
    $text = [regex]::Replace($text, '<see\s+cref="[A-Z]:[^"]+"\s*>(.*?)</see>', '$1')
    $text = [regex]::Replace($text, '<paramref\s+name="([^"]+)"\s*/>', '$1')
    $text = [regex]::Replace($text, '<typeparamref\s+name="([^"]+)"\s*/>', '$1')
    $text = [regex]::Replace($text, '<c>(.*?)</c>', '`$1`')
    $text = [regex]::Replace($text, '<[^>]+>', '')
    $text = [System.Net.WebUtility]::HtmlDecode($text)
    ($text -split '\r?\n' | ForEach-Object { $_.Trim() } | Where-Object { $_ }) -join ' '
}

function Get-Para([System.Xml.XmlNode] $member, [string] $type) {
    if ($null -eq $member) { return '' }
    ConvertTo-HelpText ($member.SelectSingleNode("summary/para[@type='$type']"))
}

# A parameter's text: its own summary, else the first base type's that has one (inheritdoc and inherited parameters).
function Get-ParameterText([type] $type, [string] $name) {
    for ($t = $type; $null -ne $t -and $t -ne [object]; $t = $t.BaseType) {
        $member = $comments["P:$($t.FullName).$name"]
        if ($null -ne $member -and $member.SelectSingleNode('summary')) { return ConvertTo-HelpText $member.SelectSingleNode('summary') }
    }
    ''
}

$projectUri = "$($module.PrivateData.PSData.ProjectUri)".TrimEnd('/')
$aliases = @{}
foreach ($alias in Get-Command -Module $moduleName -CommandType Alias) {
    if (-not $aliases.ContainsKey($alias.ResolvedCommandName)) { $aliases[$alias.ResolvedCommandName] = [System.Collections.Generic.List[string]]::new() }
    $aliases[$alias.ResolvedCommandName].Add($alias.Name)
}

$commands = @(Get-Command -Module $moduleName -CommandType Cmdlet | Sort-Object Name)
$problems = [System.Collections.Generic.List[string]]::new()
$helpObjects = foreach ($command in $commands) {
    $page = Join-Path $docs "$($command.Name).md"
    if (Test-Path $page) { Update-MarkdownCommandHelp -Path $page -NoBackup | Out-Null }
    else { New-MarkdownCommandHelp -CommandInfo $command -OutputFolder $docsRoot -Force | Out-Null }

    $type = $command.ImplementingType
    $member = $comments["T:$($type.FullName)"]
    $commandHelp = Import-MarkdownCommandHelp -Path $page
    # A parameter renamed in the module, its old name kept as an alias, leaves its old section on the page: drop every
    # section the command no longer has a parameter for.
    foreach ($stale in @($commandHelp.Parameters | Where-Object { -not $command.Parameters.ContainsKey($_.Name) })) {
        [void]$commandHelp.Parameters.Remove($stale)
    }
    $commandHelp.Synopsis = Get-Para $member 'synopsis'
    $commandHelp.Description = Get-Para $member 'description'
    if (-not $commandHelp.Synopsis) { $problems.Add("$($command.Name): its class has no <para type=""synopsis"">") }
    foreach ($parameter in $commandHelp.Parameters) {
        $parameter.Description = switch ($parameter.Name) {
            'WhatIf' { 'Shows what the command would change, without changing it.' }
            'Confirm' { 'Asks for confirmation before each change.' }
            'First' { 'Writes at most this many items; reading stops once they are written.' }
            'Skip' { 'Leaves out this many items before writing any.' }
            'IncludeTotalCount' { 'Writes the number of items first, as an estimate when NetBrain does not say it.' }
            default { Get-ParameterText $type $parameter.Name }
        }
        if (-not $parameter.Description) { $problems.Add("$($command.Name) -$($parameter.Name): no doc comment") }
    }
    foreach ($output in $commandHelp.Outputs) {
        $typeName = $output.Typename -replace '\[\]$', ''
        $summary = if ($comments.ContainsKey("T:$typeName")) { ConvertTo-HelpText $comments["T:$typeName"].SelectSingleNode('summary') } else { '' }
        $output.Description = if ($summary) { $summary } elseif ($typeName -like 'System.*') { '' } else { $output.Description }
    }
    $commandHelp.Aliases = if ($aliases[$command.Name]) {
        ($aliases[$command.Name] | Sort-Object | ForEach-Object { "- $_" }) -join "`n"
    } else { 'This cmdlet has no aliases.' }
    # What binds from the pipeline, as the parameters declare it.
    $bindings = foreach ($parameter in $command.Parameters.Values) {
        $byValue = @($parameter.ParameterSets.Values | Where-Object ValueFromPipeline).Count -gt 0
        $byName = @($parameter.ParameterSets.Values | Where-Object ValueFromPipelineByPropertyName).Count -gt 0
        if ($byValue -or $byName) {
            $how = @()
            if ($byValue) { $how += 'by value' }
            if ($byName) { $how += 'by property name (' + ((@($parameter.Name) + @($parameter.Aliases)) -join ', ') + ')' }
            [pscustomobject]@{ Type = $parameter.ParameterType; Text = "-$($parameter.Name) takes it from the pipeline $($how -join ' or ')." }
        }
    }
    # The input types are those the parameters bind: a type no parameter takes any more is dropped, a new one added.
    $bound = @($bindings | ForEach-Object {
        $type = if ([Nullable]::GetUnderlyingType($_.Type)) { [Nullable]::GetUnderlyingType($_.Type) } else { $_.Type }
        [pscustomobject]@{ Type = $type; Text = $_.Text } })
    $takes = { param($typeName) @($bound | Where-Object { $_.Type.FullName -eq $typeName -or $_.Type.Name -eq $typeName -or "$($_.Type)" -eq $typeName }) }
    if ($bound) {
        foreach ($stale in @($commandHelp.Inputs | Where-Object { -not (& $takes $_.Typename) })) { [void]$commandHelp.Inputs.Remove($stale) }
        foreach ($type in @($bound.Type | Select-Object -Unique)) {
            if (-not @($commandHelp.Inputs | Where-Object { (& $takes $_.Typename) -and @(& $takes $_.Typename)[0].Type -eq $type })) {
                $commandHelp.Inputs.Add([Microsoft.PowerShell.PlatyPS.Model.InputOutput]::new($type.FullName, ''))
            }
        }
    }
    foreach ($inputType in $commandHelp.Inputs) {
        $taking = & $takes $inputType.Typename
        $inputType.Description = if ($taking) { ($taking.Text | Select-Object -Unique) -join ' ' } else { 'Taken from the pipeline by the parameters marked so in PARAMETERS.' }
    }
    if ($commandHelp.Notes -match '\{\{') { $commandHelp.Notes = '' }
    # Related links: those a page names, then the commands of the same noun and the module's about topic.
    $links = @($commandHelp.RelatedLinks | Where-Object { $_.LinkText -notmatch '\{\{' -and $_.Uri -notmatch '\{\{' })
    $commandHelp.RelatedLinks.Clear()
    $named = @{}
    $wanted = @($links) + @($commands | Where-Object { $_.Noun -eq $command.Noun -and $_.Name -ne $command.Name } |
        ForEach-Object { [Microsoft.PowerShell.PlatyPS.Model.Links]::new("$($_.Name).md", $_.Name) }) +
        [Microsoft.PowerShell.PlatyPS.Model.Links]::new("../about_$moduleName.md", "about_$moduleName")
    foreach ($link in $wanted) {
        if (-not $named.ContainsKey($link.LinkText)) { $named[$link.LinkText] = $true; $commandHelp.RelatedLinks.Add($link) }
    }
    # Get-Help -Online opens the page on the project's site; the date of a run is not the page's (git has it).
    $commandHelp.OnlineVersionUrl = "$projectUri/blob/main/docs/reference/$moduleName/$($command.Name).md"
    $commandHelp.Metadata['HelpUri'] = $commandHelp.OnlineVersionUrl
    $commandHelp.Metadata.Remove('ms.date')
    Export-MarkdownCommandHelp -CommandHelp $commandHelp -OutputFolder $docsRoot -Force | Out-Null
    $commandHelp
}

foreach ($stale in Get-ChildItem $docs -Filter '*.md' | Where-Object { $_.BaseName -ne $moduleName -and $_.BaseName -notin $commands.Name }) {
    Remove-Item $stale.FullName
}

$modulePage = Join-Path $docs "$moduleName.md"
$helpObjects | New-MarkdownModuleFile -OutputFolder $docsRoot -Force | Out-Null
$moduleHelp = Import-MarkdownModuleFile -Path $modulePage
$moduleHelp.Metadata.Remove('ms.date')
$moduleHelp | Export-MarkdownModuleFile -OutputFolder $docsRoot -Force | Out-Null

# The documentation site's contents for the reference: the module page, then every command.
# REUSE-IgnoreStart (the header the generated table of contents carries)
$toc = @(
    '# This Source Code Form is subject to the terms of the Mozilla Public'
    '# License, v. 2.0. If a copy of the MPL was not distributed with this'
    '# file, You can obtain one at https://mozilla.org/MPL/2.0/.'
    '# SPDX-FileCopyrightText: 2026 Community NetBrain contributors'
    '# SPDX-License-Identifier: MPL-2.0'
    # REUSE-IgnoreEnd
    '# Written by tools/update-help.ps1.'
    '- name: Overview'
    "  href: $moduleName.md"
    "- name: about_$moduleName"
    "  href: ../about_$moduleName.md"
) + ($commands | ForEach-Object { "- name: $($_.Name)"; "  href: $($_.Name).md" })
[IO.File]::WriteAllText((Join-Path $docs 'toc.yml'), ($toc -join "`n") + "`n")

$maml = Join-Path ([IO.Path]::GetTempPath()) ("nb-maml-" + [guid]::NewGuid().ToString('n'))
# Get-Help takes a related link's address for the online page, which must be absolute: the MAML keeps a relative
# link's text alone, while the markdown keeps the address for the site and for GitHub.
foreach ($commandHelp in $helpObjects) {
    foreach ($link in $commandHelp.RelatedLinks) { if ($link.Uri -notmatch '^https?://') { $link.Uri = '' } }
}
$helpObjects | Export-MamlCommandHelp -OutputFolder $maml -Force | Out-Null
Copy-Item (Get-ChildItem $maml -Recurse -Filter $helpFile | Select-Object -First 1).FullName (Join-Path $help $helpFile) -Force
Remove-Item $maml -Recurse -Force

# The about topic: written in markdown beside the reference, read by Get-Help as plain text. Get-Help needs TOPIC on
# the first line, the name on the second, SYNOPSIS on the fourth and its text on the fifth, each indented four spaces;
# lines stay within 80 columns, in UTF-8 with a byte order mark (about_Writing_Help in docs/adr/0007-cmdlet-help.md).
$aboutPage = Join-Path (Split-Path -Parent $committedDocs) "about_$moduleName.md"
if (Test-Path $aboutPage) {
    # The page's HTML comments (its licence header) are not the topic's text.
    $markdown = [regex]::Replace((Get-Content -Raw $aboutPage), '<!--.*?-->', '', 'Singleline')
    $lines = [System.Collections.Generic.List[string]]::new()
    $block = [System.Collections.Generic.List[string]]::new()
    $listItem = $false
    $flush = {
        if ($block.Count) {
            # Inline markup is stripped once the block's lines are joined, so markup that wraps a line goes too.
            $text = ($block -join ' ') -replace '\[([^\]]+)\]\([^)]+\)', '$1' -replace '\*\*([^*]+)\*\*', '$1' -replace '`([^`]+)`', '$1'
            $prefix = if ($listItem) { '    - ' } else { '    ' }
            $line = $prefix
            $fresh = $true
            foreach ($word in $text -split '\s+' | Where-Object { $_ }) {
                if (-not $fresh -and $line.Length + 1 + $word.Length -gt 80) {
                    $lines.Add($line)
                    $line = if ($listItem) { '      ' } else { '    ' }
                    $fresh = $true
                }
                $line += $(if ($fresh) { $word } else { " $word" })
                $fresh = $false
            }
            $lines.Add($line)
            $block.Clear()
        }
    }
    $inCode = $false
    $afterHeading = $false
    foreach ($line in $markdown -split '\r?\n') {
        if ($line -match '^```') {
            & $flush
            if ($inCode -and $lines.Count -and $lines[-1] -ne '') { $lines.Add('') }
            $inCode = -not $inCode
            continue
        }
        if ($inCode) { $lines.Add("        $line"); continue }
        if ($line -match '^#\s+(.*)$') { & $flush; $lines.Add('TOPIC'); $lines.Add("    $($Matches[1])"); $afterHeading = $false; continue }
        if ($line -match '^#+\s+(.*)$') {
            & $flush
            if ($lines.Count -and $lines[-1] -ne '') { $lines.Add('') }
            $lines.Add($Matches[1].ToUpperInvariant())
            $afterHeading = $true
            continue
        }
        if ($line -match '^\s*$') {
            & $flush
            # A heading's text follows it on the next line: Get-Help reads SYNOPSIS's on the fifth.
            if (-not $afterHeading -and $lines.Count -and $lines[-1] -ne '') { $lines.Add('') }
            continue
        }
        if ($line -match '^\s*[-*]\s+(.*)$') { & $flush; $listItem = $true; $block.Add($Matches[1]); $afterHeading = $false; continue }
        if (-not $block.Count) { $listItem = $false }
        $block.Add($line.Trim())
        $afterHeading = $false
    }
    & $flush
    [IO.File]::WriteAllText((Join-Path $help "about_$moduleName.help.txt"), (($lines -join "`n").Trim() + "`n"), [Text.UTF8Encoding]::new($true))
}
else {
    $problems.Add("no about topic: $aboutPage")
}

if ($problems.Count) {
    $problems | ForEach-Object { Write-Warning $_ }
}

if ($Check) {
    $changed = [System.Collections.Generic.List[string]]::new()
    foreach ($pair in @(@($committedDocs, $docs, "docs/reference/$moduleName"), @($committedHelp, $help, 'src/NetBrain.PowerShell/en-US'))) {
        $old = @{}; $new = @{}
        if (Test-Path $pair[0]) { Get-ChildItem $pair[0] -File | ForEach-Object { $old[$_.Name] = Get-Content -Raw $_.FullName } }
        Get-ChildItem $pair[1] -File | ForEach-Object { $new[$_.Name] = Get-Content -Raw $_.FullName }
        foreach ($name in @($old.Keys) + @($new.Keys) | Sort-Object -Unique) {
            if ($old[$name] -cne $new[$name]) { $changed.Add("$($pair[2])/$name") }
        }
    }
    Remove-Item $work -Recurse -Force
    if ($changed.Count -or $problems.Count) {
        $changed | ForEach-Object { Write-Host "out of date: $_" }
        throw "The help is out of date; run ./tools/update-help.ps1 and commit the result."
    }
    Write-Host "help up to date: $($commands.Count) commands"
}
else {
    Write-Host "help written: $($commands.Count) commands, $docs and $(Join-Path $help $helpFile)"
}
