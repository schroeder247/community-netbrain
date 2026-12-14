// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ChangeManagement;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes a Change Management runbook's scheduled task, unless it is running (8.02 and later).</para>
/// <para type="description">Names the runbook by -RunbookId or by the -TicketId it is bound to. Asks for confirmation unless -Confirm:$false.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBChangeSchedule", DefaultParameterSetName = "ByRunbook", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBChangeScheduleCommand : NetBrainChangeScheduleCmdlet
{
    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainChangeRunbookKey runbook = Runbook;
        if (!ShouldProcess(runbook.ToString(), "Delete scheduled task")) return;
        NetBrainChangeManagementClient cm = Service.ChangeManagement;
        _ = TryRun(ct => cm.DeleteScheduleAsync(runbook, ct), runbook.ToString());
    }
}
