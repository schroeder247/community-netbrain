// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.NetworkSettings;

/// <summary>Represents a Telnet/SSH login to add or change; the password is sent, never printed.</summary>
public sealed record NetBrainTelnetLogin
{
    /// <summary>Gets the login's alias, which names it.</summary>
    public required string Alias { get; init; }

    /// <summary>Gets the user name.</summary>
    public string? UserName { get; init; }

    /// <summary>Gets the password; a secret.</summary>
    public string? Password { get; init; }

    /// <summary>Gets how the login authenticates; NetBrain refuses a change of mode on an existing login.</summary>
    public NetBrainCliLoginMode? CliMode { get; init; }

    /// <summary>Gets the SSH public key's name, for <see cref="NetBrainCliLoginMode.PublicKey"/>.</summary>
    public string? KeyName { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the password.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Alias = ").Append(Alias).Append(", UserName = ").Append(UserName).Append(", CliMode = ").Append(CliMode);
        return true;
    }
}
