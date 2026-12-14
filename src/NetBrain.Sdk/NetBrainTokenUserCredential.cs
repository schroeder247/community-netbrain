// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics;

namespace Community.NetBrain;

/// <summary>
/// Represents a Token User token (R12 and later): sent as is in NetBrain's <c>token</c> header, never renewed. Token User
/// authentication must be enabled under Open API on the server.
/// </summary>
[DebuggerDisplay("Token user")]
public sealed class NetBrainTokenUserCredential : NetBrainCredential
{
    internal NetBrainTokenUserCredential(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        Token = token;
    }

    /// <summary>Gets the token; a secret, never logged.</summary>
    internal string Token { get; }

    internal override bool CanRenew => false;

    internal override string Kind => "token user";

    /// <inheritdoc/>
    public override string ToString() => "NetBrain token user";
}
