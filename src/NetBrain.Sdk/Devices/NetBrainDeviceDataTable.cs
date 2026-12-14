// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;

namespace Community.NetBrain.Devices;

/// <summary>Represents a device's data table, or a page of it, from the current baseline.</summary>
public sealed record NetBrainDeviceDataTable
{
    /// <summary>Gets the column headers.</summary>
    public IReadOnlyList<string> Columns { get; init => field = value ?? []; } = [];

    /// <summary>Gets the rows, one value per column in <see cref="Columns"/>' order, as the server sent them.</summary>
    public IReadOnlyList<IReadOnlyList<JsonElement>> Rows { get; init => field = value ?? []; } = [];

    /// <summary>Gets whether these are all of the table's rows.</summary>
    public bool IsAllLoaded { get; init; }

    /// <summary>Answers a row's cells by column header, in column order; a cell past the headers is named <c>Column</c> and its position.</summary>
    /// <param name="index">The row, from 0.</param>
    /// <returns>The row's values by column header, a repeated header kept as NetBrain sent it.</returns>
    public IReadOnlyList<KeyValuePair<string, JsonElement>> GetRow(int index)
    {
        IReadOnlyList<JsonElement> cells = Rows[index];
        List<KeyValuePair<string, JsonElement>> row = new(cells.Count);
        for (int i = 0; i < cells.Count; i++)
            row.Add(new(i < Columns.Count && Columns[i] is { Length: > 0 } name ? name : "Column" + (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), cells[i]));
        return row;
    }
}
