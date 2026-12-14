// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>
/// Names how an account signs in (a user's <c>authenticationType</c>) and, for the positive values, the kind of an
/// external authentication server (<c>type</c> of External Authentication, <c>externalServerType</c> of the user sync).
/// </summary>
public enum NetBrainAuthenticationType
{
    /// <summary>A Token User account.</summary>
    Token = -2,

    /// <summary>An account NetBrain created when a portal user first signed in.</summary>
    PortalAutoCreate = -1,

    /// <summary>A local NetBrain account (the authentication server NetBrain names <c>NetBrain</c>).</summary>
    Local = 0,

    /// <summary>Microsoft Active Directory.</summary>
    ActiveDirectory = 1,

    /// <summary>An LDAP directory.</summary>
    Ldap = 2,

    /// <summary>A TACACS+ server.</summary>
    Tacacs = 3,

    /// <summary>A SAML identity provider.</summary>
    Saml = 4,
}
