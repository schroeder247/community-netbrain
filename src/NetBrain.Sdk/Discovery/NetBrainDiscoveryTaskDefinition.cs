// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Discovery;

/// <summary>Represents a scheduled discovery task to create or change.</summary>
public sealed record NetBrainDiscoveryTaskDefinition
{
    /// <summary>Gets the task name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the first day it may run.</summary>
    public required DateOnly StartDate { get; init; }

    /// <summary>Gets the last day it may run; after <see cref="StartDate"/>.</summary>
    public required DateOnly EndDate { get; init; }

    /// <summary>Gets when it runs.</summary>
    public required NetBrainDiscoverySchedule Schedule { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets whether the task is enabled; the server enables it when <see langword="null"/>.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets the front servers or front server groups the task uses.</summary>
    public IReadOnlyList<string>? FrontServers { get; init; }
}
