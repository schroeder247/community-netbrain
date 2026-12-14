// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>
/// An Integrated IT System data model: the source a third-party system's events come from, and how NetBrain reads each
/// category's fields. Creating one under a name that exists merges it into that definition.
/// </summary>
public sealed record NetBrainItSystemModel
{
    /// <summary>Gets the definition's name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the source address, which triggers name as their source.</summary>
    public required string Source { get; init; }

    /// <summary>Gets the definition's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the categories and their fields.</summary>
    public IReadOnlyList<NetBrainItSystemCategory> Categories { get; init => field = value ?? []; } = [];
}
