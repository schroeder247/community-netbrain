// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.NetworkSettings;

/// <summary>Represents an SSH private key to add or change; the key and its passphrase are sent, never printed.</summary>
public sealed record NetBrainSshPrivateKey
{
    /// <summary>Gets the key's alias, which names it.</summary>
    public required string Alias { get; init; }

    /// <summary>Gets the key's file name, such as <c>RSA2048.ppk</c>.</summary>
    public string? KeyName { get; init; }

    /// <summary>Gets the key's content; a secret.</summary>
    public string? KeyContent { get; init; }

    /// <summary>Gets the MD5 digest of the key's content.</summary>
    public string? Md5KeyContent { get; init; }

    /// <summary>Gets the key's passphrase; a secret.</summary>
    public string? Passphrase { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the key and its passphrase.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Alias = ").Append(Alias).Append(", KeyName = ").Append(KeyName);
        return true;
    }
}
