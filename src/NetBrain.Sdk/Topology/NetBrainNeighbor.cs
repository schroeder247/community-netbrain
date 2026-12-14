// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Topology;

/// <summary>Represents one neighbor connection of a device.</summary>
public sealed record NetBrainNeighbor
{
    /// <summary>Gets the device whose neighbor this is.</summary>
    public string Device { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the device's interface that forms the connection.</summary>
    public string? Interface { get; init; }

    /// <summary>Gets the media the connection belongs to, such as a subnet.</summary>
    public string? Media { get; init; }

    /// <summary>Gets the topology the connection belongs to, such as <see cref="NetBrainTopologyName.Layer3"/>; <see langword="default"/> when NetBrain sent none.</summary>
    public NetBrainTopologyName Topology { get; init; }

    /// <summary>Gets the device at the other end.</summary>
    public string? NeighborDevice { get; init; }

    /// <summary>Gets the neighbor's interface.</summary>
    public string? NeighborInterface { get; init; }
}
