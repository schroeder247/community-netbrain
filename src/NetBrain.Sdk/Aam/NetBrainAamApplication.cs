// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Aam;

/// <summary>Represents an AAM application: a name, and the devices it runs on with their weights.</summary>
public sealed record NetBrainAamApplication
{
    /// <summary>Gets the application's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the application's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the application's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the devices it runs on.</summary>
    public IReadOnlyList<NetBrainAamDevice> RelatedDevices { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
