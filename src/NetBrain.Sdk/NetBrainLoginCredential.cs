// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics;

namespace Community.NetBrain;

/// <summary>Represents a NetBrain user login; the client logs in on first need and again when NetBrain ends the session.</summary>
[DebuggerDisplay("Login {UserName,nq}")]
public sealed class NetBrainLoginCredential : NetBrainCredential
{
    internal NetBrainLoginCredential(string userName, string password, string? authenticationServer)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        ArgumentException.ThrowIfNullOrEmpty(password);
        UserName = userName;
        Password = password;
        AuthenticationServer = string.IsNullOrWhiteSpace(authenticationServer) ? null : authenticationServer;
    }

    /// <summary>Gets the user name.</summary>
    public string UserName { get; }

    /// <summary>Gets the external authentication server the user belongs to, or <see langword="null"/> for a local user.</summary>
    public string? AuthenticationServer { get; }

    /// <summary>Gets the password; a secret, never logged.</summary>
    internal string Password { get; }

    internal override bool CanRenew => true;

    internal override string Kind => "login";

    /// <inheritdoc/>
    public override string ToString() => "NetBrain login " + UserName;
}
