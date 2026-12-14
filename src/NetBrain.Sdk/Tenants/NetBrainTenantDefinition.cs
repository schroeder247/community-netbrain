// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Tenants;

/// <summary>
/// Represents a tenant to create or change. Which licence fields are read depends on the release family: the 8.x
/// family (7.1 to R10.0a) takes a node count, <see cref="MaximumNodes"/>; R10.1 and later take a licence per module and
/// network technology, <see cref="License"/>, and optionally the tenant's own databases. NetBrain replaces what it is
/// sent, so a change carries the tenant's name and licence whole (docs/upstream-defects.md, NB-API-014).
/// </summary>
public sealed record NetBrainTenantDefinition
{
    /// <summary>Gets the tenant's name: 2 to 20 characters.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the description: up to 1,024 characters.</summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the licence per module and network technology (R10.1 and later, where NetBrain requires it). A template to
    /// fill in comes from <c>NetBrainR11TenantsClient.GetLicenseTemplateAsync</c>; only names and amounts (and a module's
    /// <see cref="NetBrainLicenseItem.Enabled"/>) are sent.
    /// </summary>
    public NetBrainLicenseInfo? License { get; init; }

    /// <summary>Gets the licence nodes the tenant may use (the 8.x family, where NetBrain requires it on creation).</summary>
    public int? MaximumNodes { get; init; }

    /// <summary>Gets the tenant's own databases (R10.1 and later); the system's when <see langword="null"/>.</summary>
    public NetBrainTenantDatabaseOptions? DatabaseOptions { get; init; }
}
