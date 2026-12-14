// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Paths;

/// <summary>Represents a device at one end of a path hop (<c>fromDev</c>, <c>toDev</c>).</summary>
public sealed record NetBrainPathHopDevice
{
    /// <summary>Gets the device's id.</summary>
    [JsonPropertyName("devId")]
    public string? Id { get; init; }

    /// <summary>Gets the device's hostname.</summary>
    [JsonPropertyName("devName")]
    public string? Name { get; init; }

    /// <summary>Gets NetBrain's device type code, such as 2001.</summary>
    [JsonPropertyName("devType")]
    public int? Type { get; init; }

    /// <summary>Gets the domain the device is in, when NetBrain names one.</summary>
    public string? DomainId { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
