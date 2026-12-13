// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>
/// An Integrated IT System data model: the source a third-party system's events come from, and how NetBrain reads each
/// category's fields. Creating one under a name that exists merges it into that definition.
/// </summary>
/// <param name="Name">The definition's name.</param>
/// <param name="Source">The source address, which triggers name as their source.</param>
public sealed record NetBrainItSystemModel(string Name, string Source)
{
    /// <summary>Gets the definition's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the categories and their fields.</summary>
    public IReadOnlyList<NetBrainItSystemCategory> Categories { get; init => field = value ?? []; } = [];
}
