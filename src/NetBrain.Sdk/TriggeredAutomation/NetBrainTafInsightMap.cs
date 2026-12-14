// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>The map NetBrain's AI diagnosis drew (<c>insightMap</c>).</summary>
/// <param name="MapId">The map's id.</param>
/// <param name="MapName">The map's name.</param>
/// <param name="MapType">The map's type, a number NetBrain's page leaves unexplained.</param>
public sealed record NetBrainTafInsightMap(string? MapId, string? MapName, int? MapType);
