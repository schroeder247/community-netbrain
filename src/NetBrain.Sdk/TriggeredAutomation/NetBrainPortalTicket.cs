// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>
/// A temporary Incident Portal access token: add it to a portal URL as <c>?token=</c> to open the incident without signing
/// in. It is a credential: <see cref="ToString"/> leaves it out.
/// </summary>
/// <param name="PortalId">The Incident Portal record it opens.</param>
/// <param name="Ticket">The token.</param>
public sealed record NetBrainPortalTicket(string PortalId, string Ticket)
{
    // The compiler's ToString calls this in place of its own, which would print the token.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("PortalId = ").Append(PortalId);
        return true;
    }
}
