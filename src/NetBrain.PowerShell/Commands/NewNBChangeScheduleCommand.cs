// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ChangeManagement;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Schedules an approved Change Management runbook to run (8.02 and later).</para>
/// <para type="description">Names the runbook by -RunbookId or by the -TicketId it is bound to. Times without a zone are local, as Get-Date gives them; they are sent in UTC. Writes the scheduled task's id.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBChangeSchedule", DefaultParameterSetName = "ByRunbook", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(string))]
public sealed class NewNBChangeScheduleCommand : NetBrainChangeScheduleCmdlet
{
    /// <summary><para type="description">When the runbook runs.</para></summary>
    [Parameter(Mandatory = true)]
    public DateTime ExecutionTime { get; set; }

    /// <summary><para type="description">After when it may no longer start.</para></summary>
    [Parameter(Mandatory = true)]
    public DateTime DoNotExecuteAfter { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainChangeRunbookKey runbook = Runbook;
        if (!ShouldProcess(runbook.ToString(), "Schedule for " + new DateTimeOffset(ExecutionTime).UtcDateTime.ToString("u", System.Globalization.CultureInfo.InvariantCulture))) return;
        DateTimeOffset start = Moment(ExecutionTime), end = Moment(DoNotExecuteAfter);
        NetBrainChangeManagementClient cm = Service.ChangeManagement;
        _ = TryRun(async ct =>
        {
            if (await cm.ScheduleAsync(runbook, start, end, ct).ConfigureAwait(false) is { } id) NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(id));
        }, runbook.ToString());
    }
}
