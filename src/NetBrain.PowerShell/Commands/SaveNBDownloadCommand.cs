// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Saves a file NetBrain offers through a download ticket, such as a Network Intent's zipped results (R12 and later).</para>
/// <para type="description">Takes the ticket from a result of Get-NBIntentResult through the pipeline (its DownloadTicketId), writes the file to -Path as it arrives, overwriting it, and writes its FileInfo. NetBrain's refusal (an expired ticket, say) leaves no file.</para>
/// </summary>
[Cmdlet(VerbsData.Save, "NBDownload", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Low)]
[OutputType(typeof(FileInfo))]
public sealed class SaveNBDownloadCommand : NetBrainTafLiteCmdlet
{
    /// <summary><para type="description">The download ticket.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string DownloadTicketId { get; set; } = string.Empty;

    /// <summary><para type="description">The file to write.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Path { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Lite("Save-NBDownload") is not { } lite) return;
        string file = GetUnresolvedProviderPathFromPSPath(Path);
        if (!ShouldProcess(file, "Save the download")) return;
        string ticket = DownloadTicketId;
        _ = TryWrite(async ct =>
        {
            // Written beside the target first, so a refusal or a broken download leaves no partial file behind.
            string partial = file + ".partial";
            try
            {
                FileStream stream = new(partial, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
                await using (stream.ConfigureAwait(false))
                {
                    await lite.DownloadAsync(ticket, stream, ct).ConfigureAwait(false);
                }
                File.Move(partial, file, overwrite: true);
            }
            finally
            {
                if (File.Exists(partial)) File.Delete(partial);
            }
            return new FileInfo(file);
        }, file);
    }
}
