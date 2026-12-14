// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Paths;

/// <summary>
/// Represents one hop of a calculated path (<c>GET /V1/CMDB/Path/Calculation/{taskID}/Result</c>); the hops link into a
/// directed graph through <see cref="NextHopIds"/>.
/// </summary>
public sealed record NetBrainPathHop
{
    /// <summary>Gets the hop's id.</summary>
    public string HopId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the device the hop leaves.</summary>
    [JsonPropertyName("srcDeviceName")]
    public string? SourceDevice { get; init; }

    /// <summary>Gets the interface of <see cref="SourceDevice"/> the traffic takes.</summary>
    /// <remarks>NetBrain's table spelled it <c>inboundIneterface</c> until R11.1a; its replies use <c>inboundInterface</c> (docs/upstream-defects.md).</remarks>
    public string? InboundInterface { get; init; }

    /// <summary>Gets the medium between the two devices, such as a subnet.</summary>
    public string? MediaName { get; init; }

    /// <summary>Gets the device the hop reaches.</summary>
    [JsonPropertyName("dstDeviceName")]
    public string? DestinationDevice { get; init; }

    /// <summary>Gets the interface of <see cref="DestinationDevice"/> the traffic arrives on.</summary>
    public string? OutboundInterface { get; init; }

    /// <summary>Gets the ids of the hops that follow this one; empty at the destination.</summary>
    [JsonPropertyName("nextHopIdList")]
    public IReadOnlyList<string> NextHopIds { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
