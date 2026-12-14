// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Aam;

/// <summary>An AAM application to create or update: its name, description and devices.</summary>
public sealed record NetBrainAamApplicationDefinition
{
    /// <summary>Gets the application's name, unique in the domain.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the application's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the devices it runs on, by name, with their weights.</summary>
    public IReadOnlyList<NetBrainAamDevice> RelatedDevices { get; init => field = value ?? []; } = [];
}
