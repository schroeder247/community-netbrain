// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;
using Community.NetBrain.Interfaces;

namespace Community.NetBrain.Paths;

/// <summary>
/// Represents an interface at one end of a path hop (<c>fromIntf</c>, <c>toIntf</c>); NetBrain's key and display objects
/// stay in <see cref="AdditionalProperties"/>.
/// </summary>
public sealed record NetBrainPathHopInterface
{
    /// <summary>Gets the physical interface's name, such as <c>Ethernet0/1</c>.</summary>
    /// <remarks>NetBrain spells the field <c>PhysicalInftName</c>.</remarks>
    [JsonPropertyName("PhysicalInftName")]
    public string? Name { get; init; }

    /// <summary>Gets the interface's address with its prefix length, such as <c>192.0.2.1/24</c>; <see langword="null"/> when it has none or NetBrain sent no address.</summary>
    [JsonPropertyName("ipLoc")]
    [JsonConverter(typeof(InterfaceAddressConverter))]
    public NetBrainInterfaceAddress? IpLocation { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
