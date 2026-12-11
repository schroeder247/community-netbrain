// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Discovery;

/// <summary>Represents a scheduled discovery task to create or change.</summary>
/// <param name="Name">The task name.</param>
/// <param name="StartDate">The first day it may run.</param>
/// <param name="EndDate">The last day it may run; after <paramref name="StartDate"/>.</param>
/// <param name="Schedule">When it runs.</param>
public sealed record NetBrainDiscoveryTaskDefinition(string Name, DateOnly StartDate, DateOnly EndDate, NetBrainDiscoverySchedule Schedule)
{
    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets whether the task is enabled; the server enables it when <see langword="null"/>.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets the front servers or front server groups the task uses.</summary>
    public IReadOnlyList<string>? FrontServers { get; init; }
}
