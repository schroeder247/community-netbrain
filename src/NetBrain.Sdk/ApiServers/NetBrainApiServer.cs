// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.ApiServers;

/// <summary>Represents an API server configured in the domain: a third-party service NetBrain reads devices from, such as ServiceNow, AWS or Azure.</summary>
public sealed record NetBrainApiServer
{
    /// <summary>Gets the API server's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the API server's name.</summary>
    public string? ServerName { get; init; }

    /// <summary>Gets the API server's description (<c>desc</c>).</summary>
    [JsonPropertyName("desc")]
    public string? Description { get; init; }

    /// <summary>Gets the API adapter, such as <c>ServiceNow API Adapter</c>.</summary>
    public string? ApiSourceType { get; init; }

    /// <summary>Gets the third-party service's address.</summary>
    public string? Endpoint { get; init; }

    /// <summary>Gets the user name NetBrain signs in to the service with.</summary>
    public string? Username { get; init; }

    /// <summary>Gets the front server or front server group that reaches the service (<c>frontserverAndGroupName</c>).</summary>
    [JsonPropertyName("frontserverAndGroupName")]
    public string? FrontServerAndGroupName { get; init; }

    /// <summary>Gets the front server or group's id.</summary>
    public string? FrontServerAndGroupId { get; init; }

    /// <summary>Gets the front server's details, such as <c>testFS(192.168.28.123)</c> (<c>fsInfo</c>).</summary>
    [JsonPropertyName("fsInfo")]
    public string? FrontServerInfo { get; init; }

    /// <summary>Gets how many devices are assigned to it (<c>deviceCounts</c>).</summary>
    [JsonPropertyName("deviceCounts")]
    public int? DeviceCount { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
