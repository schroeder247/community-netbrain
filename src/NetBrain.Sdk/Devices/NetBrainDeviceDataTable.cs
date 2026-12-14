// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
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
}
