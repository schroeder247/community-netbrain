// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Tenants;

/// <summary>
/// Represents the 8.x family's licence nodes (License Node Information, 8.02 to R10.0a): the system's total, and each
/// tenant's and domain's share of it.
/// </summary>
/// <remarks>
/// Every example of the page answers this node tree. R10 and R10.0a's table describes a module list and a network
/// technology list in its place, which no example shows; both shapes are read (docs/upstream-defects.md, NB-API-066).
/// The examples' figures read as nodes handed down: the system's used nodes are those assigned to tenants, a tenant's
/// those assigned to its domains, and only a domain's are nodes in use.
/// </remarks>
public sealed record NetBrainLicenseNodes
{
    /// <summary>Gets the system's licence nodes.</summary>
    public int? TotalMaximumNodes { get; init; }

    /// <summary>Gets the system's nodes not yet assigned to a tenant.</summary>
    public int? TotalFreeNodes { get; init; }

    /// <summary>Gets the system's nodes assigned to tenants.</summary>
    public int? TotalUsedNodes { get; init; }

    /// <summary>Gets each tenant's nodes, with its domains'.</summary>
    public IReadOnlyList<NetBrainTenantLicenseNodes> Tenants { get; init => field = value ?? []; } = [];

    /// <summary>Gets the modules and the nodes each needs, where the server answers R10's table shape.</summary>
    [JsonPropertyName("module")]
    public IReadOnlyList<NetBrainModuleLicenseNodes> Modules { get; init => field = value ?? []; } = [];

    /// <summary>Gets the network technologies and their nodes, where the server answers R10's table shape.</summary>
    [JsonPropertyName("tech")]
    public IReadOnlyList<NetBrainTechnologyLicenseNodes> NetworkTechnologies { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
