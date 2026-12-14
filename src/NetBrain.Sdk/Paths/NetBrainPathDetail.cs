// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Paths;

/// <summary>Represents one path of a calculation's overview (an entry of <c>path_list</c>): its branches of hops.</summary>
public sealed record NetBrainPathDetail
{
    /// <summary>Gets the path's name, such as <c>L3 Path</c>.</summary>
    [JsonPropertyName("path_name")]
    public string? Name { get; init; }

    /// <summary>Gets the path's description, such as <c>10.0.0.1 -&gt; 10.0.1.1</c>.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the path's state, such as <c>Success</c> or <c>Failed</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the branches the traffic can take.</summary>
    [JsonPropertyName("branch_list")]
    public IReadOnlyList<NetBrainPathBranch> Branches { get; init => field = value ?? []; } = [];

    /// <summary>Gets why the path failed, as NetBrain sent it.</summary>
    [JsonPropertyName("failure_reasons")]
    public IReadOnlyList<JsonElement> FailureReasons { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
