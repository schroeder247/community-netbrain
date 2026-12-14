// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Adt;

/// <summary>A column of a manual ADT (Automation Data Table): static data types only, such as String or Int.</summary>
public sealed record NetBrainAdtTableColumn
{
    /// <summary>Gets the column's name, its unique key, which rows use.</summary>
    public string ColumnName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the name NetBrain shows.</summary>
    public string DisplayName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the data type, such as <c>String</c>.</summary>
    public string DataType { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the column's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the values to choose from (<c>candidateValue</c>), as Edit Column shows them.</summary>
    [JsonPropertyName("candidateValue")]
    public IReadOnlyList<string> CandidateValues { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
