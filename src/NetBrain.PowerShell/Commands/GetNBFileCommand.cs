// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Files;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the items of a folder in NetBrain's file tree: folders, maps, dashboards and uploaded files.</para>
/// <para type="description">By -FolderId (the public root folder when left out), narrowed by -Type; or, from R11.1b, the files in a folder named by -FolderPath, such as Public/OpenTopo. Pipe files to Save-NBFile.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBFile", DefaultParameterSetName = "Folder")]
[OutputType(typeof(NetBrainFileItem))]
public sealed class GetNBFileCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The folder's id; the public root folder when left out.</para></summary>
    [Parameter(Position = 0, ParameterSetName = "Folder")]
    public string? FolderId { get; set; }

    /// <summary><para type="description">The kinds to list: Folder, Map, Dashboard, WindowsFile; every kind when left out.</para></summary>
    [Parameter(ParameterSetName = "Folder")]
    public NetBrainFileType[]? Type { get; set; }

    /// <summary><para type="description">The folder's path, such as Public/OpenTopo (R11.1b and later).</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "Path")]
    public string FolderPath { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainFilesClient files = Service.Files;
        if (ParameterSetName == "Path")
        {
            string path = FolderPath;
            _ = TryWriteEach(ct => files.GetAllByPathAsync(path, ct), target: path);
        }
        else
        {
            string? folderId = FolderId;
            NetBrainFileType[]? types = Type;
            _ = TryWriteEach(ct => files.GetAllAsync(folderId, types, ct), target: folderId);
        }
    }
}
