// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a plugin run's whole log, oldest first (R13).</para>
/// <para type="description">Takes a run from Start-NBPlugin through the pipeline (its ExecutionId). Empty before the run starts, or for an unknown id.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBPluginLog")]
[OutputType(typeof(NetBrainPluginLogEntry))]
public sealed class GetNBPluginLogCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The run's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string ExecutionId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Get-NBPluginLog") is not { } r13) return;
        string id = ExecutionId;
        _ = TryWriteEach(ct => r13.Plugins.GetRunLogAsync(id, ct), target: id);
    }
}
