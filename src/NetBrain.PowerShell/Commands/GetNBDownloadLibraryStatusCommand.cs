// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DownloadLibraries;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets whether an install or uninstall of a NetBrain Download library is running: Idle, Installing or Uninstalling (R13.0.1 and later).</para>
/// <para type="description">Takes a library from Get-NBDownloadLibrary through the pipeline (its Id). An install or uninstall is refused while another is running, so check for Idle first; Install-NBDownloadLibrary -Wait follows one to its end.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDownloadLibraryStatus")]
[OutputType(typeof(NetBrainDownloadActivity))]
public sealed class GetNBDownloadLibraryStatusCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The library's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    [Alias("Id")]
    public string LibraryId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Get-NBDownloadLibraryStatus") is not { } r13) return;
        string id = LibraryId;
        _ = TryWrite(ct => r13.DownloadLibraries.GetActivityAsync(id, ct), id);
    }
}
