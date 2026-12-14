// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.ApiServers;

/// <summary>Represents an Azure account in API Server Manager (R10.1 and later); NetBrain never answers its secret.</summary>
public sealed record NetBrainAzureAccount
{
    /// <summary>Gets the API server's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the account's endpoint: its client or VM id.</summary>
    public string? AccountId { get; init; }

    /// <summary>Gets the API server's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the API server's description (<c>desc</c>).</summary>
    [JsonPropertyName("desc")]
    public string? Description { get; init; }

    /// <summary>Gets how NetBrain reaches the account, as NetBrain names it.</summary>
    [JsonPropertyName("AccessMethod")]
    public string? AccessMethod { get; init; }

    /// <summary>Gets the directory (tenant) id (<c>AZURE_TENANT_ID</c>).</summary>
    [JsonPropertyName("AZURE_TENANT_ID")]
    public string? TenantId { get; init; }

    /// <summary>Gets the virtual networks discovery leaves out (<c>EXCLUDED_VIRTUAL_NETWORKS</c>).</summary>
    [JsonPropertyName("EXCLUDED_VIRTUAL_NETWORKS")]
    public string? ExcludedVirtualNetworks { get; init; }

    /// <summary>Gets the only virtual networks discovery takes in (<c>INCLUDED_VIRTUAL_NETWORKS</c>).</summary>
    [JsonPropertyName("INCLUDED_VIRTUAL_NETWORKS")]
    public string? IncludedVirtualNetworks { get; init; }

    /// <summary>Gets the front server or group that reaches Azure.</summary>
    public string? FrontServerAndGroupId { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
