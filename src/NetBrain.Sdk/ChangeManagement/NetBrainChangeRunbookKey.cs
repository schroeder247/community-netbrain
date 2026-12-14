// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Names a Change Management runbook for its scheduled task: by its id, or by the ticket it is bound to.</summary>
public sealed record NetBrainChangeRunbookKey
{
    private NetBrainChangeRunbookKey(string? runbookId, string? ticketId) => (RunbookId, TicketId) = (runbookId, ticketId);

    /// <summary>Gets the runbook's id, when named by it.</summary>
    public string? RunbookId { get; }

    /// <summary>Gets the bound ticket's id, when named by it.</summary>
    public string? TicketId { get; }

    /// <summary>Names a runbook by its id.</summary>
    /// <param name="runbookId">The runbook's id.</param>
    /// <returns>The key.</returns>
    public static NetBrainChangeRunbookKey ByRunbook(string runbookId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(runbookId);
        return new(runbookId, null);
    }

    /// <summary>Names a runbook by the id of the ticket it is bound to.</summary>
    /// <param name="ticketId">The ticket's id in its system.</param>
    /// <returns>The key.</returns>
    public static NetBrainChangeRunbookKey ByTicket(string ticketId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ticketId);
        return new(null, ticketId);
    }

    /// <summary>Answers the runbook's id or the ticket's.</summary>
    /// <returns>The key for messages.</returns>
    public override string ToString() => RunbookId ?? "ticket " + TicketId;
}
