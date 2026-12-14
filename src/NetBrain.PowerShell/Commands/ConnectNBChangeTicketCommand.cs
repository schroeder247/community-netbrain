// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ChangeManagement;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Binds a ticketing system's ticket (such as a ServiceNow change) to a Change Management runbook.</para>
/// <para type="description">Writes the runbook's URL in NetBrain, when NetBrain answers one. Set-NBChangeApproval then passes the ticket's approval state on.</para>
/// </summary>
[Cmdlet(VerbsCommunications.Connect, "NBChangeTicket", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(Uri))]
public sealed class ConnectNBChangeTicketCommand : NetBrainChangeTicketCmdlet
{
    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(RunbookId, "Bind ticket " + TicketId + " (" + Vendor + ")")) return;
        NetBrainChangeTicket ticket = Ticket;
        NetBrainChangeManagementClient cm = Service.ChangeManagement;
        _ = TryRun(async ct =>
        {
            if (await cm.BindTicketAsync(ticket, ct).ConfigureAwait(false) is { } url) NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(url));
        }, ticket.RunbookId);
    }
}
