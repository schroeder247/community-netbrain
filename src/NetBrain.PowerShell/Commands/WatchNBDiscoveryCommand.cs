// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Discovery;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Follows a discovery task live: its state, each device's access log line by line, and what each run found, failures flagged.</para>
/// <para type="description">Writes NetBrainDiscoveryStatusChange, NetBrainDiscoveryLogLine and NetBrainDiscoveryDeviceOutcome objects; filter them by type, or use -Failures for the devices a run could not reach. Without -Start it follows the task's runs until Ctrl+C. With -Start it runs the task now and ends when that run ends.</para>
/// </summary>
[Cmdlet(VerbsCommon.Watch, "NBDiscovery", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Low)]
[OutputType(typeof(NetBrainDiscoveryStatusChange), typeof(NetBrainDiscoveryLogLine), typeof(NetBrainDiscoveryDeviceOutcome))]
public sealed class WatchNBDiscoveryCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task, by name or id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Name", "Id")]
    [ArgumentCompleter(typeof(NetBrainDiscoveryTaskCompleter))]
    public string Task { get; set; } = string.Empty;

    /// <summary><para type="description">Runs the task now, and ends when that run ends.</para></summary>
    [Parameter]
    public SwitchParameter Start { get; set; }

    /// <summary><para type="description">Writes only the devices whose ping, configuration or Telnet/SSH check failed.</para></summary>
    [Parameter]
    public SwitchParameter Failures { get; set; }

    /// <summary><para type="description">Seconds between polls.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 10;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Start && !ShouldProcess(Task, "Run discovery task")) return;
        string task = Task;
        NetBrainWatchOptions options = NetBrainWatch.Options(PollIntervalSec, null);
        NetBrainDiscoveryClient discovery = Service.Discovery;
        Func<NetBrainDiscoveryUpdate, bool>? keep = Failures ? static u => u is NetBrainDiscoveryDeviceOutcome { Result.Failures: not NetBrainDiscoveryChecks.None } : null;
        _ = Start
            ? TryStream(ct => discovery.RunAndWatchAsync(task, options, ct), task, keep)
            : TryStream(ct => discovery.WatchAsync(task, options, ct), task, keep);
    }
}
