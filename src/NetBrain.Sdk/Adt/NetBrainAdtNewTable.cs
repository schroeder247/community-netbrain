// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Adt;

/// <summary>A manual ADT to create: its name, the folder it goes in, and its columns (static data types only).</summary>
/// <param name="Name">The table's name.</param>
/// <param name="Location">The folder, such as <c>/Shared Tables</c>.</param>
public sealed record NetBrainAdtNewTable(string Name, string Location)
{
    /// <summary>Gets the table's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the table's columns; at least one.</summary>
    public IReadOnlyList<NetBrainAdtTableColumn> Columns { get; init => field = value ?? []; } = [];
}
