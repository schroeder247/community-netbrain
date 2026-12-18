// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Follows a plugin run's log live: writes each entry as the run writes it, and ends when the run ends (R13).</para>
/// <para type="description">Takes a run from Start-NBPlugin through the pipeline (its ExecutionId). It polls every 3 seconds by default.</para>
/// </summary>
[Cmdlet(VerbsCommon.Watch, "NBPluginLog")]
[OutputType(typeof(NetBrainPluginLogEntry))]
public sealed class WatchNBPluginLogCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The run's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string ExecutionId { get; set; } = string.Empty;

    /// <summary><para type="description">Seconds between polls.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 3;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Watch-NBPluginLog") is not { } r13) return;
        string id = ExecutionId;
        NetBrainWatchOptions options = NetBrainWatch.Options(PollIntervalSec, null);
        _ = TryStream(ct => r13.Plugins.WatchRunLogAsync(id, options, ct), id);
    }
}
