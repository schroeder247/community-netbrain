// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Aam;

/// <summary>Represents an application path as NetBrain answers it.</summary>
public sealed record NetBrainAamPath
{
    /// <summary>Gets the path's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the path's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the source as given.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the source's address, or name.</summary>
    public string? SourceIp { get; init; }

    /// <summary>Gets the destination as given (<c>dest</c>).</summary>
    [JsonPropertyName("dest")]
    public string? Destination { get; init; }

    /// <summary>Gets the destination's address, or name (<c>destIp</c>).</summary>
    [JsonPropertyName("destIp")]
    public string? DestinationIp { get; init; }

    /// <summary>Gets the protocol's number, such as 256 for IP.</summary>
    public int? Protocol { get; init; }

    /// <summary>Gets the protocol (<c>protocolKeyWord</c>).</summary>
    [JsonPropertyName("protocolKeyWord")]
    public string? ProtocolKeyword { get; init; }

    /// <summary>Gets how the path is routed.</summary>
    public NetBrainAamRoutingScheme? RoutingScheme { get; init; }

    /// <summary>Gets the multicast group, if any.</summary>
    public string? Group { get; init; }

    /// <summary>Gets the advanced options (<c>advancedOption</c>).</summary>
    [JsonPropertyName("advancedOption")]
    public NetBrainAamPathOptions? Options { get; init; }

    /// <summary>Gets the application's id.</summary>
    public string? ApplicationId { get; init; }

    /// <summary>Gets the application's name.</summary>
    public string? ApplicationName { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
