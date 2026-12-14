// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>The map NetBrain's AI diagnosis drew (<c>insightMap</c>).</summary>
public sealed record NetBrainTafInsightMap
{
    /// <summary>Gets the map's id.</summary>
    public string? MapId { get; init; }

    /// <summary>Gets the map's name.</summary>
    public string? MapName { get; init; }

    /// <summary>Gets the map's type, a number NetBrain's page leaves unexplained.</summary>
    public int? MapType { get; init; }
}
