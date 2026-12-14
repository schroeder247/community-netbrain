// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.NetworkSettings;

/// <summary>
/// Represents an SNMP credential to add or change: a v1/v2c read community string, or (version 3) a v3 user. The
/// community string is sent, never printed.
/// </summary>
public sealed record NetBrainSnmpCredential
{
    /// <summary>Gets the credential's alias, which names it.</summary>
    public required string Alias { get; init; }

    /// <summary>Gets the SNMP version: 1 for v1 and v2c, 3 for v3, as NetBrain numbers them.</summary>
    public int? Version { get; init; }

    /// <summary>Gets the read community string (v1 and v2c); a secret.</summary>
    public string? ReadCommunity { get; init; }

    /// <summary>Gets the v3 user (version 3).</summary>
    public NetBrainSnmpV3Credential? V3 { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the community string.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Alias = ").Append(Alias).Append(", Version = ").Append(Version).Append(", V3 = ").Append(V3);
        return true;
    }
}
