// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ChangeManagement;

namespace Community.NetBrain.PowerShell;

/// <summary>The base of the commands that pass a ticketing system's ticket to a Change Management runbook.</summary>
public abstract class NetBrainChangeTicketCmdlet : NetBrainServerCmdlet
{
    private protected NetBrainChangeTicketCmdlet()
    {
    }

    /// <summary><para type="description">The Change Management runbook's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string RunbookId { get; set; } = string.Empty;

    /// <summary><para type="description">The ticket's id in its system.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ValueFromPipelineByPropertyName = true)]
    public string TicketId { get; set; } = string.Empty;

    /// <summary><para type="description">The ticketing system's vendor, such as serviceNow.</para></summary>
    [Parameter(Mandatory = true)]
    public string Vendor { get; set; } = string.Empty;

    /// <summary><para type="description">The ticket's name or number in its system, such as CHG0030015.</para></summary>
    [Parameter]
    public string? TicketName { get; set; }

    /// <summary><para type="description">The ticket's full URL in its system.</para></summary>
    [Parameter]
    public Uri? TicketUrl { get; set; }

    /// <summary>Gets the ticket as the SDK takes it.</summary>
    private protected NetBrainChangeTicket Ticket => new() { RunbookId = RunbookId, TicketId = TicketId, Vendor = Vendor, TicketName = TicketName, TicketUrl = TicketUrl };
}
