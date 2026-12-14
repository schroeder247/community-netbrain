// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Discovery;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a scheduled discovery task.</para>
/// <para type="description">Build -Schedule with [Community.NetBrain.Discovery.NetBrainDiscoverySchedule]::Daily(1, '02:00') and its siblings. Answers the new task's id.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBDiscoveryTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(string))]
public sealed class NewNBDiscoveryTaskCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task name.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">When it runs.</para></summary>
    [Parameter(Mandatory = true)]
    public NetBrainDiscoverySchedule? Schedule { get; set; }

    /// <summary><para type="description">The first day it may run; today when left out.</para></summary>
    [Parameter]
    public DateTime? StartDate { get; set; }

    /// <summary><para type="description">The last day it may run; a year after the start when left out.</para></summary>
    [Parameter]
    public DateTime? EndDate { get; set; }

    /// <summary><para type="description">The description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">The front servers or groups it uses.</para></summary>
    [Parameter]
    public string[]? FrontServer { get; set; }

    /// <summary><para type="description">Creates the task disabled.</para></summary>
    [Parameter]
    public SwitchParameter Disabled { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Create discovery task")) return;
        DateOnly start = DateOnly.FromDateTime(StartDate ?? TimeProvider.System.GetLocalNow().DateTime);
        DateOnly end = EndDate is { } e ? DateOnly.FromDateTime(e) : start.AddYears(1);
        NetBrainDiscoveryTaskDefinition task = new()
        {
            Name = Name,
            StartDate = start,
            EndDate = end,
            Schedule = Schedule!,
            Description = Description,
            Enabled = Disabled ? false : null,
            FrontServers = FrontServer,
        };
        _ = TryWrite(ct => Service.Discovery.CreateAsync(task, ct), Name);
    }
}
