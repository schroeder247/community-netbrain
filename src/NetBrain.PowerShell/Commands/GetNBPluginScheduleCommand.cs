// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a scheduled plugin task: the plugins it runs, when, and its last run's id (R13).</para>
/// <para type="description">Takes a task's id from the pipeline (pipe Set-NBPluginSchedule's output). Writes the task as NetBrain stores it: its schedule, plugins and enabled state, and LastExecId for Get-NBPluginRun and Get-NBPluginLog.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBPluginSchedule")]
[OutputType(typeof(NetBrainSchedulePluginTask))]
public sealed class GetNBPluginScheduleCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The task's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Get-NBPluginSchedule") is not { } r13) return;
        string id = Id;
        _ = TryWrite(ct => r13.Plugins.GetScheduleTaskAsync(id, ct), id);
    }
}
