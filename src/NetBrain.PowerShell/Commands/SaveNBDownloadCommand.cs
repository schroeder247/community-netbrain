// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Saves a file NetBrain offers through a download ticket, such as a Network Intent's zipped results (R12 and later).</para>
/// <para type="description">Takes the ticket from a result of Get-NBIntentResult through the pipeline (its DownloadTicketId). -Path is a file, overwritten, or an existing folder, where the file gets the name NetBrain gives it. Writes the file as it arrives and then its FileInfo; NetBrain's refusal (an expired ticket, say) leaves no file.</para>
/// </summary>
[Cmdlet(VerbsData.Save, "NBDownload", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Low)]
[OutputType(typeof(FileInfo))]
public sealed class SaveNBDownloadCommand : NetBrainTafLiteCmdlet
{
    /// <summary><para type="description">The download ticket.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string DownloadTicketId { get; set; } = string.Empty;

    /// <summary><para type="description">The file to write, or a folder to write it in.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Path { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Lite("Save-NBDownload") is not { } lite) return;
        string target = GetUnresolvedProviderPathFromPSPath(Path);
        if (!ShouldProcess(target, "Save the download")) return;
        string ticket = DownloadTicketId;
        _ = TryWrite(ct => NetBrainFileSave.SetAsync(target, NetBrainFileSave.Name(ticket, ".zip"), (stream, c) => lite.DownloadAsync(ticket, stream, c), ct), target);
    }
}
