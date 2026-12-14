// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics;

namespace Community.NetBrain;

/// <summary>
/// Represents OAuth 2.0 client credentials (R12 and later): the client asks <c>/ServicesAPI/auth/oauth2/token</c> for
/// an access token, and for a new one shortly before it expires.
/// </summary>
[DebuggerDisplay("OAuth client {ClientId,nq}")]
public sealed class NetBrainClientSecretCredential : NetBrainCredential
{
    internal NetBrainClientSecretCredential(string clientId, string clientSecret)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientId);
        ArgumentException.ThrowIfNullOrEmpty(clientSecret);
        ClientId = clientId;
        ClientSecret = clientSecret;
    }

    /// <summary>Gets the OAuth client id.</summary>
    public string ClientId { get; }

    /// <summary>Gets the client secret; a secret, never logged.</summary>
    internal string ClientSecret { get; }

    internal override bool CanRenew => true;

    internal override string Kind => "OAuth client credentials";

    /// <inheritdoc/>
    public override string ToString() => "NetBrain OAuth client " + ClientId;
}
