// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Tenants;

/// <summary>Represents a user to give access to a tenant, and whether they administer it.</summary>
public sealed record NetBrainTenantUserAssignment
{
    /// <summary>Gets the user's name.</summary>
    public required string UserName { get; init; }

    /// <summary>Gets whether the user is made the tenant's administrator; NetBrain's default when <see langword="null"/>.</summary>
    public bool? IsTenantAdmin { get; init; }
}
