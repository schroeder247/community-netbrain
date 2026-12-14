// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a plugin run's state (R13).</para>
/// <para type="description">Takes a run from Start-NBPlugin through the pipeline (its ExecutionId). NoJob means the run has not started yet, or the id is unknown; a run has finished from CompletedNormally on.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBPluginRun")]
[OutputType(typeof(PSObject))]
public sealed class GetNBPluginRunCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The run's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string ExecutionId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Get-NBPluginRun") is not { } r13) return;
        string id = ExecutionId;
        _ = TryWrite(async ct => Run(id, await r13.Plugins.GetRunStatusAsync(id, ct).ConfigureAwait(false)), id);
    }

    internal static PSObject Run(string executionId, NetBrainPluginRunStatus status)
    {
        PSObject run = new();
        run.Properties.Add(new PSNoteProperty("ExecutionId", executionId));
        run.Properties.Add(new PSNoteProperty("Status", status));
        return run;
    }
}
