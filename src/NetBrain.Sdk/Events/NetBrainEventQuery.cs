// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Events;

/// <summary>Which Event Console events to answer.</summary>
public sealed record NetBrainEventQuery
{
    /// <summary>Gets whose events; all three scopes when empty.</summary>
    public IReadOnlyList<NetBrainEventScope> Scopes { get; init => field = value ?? []; } = [];

    /// <summary>Gets which levels; all three when empty.</summary>
    public IReadOnlyList<NetBrainEventLevel> Levels { get; init => field = value ?? []; } = [];

    /// <summary>Gets the earliest time of the events, if any.</summary>
    public DateTimeOffset? Start { get; init; }

    /// <summary>Gets the latest time of the events, if any.</summary>
    public DateTimeOffset? End { get; init; }
}
