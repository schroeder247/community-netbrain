// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>A time of day a scheduled plugin task starts at, and optionally ends at, in the schedule's time zone.</summary>
/// <param name="Start">When it starts, after local midnight.</param>
/// <param name="End">When it ends, after local midnight, if it does.</param>
public sealed record NetBrainPluginTimeRange(TimeSpan Start, TimeSpan? End = null);
