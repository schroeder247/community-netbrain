// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>A Network Intent result's CSV table.</summary>
/// <param name="FileName">The table's file name.</param>
/// <param name="Csv">The table, as CSV text.</param>
public sealed record NetBrainIntentCsv(string? FileName, string? Csv);
