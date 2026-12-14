// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Paths;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets what a path calculation found, its hops, or its state.</para>
/// <para type="description">Writes the calculation's overview (paths, branches and hops, with why a branch failed); -Hop writes its hops instead, -Status its state (R10.1 and later). -Wait (R10.1 and later) waits for the calculation to finish first. Pipe the task id from Start-NBPathCalculation.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBPathCalculation", DefaultParameterSetName = OverviewSet)]
[OutputType(typeof(NetBrainPathOverview), typeof(NetBrainPathHop), typeof(NetBrainPathCalculationStatus))]
public sealed class GetNBPathCalculationCommand : NetBrainServerCmdlet
{
    private const string OverviewSet = "Overview";
    private const string HopSet = "Hop";
    private const string StatusSet = "Status";

    /// <summary><para type="description">The calculation's task id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string TaskId { get; set; } = string.Empty;

    /// <summary><para type="description">Writes the calculation's hops (NetBrain's Result) rather than its overview.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = HopSet)]
    public SwitchParameter Hop { get; set; }

    /// <summary><para type="description">Writes the calculation's state (R10.1 and later).</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = StatusSet)]
    public SwitchParameter Status { get; set; }

    /// <summary><para type="description">Waits for the calculation to finish before writing its overview (R10.1 and later).</para></summary>
    [Parameter(ParameterSetName = OverviewSet)]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">How long to pause between state checks while waiting, such as 30s; a bare number is seconds. 2 seconds when left out.</para></summary>
    [Parameter(ParameterSetName = OverviewSet)]
    [Alias("PollIntervalSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 3600)]
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(2);

    /// <summary><para type="description">How long to wait in all, such as 30m; a bare number is seconds. 10 minutes when left out.</para></summary>
    [Parameter(ParameterSetName = OverviewSet)]
    [Alias("TimeoutSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 86400)]
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(600);

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        switch (ParameterSetName)
        {
            case HopSet:
                _ = TryWriteEach(ct => Service.Paths.GetResultAsync(TaskId, ct), target: TaskId);
                break;
            case StatusSet:
                if (Require<NetBrainR11Service>("Get-NBPathCalculation -Status") is { } r11)
                    _ = TryWrite(ct => r11.Paths.GetStatusAsync(TaskId, ct), TaskId);
                break;
            case OverviewSet when Wait:
                if (Require<NetBrainR11Service>("Get-NBPathCalculation -Wait") is { } waiting)
                {
                    _ = TryWriteEach(async ct => (await waiting.Paths.WaitAsync(TaskId, PollInterval, Timeout, ct)
                        .ConfigureAwait(false)).Overview, target: TaskId);
                }
                break;
            default:
                _ = TryWriteEach(ct => Service.Paths.GetOverviewAsync(TaskId, ct), target: TaskId);
                break;
        }
    }
}
