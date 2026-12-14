// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Discovery;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Runs a discovery task now.</para>
/// <para type="description">Returns at once; with -Wait, follows the run and writes what it found (a finished state counts only after the task was seen running, so the previous run's results are never returned).</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBDiscoveryTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainDiscoveryResult))]
public sealed class StartNBDiscoveryTaskCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task, by name or id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Name", "Id")]
    [ArgumentCompleter(typeof(NetBrainDiscoveryTaskCompleter))]
    public string Task { get; set; } = string.Empty;

    /// <summary><para type="description">Waits for the run to end and writes its results.</para></summary>
    [Parameter]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">Seconds between state checks while waiting.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 10;

    /// <summary><para type="description">Seconds to wait in all.</para></summary>
    [Parameter]
    [ValidateRange(1, 86400)]
    public int TimeoutSec { get; set; } = 7200;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Task, "Run discovery task")) return;
        if (Wait)
            _ = TryWriteEach(ct => Service.Discovery.RunAndWaitAsync(Task, new NetBrainPollingOptions { Interval = TimeSpan.FromSeconds(PollIntervalSec), Timeout = TimeSpan.FromSeconds(TimeoutSec) }, ct), target: Task);
        else
            _ = TryRun(ct => Service.Discovery.StartAsync(Task, ct), Task);
    }
}
