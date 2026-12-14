// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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
    public string Task { get; set; } = string.Empty;

    /// <summary><para type="description">Waits for the run to end and writes its results.</para></summary>
    [Parameter]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">How long to pause between state checks while waiting, such as 30s; a bare number is seconds. 10 seconds when left out.</para></summary>
    [Parameter]
    [Alias("PollIntervalSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 3600)]
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary><para type="description">How long to wait in all, such as 30m; a bare number is seconds. 2 hours when left out.</para></summary>
    [Parameter]
    [Alias("TimeoutSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 86400)]
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(7200);

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Task, "Run discovery task")) return;
        if (Wait)
            _ = TryWriteEach(ct => Service.Discovery.RunAndWaitAsync(Task, PollInterval, Timeout, ct), target: Task);
        else
            _ = TryRun(ct => Service.Discovery.StartAsync(Task, ct), Task);
    }
}
