// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ChangeManagement;

namespace Community.NetBrain.PowerShell;

/// <summary>The base of the commands on a Change Management runbook's scheduled task: the runbook by its id, or by the ticket it is bound to.</summary>
public abstract class NetBrainChangeScheduleCmdlet : NetBrainServerCmdlet
{
    private protected NetBrainChangeScheduleCmdlet()
    {
    }

    /// <summary><para type="description">The Change Management runbook's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true, ParameterSetName = "ByRunbook")]
    public string RunbookId { get; set; } = string.Empty;

    /// <summary><para type="description">The id of the ticket the runbook is bound to.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "ByTicket")]
    public string TicketId { get; set; } = string.Empty;

    /// <summary>Gets the runbook as the SDK names it.</summary>
    private protected NetBrainChangeRunbookKey Runbook =>
        ParameterSetName == "ByTicket" ? NetBrainChangeRunbookKey.ByTicket(TicketId) : NetBrainChangeRunbookKey.ByRunbook(RunbookId);

    /// <summary>Answers a time PowerShell gave, a time with no zone taken as local, as Get-Date gives it.</summary>
    private protected static DateTimeOffset Moment(DateTime time) =>
        new(time.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(time, DateTimeKind.Local) : time);
}
