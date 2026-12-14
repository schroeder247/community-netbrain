// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>A time of day a scheduled plugin task starts at, and optionally ends at, in the schedule's time zone.</summary>
public sealed record NetBrainPluginTimeRange
{
    /// <summary>Gets the time of day it starts at.</summary>
    public required TimeOnly Start { get; init; }

    /// <summary>Gets the time of day it ends at, if it does.</summary>
    public TimeOnly? End { get; init; }
}
