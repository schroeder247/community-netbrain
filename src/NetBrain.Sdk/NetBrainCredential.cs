// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;

namespace Community.NetBrain;

/// <summary>
/// Represents how a client signs in to NetBrain: a user login, a Token User token (R12 and later) or OAuth 2.0 client
/// credentials (R12 and later).
/// </summary>
/// <remarks>
/// A credential holds its secret for the client's lifetime and never writes it to a log, a message or
/// <see cref="object.ToString"/>.
/// </remarks>
public abstract class NetBrainCredential
{
    private protected NetBrainCredential()
    {
    }

    /// <summary>Gets whether the client can obtain a new token when NetBrain ends the current one.</summary>
    internal abstract bool CanRenew { get; }

    /// <summary>Gets a short name of the sign-in kind, for logs.</summary>
    internal abstract string Kind { get; }

    /// <summary>Creates a credential that signs in as a NetBrain user (<c>POST /V1/Session</c>).</summary>
    /// <param name="userName">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="authenticationServer">
    /// The name of the external authentication server (LDAP, AD or TACACS+) for an external user; <see langword="null"/>
    /// for a local user.
    /// </param>
    /// <returns>The credential.</returns>
    public static NetBrainLoginCredential FromLogin(string userName, string password, string? authenticationServer = null) =>
        new(userName, password, authenticationServer);

    /// <summary>Creates a credential that signs in as the user a <see cref="NetworkCredential"/> names.</summary>
    /// <param name="credential">The user name and password; its domain is ignored.</param>
    /// <param name="authenticationServer">The external authentication server, or <see langword="null"/> for a local user.</param>
    /// <returns>The credential.</returns>
    public static NetBrainLoginCredential FromLogin(NetworkCredential credential, string? authenticationServer = null)
    {
        ArgumentNullException.ThrowIfNull(credential);
        return new(credential.UserName, credential.Password, authenticationServer);
    }

    /// <summary>Creates a credential from a Token User token an administrator generated (R12 and later).</summary>
    /// <param name="token">The token.</param>
    /// <returns>The credential.</returns>
    public static NetBrainTokenUserCredential FromTokenUser(string token) => new(token);

    /// <summary>Creates a credential that obtains tokens with the OAuth 2.0 client credentials grant (R12 and later).</summary>
    /// <param name="clientId">The client id.</param>
    /// <param name="clientSecret">The client secret.</param>
    /// <returns>The credential.</returns>
    public static NetBrainClientSecretCredential FromClientSecret(string clientId, string clientSecret) => new(clientId, clientSecret);
}
