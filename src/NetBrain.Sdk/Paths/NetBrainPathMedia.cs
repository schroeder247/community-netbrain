// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Topology;

namespace Community.NetBrain.Paths;

/// <summary>Represents the medium between the two devices of a path hop (<c>mediaInfo</c>).</summary>
public sealed record NetBrainPathMedia
{
    /// <summary>Gets the medium's name, such as a subnet.</summary>
    [JsonPropertyName("mediaName")]
    public string? Name { get; init; }

    /// <summary>Gets the medium's type, such as <c>Lan</c>.</summary>
    [JsonPropertyName("mediaType")]
    public string? Type { get; init; }

    /// <summary>Gets the medium's topology, such as <see cref="NetBrainTopologyName.Layer3"/>; <see langword="default"/> when NetBrain sent none.</summary>
    [JsonPropertyName("topoType")]
    public NetBrainTopologyName TopologyType { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
