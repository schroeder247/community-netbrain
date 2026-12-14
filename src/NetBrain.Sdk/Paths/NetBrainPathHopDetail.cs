// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Topology;

namespace Community.NetBrain.Paths;

/// <summary>Represents one hop of a path branch in detail (an entry of <c>hop_detail_list</c>).</summary>
public sealed record NetBrainPathHopDetail
{
    /// <summary>Gets the hop's id.</summary>
    public string HopId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the id of the hop before this one; all zeros at the source.</summary>
    [JsonPropertyName("preHopId")]
    public string? PreviousHopId { get; init; }

    /// <summary>Gets the id of the hop this branch splits from, if any.</summary>
    public string? ParentHopId { get; init; }

    /// <summary>Gets the hop's place in the branch, from 0.</summary>
    /// <remarks>NetBrain spells the field <c>sequnce</c>.</remarks>
    [JsonPropertyName("sequnce")]
    public int? Sequence { get; init; }

    /// <summary>Gets the device the hop leaves.</summary>
    [JsonPropertyName("fromDev")]
    public NetBrainPathHopDevice? FromDevice { get; init; }

    /// <summary>Gets the interface the hop leaves by.</summary>
    [JsonPropertyName("fromIntf")]
    public NetBrainPathHopInterface? FromInterface { get; init; }

    /// <summary>Gets the device the hop reaches.</summary>
    [JsonPropertyName("toDev")]
    public NetBrainPathHopDevice? ToDevice { get; init; }

    /// <summary>Gets the interface the hop arrives on.</summary>
    [JsonPropertyName("toIntf")]
    public NetBrainPathHopInterface? ToInterface { get; init; }

    /// <summary>Gets the id of the medium between the two devices.</summary>
    public string? MediaId { get; init; }

    /// <summary>Gets the medium between the two devices.</summary>
    [JsonPropertyName("mediaInfo")]
    public NetBrainPathMedia? Media { get; init; }

    /// <summary>Gets the hop's topology, such as <see cref="NetBrainTopologyName.Layer3"/>; <see langword="default"/> when NetBrain sent none.</summary>
    [JsonPropertyName("topoType")]
    public NetBrainTopologyName TopologyType { get; init; }

    /// <summary>Gets whether the two devices are linked point to point.</summary>
    [JsonPropertyName("isP2P")]
    public bool? IsPointToPoint { get; init; }

    /// <summary>Gets whether the hop is complete.</summary>
    public bool? IsComplete { get; init; }

    /// <summary>Gets whether the hop is the source's gateway.</summary>
    public bool? IsGateway { get; init; }

    /// <summary>Gets the access control list applied at the hop (R12.3 and later).</summary>
    public string? Acl { get; init; }

    /// <summary>Gets the policy-based routing applied at the hop (R12.3 and later).</summary>
    public string? Pbr { get; init; }

    /// <summary>Gets the policy applied at the hop (R12.3 and later).</summary>
    public string? Policy { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
