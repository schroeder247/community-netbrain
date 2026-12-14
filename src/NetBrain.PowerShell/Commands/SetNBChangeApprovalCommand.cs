// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ChangeManagement;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Passes a ticket's approval state on to its Change Management runbook.</para>
/// <para type="description">-State takes Planning, Pending, Approved, Rejected or Archived. Writes the runbook's URL in NetBrain, when NetBrain answers one.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBChangeApproval", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(Uri))]
public sealed class SetNBChangeApprovalCommand : NetBrainChangeTicketCmdlet
{
    /// <summary><para type="description">The approval state.</para></summary>
    [Parameter(Mandatory = true)]
    public NetBrainChangeApprovalState State { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(RunbookId, "Set approval state " + State + " from ticket " + TicketId)) return;
        NetBrainChangeTicket ticket = Ticket;
        NetBrainChangeApprovalState state = State;
        NetBrainChangeManagementClient cm = Service.ChangeManagement;
        _ = TryRun(async ct =>
        {
            if (await cm.SetApprovalStateAsync(ticket, state, ct).ConfigureAwait(false) is { } url) NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(url));
        }, ticket.RunbookId);
    }
}
