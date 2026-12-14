// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a ticket of another vendor's ticketing system (such as a ServiceNow change) and the Change Management runbook it goes with.</summary>
/// <param name="RunbookId">The Change Management runbook's id.</param>
/// <param name="TicketId">The ticket's id in its system.</param>
/// <param name="Vendor">The ticketing system's vendor, such as <c>serviceNow</c>.</param>
public sealed record NetBrainChangeTicket(string RunbookId, string TicketId, string Vendor)
{
    /// <summary>Gets the ticket's name or number in its system, such as <c>CHG0030015</c>.</summary>
    public string? TicketName { get; init; }

    /// <summary>Gets the ticket's full URL in its system.</summary>
    public Uri? TicketUrl { get; init; }
}
