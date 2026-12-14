// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.Tenants;

/// <summary>
/// Represents a MongoDB connection a tenant keeps its data in, where it is not the system's (R10.1 and later). The
/// password is a secret: it is sent, never printed (<see cref="ToString"/> leaves it out).
/// </summary>
public sealed record NetBrainDatabaseConnection
{
    /// <summary>Gets the MongoDB servers, by address.</summary>
    public IReadOnlyList<string>? Servers { get; init; }

    /// <summary>Gets the replica set's name.</summary>
    public string? ReplicaSet { get; init; }

    /// <summary>Gets the MongoDB user name.</summary>
    public string? User { get; init; }

    /// <summary>Gets the MongoDB password; a secret.</summary>
    public string? Password { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the password.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Servers = ").Append(Servers is null ? string.Empty : string.Join(", ", Servers));
        if (ReplicaSet is not null) builder.Append(", ReplicaSet = ").Append(ReplicaSet);
        if (User is not null) builder.Append(", User = ").Append(User);
        return true;
    }
}
