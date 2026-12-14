// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>A column of a TAF Lite ADT view.</summary>
public sealed record NetBrainAdtColumn
{
    /// <summary>Gets the column's display name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the column's data type, such as <c>String</c>, <c>Device List</c> or <c>Map</c>.</summary>
    public string? Type { get; init; }
}
