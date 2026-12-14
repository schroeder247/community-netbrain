// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>A time of day a scheduled plugin task starts at, and optionally ends at, in the schedule's time zone.</summary>
public sealed record NetBrainPluginTimeRange
{
    /// <summary>Gets when it starts, after local midnight.</summary>
    public required TimeSpan Start { get; init; }

    /// <summary>Gets when it ends, after local midnight, if it does.</summary>
    public TimeSpan? End { get; init; }
}
