// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ChangeManagement;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a Change Management runbook's scheduled task (8.02 and later).</para>
/// <para type="description">Names the runbook by -RunbookId or by the -TicketId it is bound to. Times are as NetBrain writes them.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBChangeSchedule", DefaultParameterSetName = "ByRunbook")]
[OutputType(typeof(NetBrainChangeSchedule))]
public sealed class GetNBChangeScheduleCommand : NetBrainChangeScheduleCmdlet
{
    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainChangeRunbookKey runbook = Runbook;
        NetBrainChangeManagementClient cm = Service.ChangeManagement;
        _ = TryWrite(ct => cm.GetScheduleAsync(runbook, ct), runbook.ToString());
    }
}
