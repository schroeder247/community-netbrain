// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Paths;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the paths saved in NetBrain's Path Browser (R10.1 and later).</para>
/// <para type="description">Paths stream as NetBrain pages them. Without -AllAttributes NetBrain answers only the application and path names.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBSavedPath")]
[OutputType(typeof(NetBrainSavedPath))]
public sealed class GetNBSavedPathCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">Only the paths of this application.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("ApplicationName")]
    public string? Application { get; set; }

    /// <summary><para type="description">Returns every attribute of each path.</para></summary>
    [Parameter]
    public SwitchParameter AllAttributes { get; set; }

    /// <summary><para type="description">How many paths to ask for per page.</para></summary>
    [Parameter]
    [ValidateRange(10, 100)]
    public int PageSize { get; set; } = 100;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR11Service>("Get-NBSavedPath") is { } r11)
            _ = TryStream(ct => r11.Paths.EnumerateSavedPathsAsync(Application, AllAttributes, PageSize, ct), Server);
    }
}
