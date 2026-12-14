// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a ticket of another vendor's ticketing system (such as a ServiceNow change) and the Change Management runbook it goes with.</summary>
public sealed record NetBrainChangeTicket
{
    /// <summary>Gets the Change Management runbook's id.</summary>
    public required string RunbookId { get; init; }

    /// <summary>Gets the ticket's id in its system.</summary>
    public required string TicketId { get; init; }

    /// <summary>Gets the ticketing system's vendor, such as <c>serviceNow</c>.</summary>
    public required string Vendor { get; init; }

    /// <summary>Gets the ticket's name or number in its system, such as <c>CHG0030015</c>.</summary>
    public string? TicketName { get; init; }

    /// <summary>Gets the ticket's full URL in its system.</summary>
    public Uri? TicketUrl { get; init; }
}
