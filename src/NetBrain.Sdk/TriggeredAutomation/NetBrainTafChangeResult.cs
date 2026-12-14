// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>Represents a Network Intent's Change Management outcome (Get Trigger Result V2).</summary>
public sealed record NetBrainTafChangeResult
{
    /// <summary>Gets the log NetBrain kept of the change, as it sent it.</summary>
    public IReadOnlyList<JsonElement> Logs { get; init => field = value ?? []; } = [];

    /// <summary>Gets the runbooks made (<c>runbookInfos</c>).</summary>
    [JsonPropertyName("runbookInfos")]
    public IReadOnlyList<NetBrainTafRunbook> Runbooks { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
