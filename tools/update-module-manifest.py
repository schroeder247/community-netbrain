# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. If a copy of the MPL was not distributed with this
# file, You can obtain one at https://mozilla.org/MPL/2.0/.
# SPDX-FileCopyrightText: 2026 Community NetBrain contributors
# SPDX-License-Identifier: MPL-2.0
"""Rewrites CmdletsToExport and AliasesToExport in Community.NetBrain.psd1 from the [Cmdlet] and [Alias] attributes of
the module's command classes, so the manifest never lists by hand what the code declares (ModuleShapeTests holds them
equal). Usage: python3 -I tools/update-module-manifest.py"""
import pathlib
import re

root = pathlib.Path(__file__).resolve().parent.parent
module = root / 'src' / 'NetBrain.PowerShell'
cmdlets, aliases = [], []
for source in sorted((module / 'Commands').glob('*.cs')):
    text = source.read_text(encoding='utf-8')
    found = re.search(r'\[Cmdlet\(Verbs\w+\.(\w+),\s*"(\w+)"', text)
    if not found:
        continue
    cmdlets.append(found.group(1) + '-' + found.group(2))
    # Only an [Alias] on the class (before the class line) names a command alias; parameter aliases come after it.
    head = text[:text.index('public sealed class')]
    for alias in re.findall(r'\[Alias\(([^)]*)\)\]', head):
        aliases.extend(re.findall(r'"([^"]+)"', alias))


def block(name, values):
    items = ',\n'.join("        '" + v + "'" for v in sorted(values))
    return f'    {name:<21}= @(\n{items}\n    )'


manifest = module / 'Community.NetBrain.psd1'
text = manifest.read_text(encoding='utf-8')
text = re.sub(r'    CmdletsToExport\s*=\s*@\((?:[^()]|\n)*?\)', block('CmdletsToExport', cmdlets), text, count=1)
text = re.sub(r'    AliasesToExport\s*=\s*@\((?:[^()]|\n)*?\)', block('AliasesToExport', aliases), text, count=1)
with open(manifest, 'w', encoding='utf-8', newline='\n') as handle:
    handle.write(text)
print(f'{len(cmdlets)} cmdlets, {len(aliases)} aliases')
