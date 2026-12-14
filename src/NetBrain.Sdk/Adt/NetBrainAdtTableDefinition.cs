// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Adt;

/// <summary>A manual ADT to create: its name, the folder it goes in, and its columns (static data types only).</summary>
public sealed record NetBrainAdtTableDefinition
{
    /// <summary>Gets the table's name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the folder, such as <c>/Shared Tables</c>.</summary>
    public required string Location { get; init; }

    /// <summary>Gets the table's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the table's columns; at least one.</summary>
    public IReadOnlyList<NetBrainAdtTableColumn> Columns { get; init => field = value ?? []; } = [];
}
