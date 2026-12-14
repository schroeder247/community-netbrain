// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>
/// Where a TAF call works: a third-party scope NetBrain's Domain Mapping turns into a tenant and domain, or the tenant
/// and domain themselves. NetBrain needs one or the other when it has more than one domain.
/// </summary>
public sealed record NetBrainTafDomain
{
    /// <summary>Gets the third-party scope, as Domain Mapping in System Management names it.</summary>
    public string? Scope { get; init; }

    /// <summary>Gets the tenant's id.</summary>
    public string? TenantId { get; init; }

    /// <summary>Gets the domain's id.</summary>
    public string? DomainId { get; init; }
}
