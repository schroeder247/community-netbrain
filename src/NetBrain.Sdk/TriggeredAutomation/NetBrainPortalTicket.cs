// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>
/// A temporary Incident Portal access token: add it to a portal URL as <c>?token=</c> to open the incident without signing
/// in. It is a credential: <see cref="ToString"/> leaves it out.
/// </summary>
public sealed record NetBrainPortalTicket
{
    /// <summary>Gets the Incident Portal record it opens.</summary>
    public string PortalId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the token.</summary>
    public string Ticket { get; init => field = value ?? string.Empty; } = string.Empty;

    // The compiler's ToString calls this in place of its own, which would print the token.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("PortalId = ").Append(PortalId);
        return true;
    }
}
