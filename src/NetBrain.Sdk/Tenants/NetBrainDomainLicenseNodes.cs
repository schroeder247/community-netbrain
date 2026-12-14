// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Tenants;

/// <summary>Represents a domain's share of the 8.x family's licence nodes.</summary>
public sealed record NetBrainDomainLicenseNodes
{
    /// <summary>Gets the domain id.</summary>
    [JsonPropertyName("domainId")]
    public string Id { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the domain name.</summary>
    [JsonPropertyName("domainName")]
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the nodes assigned to the domain.</summary>
    [JsonPropertyName("domainMaximumNodes")]
    public int? MaximumNodes { get; init; }

    /// <summary>Gets the domain's nodes not in use.</summary>
    [JsonPropertyName("domainFreeNodes")]
    public int? FreeNodes { get; init; }

    /// <summary>Gets the domain's nodes in use.</summary>
    [JsonPropertyName("domainUsedNodes")]
    public int? UsedNodes { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
