// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Downloads a file, or a whole folder, from NetBrain's file tree (R11.1b and later).</para>
/// <para type="description">Takes the item from Get-NBFile through the pipeline (its Id), or a folder's id from Resolve-NBFolder. -Path is a file, overwritten, or an existing folder, where the file gets the name NetBrain gives it. Writes its FileInfo; NetBrain's refusal leaves no file.</para>
/// </summary>
[Cmdlet(VerbsData.Save, "NBFile", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Low)]
[OutputType(typeof(FileInfo))]
public sealed class SaveNBFileCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The file's or folder's id in the file tree.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    [Alias("FileId", "FolderId")]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The file to write, or a folder to write it in.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Path { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string target = GetUnresolvedProviderPathFromPSPath(Path);
        string id = Id;
        if (!ShouldProcess(target, "Download " + id)) return;
        Files.NetBrainFilesClient files = Service.Files;
        _ = TryWrite(ct => NetBrainFileSave.SetAsync(target, NetBrainFileSave.Name(id, ".bin"), (stream, c) => files.DownloadAsync(id, stream, c), ct), target);
    }
}
