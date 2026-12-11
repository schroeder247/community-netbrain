// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;

namespace Community.NetBrain.Devices;

/// <summary>Represents a device's data table, or a page of it, from the current baseline.</summary>
/// <param name="Columns">The column headers.</param>
/// <param name="Rows">The rows, one value per column in <paramref name="Columns"/>' order, as the server sent them.</param>
/// <param name="IsAllLoaded">Whether these are all of the table's rows.</param>
public sealed record NetBrainDeviceDataTable(IReadOnlyList<string> Columns, IReadOnlyList<IReadOnlyList<JsonElement>> Rows, bool IsAllLoaded);
