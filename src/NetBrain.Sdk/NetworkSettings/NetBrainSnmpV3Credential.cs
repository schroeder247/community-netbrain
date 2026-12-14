// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.NetworkSettings;

/// <summary>Represents the SNMPv3 part of an SNMP credential; the passwords are sent, never printed.</summary>
public sealed record NetBrainSnmpV3Credential
{
    /// <summary>Gets the SNMPv3 user name.</summary>
    public string? UserName { get; init; }

    /// <summary>Gets the context name.</summary>
    public string? ContextName { get; init; }

    /// <summary>Gets the security level.</summary>
    public NetBrainSnmpV3AuthMode? AuthMode { get; init; }

    /// <summary>Gets the authentication protocol, for <see cref="NetBrainSnmpV3AuthMode.AuthNoPriv"/> and <see cref="NetBrainSnmpV3AuthMode.AuthPriv"/>.</summary>
    public NetBrainSnmpV3AuthProtocol? AuthProtocol { get; init; }

    /// <summary>Gets the authentication password; a secret.</summary>
    public string? AuthPassword { get; init; }

    /// <summary>Gets the privacy protocol, for <see cref="NetBrainSnmpV3AuthMode.AuthPriv"/>.</summary>
    public NetBrainSnmpV3EncryptProtocol? EncryptProtocol { get; init; }

    /// <summary>Gets the privacy password; a secret.</summary>
    public string? EncryptPassword { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the passwords.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("UserName = ").Append(UserName).Append(", AuthMode = ").Append(AuthMode)
            .Append(", AuthProtocol = ").Append(AuthProtocol).Append(", EncryptProtocol = ").Append(EncryptProtocol);
        return true;
    }
}
