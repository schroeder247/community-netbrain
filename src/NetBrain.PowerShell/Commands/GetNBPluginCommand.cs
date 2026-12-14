// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a private plugin with its source files and full path, by id or path (R13).</para>
/// <para type="description">-Path must be the full path NetBrain answers, ?domainId= suffix included. Pipe the plugin to Start-NBPlugin, or use its Path in Set-NBPluginSchedule.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBPlugin", DefaultParameterSetName = "ById")]
[OutputType(typeof(NetBrainPlugin))]
public sealed class GetNBPluginCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The plugin's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "ById", ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The plugin's full path.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "ByPath")]
    public string Path { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Get-NBPlugin") is not { } r13) return;
        string id = Id, path = Path;
        _ = ParameterSetName == "ByPath" ? TryWrite(ct => r13.Plugins.GetPluginByPathAsync(path, ct), path) : TryWrite(ct => r13.Plugins.GetPluginAsync(id, ct), id);
    }
}
