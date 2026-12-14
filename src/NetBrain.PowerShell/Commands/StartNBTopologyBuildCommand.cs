// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Topology;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Builds the layer 2 or layer 3 topology of every device in the domain.</para>
/// <para type="description">Writes the build task's id at once (follow it with Get-NBTopologyBuildStatus); with -Wait, when the build has finished. One build runs per domain at a time.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBTopologyBuild", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(string))]
public sealed class StartNBTopologyBuildCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">Layer2 or Layer3.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [ValidateSet(nameof(NetBrainTopologyType.Layer2), nameof(NetBrainTopologyType.Layer3))]
    public NetBrainTopologyType Topology { get; set; }

    /// <summary><para type="description">Waits for the build to finish.</para></summary>
    [Parameter]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">Seconds between state checks while waiting.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 10;

    /// <summary><para type="description">Seconds to wait in all.</para></summary>
    [Parameter]
    [ValidateRange(1, 86400)]
    public int TimeoutSec { get; set; } = 3600;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Server.Name, "Build the " + Topology + " topology")) return;
        if (Wait)
            _ = TryWrite(ct => Service.Topology.RunBuildAndWaitAsync(Topology, new NetBrainPollingOptions { Interval = TimeSpan.FromSeconds(PollIntervalSec), Timeout = TimeSpan.FromSeconds(TimeoutSec) }, ct), Topology);
        else
            _ = TryWrite(ct => Service.Topology.StartBuildAsync(Topology, ct), Topology);
    }
}
