// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>
/// Represents a domain to give a user, with the user's roles there (<c>domains</c> of <c>tenants</c>). PowerShell can
/// make one from a hashtable: <c>@{ DomainName = 'Production'; DomainRoles = 'domainAdmin' }</c>.
/// </summary>
public sealed record NetBrainUserDomainAccess
{
    /// <summary>Gets the domain's name.</summary>
    public string DomainName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the user's roles in the domain, by name (NetBrain's example writes <c>domainAdmin</c>).</summary>
    public IReadOnlyList<string> DomainRoles { get; init => field = value ?? []; } = [];
}
