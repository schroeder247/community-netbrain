// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Paths;

/// <summary>Represents a path calculation that finished: its task and what it found.</summary>
public sealed record NetBrainPathCalculation
{
    /// <summary>Gets the calculation's task id, for <see cref="NetBrainPathsClient.GetResultAsync"/> and the like.</summary>
    public string TaskId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets what the calculation found (<c>GET /V1/CMDB/Path/Calculation/{taskID}/OverView</c>).</summary>
    public IReadOnlyList<NetBrainPathOverview> Overview { get; init => field = value ?? []; } = [];
}
