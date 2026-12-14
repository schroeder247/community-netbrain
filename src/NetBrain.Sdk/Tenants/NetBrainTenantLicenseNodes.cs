// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Tenants;

/// <summary>Represents a tenant's share of the 8.x family's licence nodes, with its domains'.</summary>
public sealed record NetBrainTenantLicenseNodes
{
    /// <summary>Gets the tenant id.</summary>
    [JsonPropertyName("tenantId")]
    public string Id { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the tenant name.</summary>
    [JsonPropertyName("tenantName")]
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the nodes assigned to the tenant.</summary>
    [JsonPropertyName("tenantMaximumNodes")]
    public int? MaximumNodes { get; init; }

    /// <summary>Gets the tenant's nodes not yet assigned to a domain.</summary>
    [JsonPropertyName("tenantFreeNodes")]
    public int? FreeNodes { get; init; }

    /// <summary>Gets the tenant's nodes assigned to its domains.</summary>
    [JsonPropertyName("tenantUsedNodes")]
    public int? UsedNodes { get; init; }

    /// <summary>Gets each of the tenant's domains' nodes.</summary>
    public IReadOnlyList<NetBrainDomainLicenseNodes> Domains { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
