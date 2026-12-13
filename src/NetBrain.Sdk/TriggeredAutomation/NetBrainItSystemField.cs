// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>A field of an Integrated IT System data model category.</summary>
/// <param name="Name">The field's name in the third-party system.</param>
/// <param name="Label">The field's name in NetBrain.</param>
public sealed record NetBrainItSystemField(string Name, string Label)
{
    /// <summary>Gets how the field's numbered values read in NetBrain, if they need translating.</summary>
    public IReadOnlyList<NetBrainItSystemValueMapping> Mappings { get; init => field = value ?? []; } = [];
}
