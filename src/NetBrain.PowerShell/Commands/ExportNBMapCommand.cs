// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Maps;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Exports a map to a file.</para>
/// <para type="description">Writes the map in NetBrain's xmap format, or as a Visio drawing with -Format Visio (-Page picks its pages), and writes the file's FileInfo. Overwrites the file. Pipe a map from Invoke-NBTrigger: its MapUrl is taken as relative to the server.</para>
/// </summary>
[Cmdlet(VerbsData.Export, "NBMap", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Low)]
[OutputType(typeof(FileInfo))]
public sealed class ExportNBMapCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The map's address, such as https://netbrain.example.com/map.html?t=…&amp;d=…&amp;id=….</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("MapUrl")]
    public Uri Url { get; set; } = null!;

    /// <summary><para type="description">The file to write.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Path { get; set; } = string.Empty;

    /// <summary><para type="description">The file format; Xmap when left out.</para></summary>
    [Parameter]
    public NetBrainMapFormat Format { get; set; } = NetBrainMapFormat.Xmap;

    /// <summary><para type="description">The map pages to export, for -Format Visio.</para></summary>
    [Parameter]
    public string[]? Page { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string file = GetUnresolvedProviderPathFromPSPath(Path);
        if (!ShouldProcess(file, "Export map " + Url)) return;
        NetBrainMapsClient maps = Service.Maps;
        Uri url = Url;
        NetBrainMapFormat format = Format;
        string[]? pages = Page;
        // Written beside the file first, so a refusal leaves no partial file behind.
        _ = TryWrite(ct => NetBrainFileSave.SetAsync(file, System.IO.Path.GetFileName(file), async (stream, c) =>
        {
            await maps.ExportAsync(url, stream, format, pages, c).ConfigureAwait(false);
            return null;
        }, ct), url);
    }
}
