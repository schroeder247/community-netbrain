// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Aam;

/// <summary>Represents a path a batch added, with its application; golden path and verification state stay in <see cref="AdditionalProperties"/>.</summary>
public sealed record NetBrainAamBatchPath
{
    /// <summary>Gets the application's name (<c>aamName</c>).</summary>
    [JsonPropertyName("aamName")]
    public string? ApplicationName { get; init; }

    /// <summary>Gets the application's id (<c>aamId</c>).</summary>
    [JsonPropertyName("aamId")]
    public string? ApplicationId { get; init; }

    /// <summary>Gets the path's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the path's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the source's address, or a device's name, as NetBrain writes it.</summary>
    /// <remarks>Text, not an address: NetBrain answers a device's name in <c>sourceIp</c> and <c>destIp</c> too (R13/AAM (Application Assurance Module)/Add Path to Application.md:148).</remarks>
    public string? SourceIp { get; init; }

    /// <summary>Gets the source's name.</summary>
    public string? SourceName { get; init; }

    /// <summary>Gets the destination's address, or a device's name, as NetBrain writes it (<c>destIp</c>).</summary>
    [JsonPropertyName("destIp")]
    public string? DestinationIp { get; init; }

    /// <summary>Gets the destination's name (<c>destName</c>).</summary>
    [JsonPropertyName("destName")]
    public string? DestinationName { get; init; }

    /// <summary>Gets the protocol (<c>protocolKeyWord</c>).</summary>
    [JsonPropertyName("protocolKeyWord")]
    public string? ProtocolKeyword { get; init; }

    /// <summary>Gets how the path is routed.</summary>
    public NetBrainAamRoutingScheme? RoutingScheme { get; init; }

    /// <summary>Gets the multicast group, if any.</summary>
    public string? Group { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
