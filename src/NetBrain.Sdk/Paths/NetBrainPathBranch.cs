// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Paths;

/// <summary>Represents one branch of a path (an entry of <c>branch_list</c>): its hops in order and how it ended.</summary>
public sealed record NetBrainPathBranch
{
    /// <summary>Gets the hops, in order.</summary>
    [JsonPropertyName("hop_detail_list")]
    public IReadOnlyList<NetBrainPathHopDetail> Hops { get; init => field = value ?? []; } = [];

    /// <summary>Gets the branch's state, such as <c>Success</c> or <c>Failed</c>.</summary>
    public string? Status { get; init; }

    /// <summary>Gets why the branch failed, when it did.</summary>
    [JsonPropertyName("failure_reason")]
    public string? FailureReason { get; init; }

    /// <summary>Gets the class of the failure, such as <c>Lack of related information</c>.</summary>
    public string? Category { get; init; }

    /// <summary>Gets NetBrain's code for the failure; -1 when there is none.</summary>
    [JsonPropertyName("error_code")]
    public int? ErrorCode { get; init; }

    /// <summary>Gets the failure's priority.</summary>
    public int? Priority { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
