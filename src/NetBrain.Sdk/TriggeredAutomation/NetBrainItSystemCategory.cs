// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>A category of an Integrated IT System data model.</summary>
/// <param name="Name">The category's name.</param>
public sealed record NetBrainItSystemCategory(string Name)
{
    /// <summary>Gets the category's fields.</summary>
    public IReadOnlyList<NetBrainItSystemField> Fields { get; init => field = value ?? []; } = [];
}
