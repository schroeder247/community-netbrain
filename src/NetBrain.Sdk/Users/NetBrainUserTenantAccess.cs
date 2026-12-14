// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>
/// Represents a tenant to give a user, as an account is created or changed (<c>tenants</c>). PowerShell can make one
/// from a hashtable: <c>@{ TenantName = 'Initial Tenant'; IsTenantAdmin = $true }</c>.
/// </summary>
public sealed record NetBrainUserTenantAccess
{
    /// <summary>Gets the tenant's name.</summary>
    public string TenantName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets whether the user administers the tenant; when not, <see cref="Domains"/> names what the user can reach.</summary>
    public bool IsTenantAdmin { get; init; }

    /// <summary>Gets whether the user may create domains in the tenant.</summary>
    public bool? AllowCreateDomain { get; init; }

    /// <summary>Gets the domains the user can reach; required unless the user administers the tenant.</summary>
    public IReadOnlyList<NetBrainUserDomainAccess>? Domains { get; init; }
}
