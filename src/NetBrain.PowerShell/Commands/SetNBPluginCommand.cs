// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a private plugin from local files, or updates the one with -Id (R13).</para>
/// <para type="description">-FilePath names the plugin's source files on this machine (a Python script and any companion files), read as text; NetBrain stores them without checking them. Without -Id a new plugin is created under a new id. -ParentPath, such as '/My Plugins/My Folder', or -ParentId names its folder. Writes the plugin, with its full path for Start-NBPlugin and Set-NBPluginSchedule.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBPlugin", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainPlugin))]
public sealed class SetNBPluginCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The plugin's id, to update it; a new id when left out.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? Id { get; set; }

    /// <summary><para type="description">The plugin's name: letters, digits and underscores, not starting with a digit.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The source files on this machine.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string[] FilePath { get; set; } = [];

    /// <summary><para type="description">The folder's path, such as '/My Plugins/My Folder'.</para></summary>
    [Parameter]
    public string? ParentPath { get; set; }

    /// <summary><para type="description">The folder's id; it wins over -ParentPath.</para></summary>
    [Parameter]
    public string? ParentId { get; set; }

    /// <summary><para type="description">The plugin's description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">A sample input; the plugin then takes input.</para></summary>
    [Parameter]
    public string? InputSample { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (ParentPath is null && ParentId is null)
        {
            WriteError(new ErrorRecord(new PSArgumentException("Give -ParentPath or -ParentId."), "NoFolder", ErrorCategory.InvalidArgument, null));
            return;
        }
        List<NetBrainPluginFile> files = [];
        foreach (string path in FilePath)
        {
            string file = GetUnresolvedProviderPathFromPSPath(path);
            if (!File.Exists(file))
            {
                WriteError(new ErrorRecord(new FileNotFoundException("No file at '" + file + "'.", file), "NoFile", ErrorCategory.ObjectNotFound, path));
                return;
            }
            files.Add(new() { Name = System.IO.Path.GetFileName(file), Content = File.ReadAllText(file) });
        }
        if (R13("Set-NBPlugin") is not { } r13) return;
        string id = Id ?? Guid.NewGuid().ToString();
        if (!ShouldProcess(Name, Id is null ? "Create the plugin" : "Update plugin " + id)) return;
        NetBrainPluginDefinition plugin = new()
        {
            Id = id,
            Name = Name,
            ParentPath = ParentPath,
            ParentId = ParentId,
            Description = Description,
            InputEnabled = InputSample is null ? null : true,
            InputSample = InputSample,
            Files = files,
        };
        _ = TryWrite(ct => r13.Plugins.SetPluginAsync(plugin, ct), Name);
    }
}
