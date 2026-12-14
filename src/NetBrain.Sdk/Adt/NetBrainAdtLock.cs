// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.Adt;

/// <summary>How to lock a manual ADT: with a password or without, and a note. The password is a credential: <see cref="ToString"/> leaves it out.</summary>
public sealed record NetBrainAdtLock
{
    /// <summary>Gets the password unlocking takes; locked without a password when <see langword="null"/>.</summary>
    public string? Password { get; init; }

    /// <summary>Gets the lock's note.</summary>
    public string? Annotation { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the password.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("WithPassword = ").Append(Password is not null).Append(", Annotation = ").Append(Annotation);
        return true;
    }
}
