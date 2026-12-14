// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Tenants;

/// <summary>
/// Represents a domain to create or change. The 8.x family (7.1 to R10.0a) reads a node count,
/// <see cref="MaximumNodes"/>; R10.1 and later read a licence per module and network technology, <see cref="License"/>.
/// From R10.1 NetBrain replaces what it is sent, so a change carries the domain's name and licence whole.
/// </summary>
public sealed record NetBrainDomainDefinition
{
    /// <summary>Gets the domain's name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the licence per module and network technology (R10.1 and later, where NetBrain requires it), drawn from the
    /// tenant's; a template to fill in comes from <c>NetBrainR11TenantsClient.GetDomainLicenseTemplateAsync</c>.
    /// </summary>
    public NetBrainLicenseInfo? License { get; init; }

    /// <summary>Gets the licence nodes the domain may use (the 8.x family).</summary>
    public int? MaximumNodes { get; init; }
}
