// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Paths;

/// <summary>
/// Represents what a path calculation found (one entry of <c>path_overview</c>, <c>GET
/// /V1/CMDB/Path/Calculation/{taskID}/OverView</c>): the paths from the source to the destination, each a set of branches
/// of hops.
/// </summary>
public sealed record NetBrainPathOverview
{
    /// <summary>Gets the paths, such as the L3 path and the L2 path.</summary>
    [JsonPropertyName("path_list")]
    public IReadOnlyList<NetBrainPathDetail> Paths { get; init => field = value ?? []; } = [];

    /// <summary>Gets the calculation's state, such as <c>Success</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets why the calculation failed, as NetBrain sent it.</summary>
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
