// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Resolves a folder's path in NetBrain's file tree, such as Public/OpenTopo, to its id (R11.1b and later).</para>
/// <para type="description">Writes the id, for Get-NBFile -FolderId or Save-NBFile, which downloads a whole folder.</para>
/// </summary>
[Cmdlet(VerbsDiagnostic.Resolve, "NBFolder")]
[OutputType(typeof(string))]
public sealed class ResolveNBFolderCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The folder's path.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
    public string FolderPath { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string path = FolderPath;
        _ = TryWrite(ct => Service.Files.GetFolderIdAsync(path, ct), path);
    }
}
