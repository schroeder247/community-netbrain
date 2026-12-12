// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.TafLite;

/// <summary>Represents a page of a TAF Lite ADT view: its columns, and its rows of cells in column order.</summary>
public sealed record NetBrainAdtData
{
    /// <summary>Gets the ADT's name.</summary>
    public string? AdtName { get; init; }

    /// <summary>Gets the columns, with each one's data type (String, Device List, Map and so on).</summary>
    public IReadOnlyList<NetBrainAdtColumn> Columns { get; init => field = value ?? []; } = [];

    /// <summary>
    /// Gets the rows, each a list of cells in column order. A cell is an object whose shape follows its column's type: a
    /// <c>value</c>, or an <c>id</c> and <c>name</c>, beside a field named after the column.
    /// </summary>
    public IReadOnlyList<IReadOnlyList<JsonElement>> Rows { get; init => field = value ?? []; } = [];

    /// <summary>Gets NetBrain's summary, such as <c>16 Rows 18 Columns</c>.</summary>
    public string? Summary { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }

    /// <summary>Answers a row's cells by column name: each cell's field named after its column, else its <c>value</c>, else the whole cell.</summary>
    /// <param name="index">The row, from 0.</param>
    /// <returns>The row's values by column name, in column order.</returns>
    public IReadOnlyList<KeyValuePair<string, JsonElement>> GetRow(int index)
    {
        IReadOnlyList<JsonElement> cells = Rows[index];
        List<KeyValuePair<string, JsonElement>> row = [];
        for (int i = 0; i < cells.Count; i++)
        {
            string name = i < Columns.Count && Columns[i].Name is { Length: > 0 } n ? n : "Column" + (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
            JsonElement cell = cells[i];
            JsonElement value = cell.ValueKind == JsonValueKind.Object && cell.TryGetProperty(name, out JsonElement named) ? named
                : cell.ValueKind == JsonValueKind.Object && cell.TryGetProperty("value", out JsonElement plain) ? plain
                : cell;
            row.Add(new(name, value));
        }
        return row;
    }
}

/// <summary>A column of a TAF Lite ADT view.</summary>
/// <param name="Name">The column's display name.</param>
/// <param name="Type">The column's data type, such as <c>String</c>, <c>Device List</c> or <c>Map</c>.</param>
public sealed record NetBrainAdtColumn(string? Name, string? Type);
