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

/// <summary>A category of an Integrated IT System data model.</summary>
/// <param name="Name">The category's name.</param>
public sealed record NetBrainItSystemCategory(string Name)
{
    /// <summary>Gets the category's fields.</summary>
    public IReadOnlyList<NetBrainItSystemField> Fields { get; init => field = value ?? []; } = [];
}

/// <summary>A field of an Integrated IT System data model category.</summary>
/// <param name="Name">The field's name in the third-party system.</param>
/// <param name="Label">The field's name in NetBrain.</param>
public sealed record NetBrainItSystemField(string Name, string Label)
{
    /// <summary>Gets how the field's numbered values read in NetBrain, if they need translating.</summary>
    public IReadOnlyList<NetBrainItSystemValueMapping> Mappings { get; init => field = value ?? []; } = [];
}

/// <summary>How one numbered value of an Integrated IT System field reads in NetBrain.</summary>
/// <param name="Value">The value in the third-party system.</param>
/// <param name="Label">How NetBrain shows it.</param>
public sealed record NetBrainItSystemValueMapping(int Value, string Label);
