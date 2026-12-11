// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Paths;

/// <summary>Represents a path calculation that finished: its task and what it found.</summary>
/// <param name="TaskId">The calculation's task id, for <see cref="NetBrainPathsClient.GetResultAsync"/> and the like.</param>
/// <param name="Overview">What the calculation found (<c>GET /V1/CMDB/Path/Calculation/{taskID}/OverView</c>).</param>
public sealed record NetBrainPathCalculation(string TaskId, IReadOnlyList<NetBrainPathOverview> Overview);
