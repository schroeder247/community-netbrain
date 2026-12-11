// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Topology;

/// <summary>Represents one neighbor connection of a device.</summary>
/// <param name="Device">The device whose neighbor this is.</param>
/// <param name="Interface">The device's interface that forms the connection.</param>
/// <param name="Media">The media the connection belongs to, such as a subnet.</param>
/// <param name="Topology">The topology the connection belongs to, as NetBrain names it (<c>L3_Topo_Type</c>).</param>
/// <param name="NeighborDevice">The device at the other end.</param>
/// <param name="NeighborInterface">The neighbor's interface.</param>
public sealed record NetBrainNeighbor(string Device, string? Interface, string? Media, string? Topology, string? NeighborDevice, string? NeighborInterface);
