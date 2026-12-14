// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Adt;

/// <summary>Represents a manual ADT (Automation Data Table): its columns and rows.</summary>
public sealed record NetBrainAdtTable
{
    /// <summary>Gets the table's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the table's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the table's path, such as <c>Shared Tables/ADT Test1</c>.</summary>
    public string? Location { get; init; }

    /// <summary>Gets the table's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the table's columns.</summary>
    public IReadOnlyList<NetBrainAdtTableColumn> Columns { get; init => field = value ?? []; } = [];

    /// <summary>Gets the table's rows, as NetBrain sends them.</summary>
    public IReadOnlyList<JsonElement> Rows { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
