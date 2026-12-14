// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Tenants;

/// <summary>
/// Represents where a tenant keeps its data, when not in the system's own databases: NetBrain's <c>advancedOptions</c>
/// (R10.1 and later). What is <see langword="null"/> is not sent.
/// </summary>
public sealed record NetBrainTenantDatabaseOptions
{
    /// <summary>Gets the database of the tenant's data (NetBrain's <c>tenantConnSetting</c>).</summary>
    public NetBrainDatabaseConnection? TenantData { get; init; }

    /// <summary>Gets the database of the tenant's live data (NetBrain's <c>liveDataConnSetting</c>).</summary>
    public NetBrainDatabaseConnection? LiveData { get; init; }
}
