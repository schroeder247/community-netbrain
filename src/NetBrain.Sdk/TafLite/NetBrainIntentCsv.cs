// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>A Network Intent result's CSV table.</summary>
public sealed record NetBrainIntentCsv
{
    /// <summary>Gets the table's file name.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets the table, as CSV text.</summary>
    public string? Csv { get; init; }
}
