// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;
using Community.NetBrain.Topology;

namespace Community.NetBrain.Triggers;

/// <summary>Represents a map of a device and its neighbors (mode 0, <c>map_device_para</c>).</summary>
public sealed record NetBrainTriggerDeviceMap : NetBrainTriggerMap
{
    /// <summary>Gets the device; the request's <see cref="NetBrainTriggerRequest.Device"/> when <see langword="null"/>.</summary>
    public string? Device { get; init; }

    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.DeviceAndNeighbors;

    /// <summary>Gets whether the device's neighbors are drawn; NetBrain draws them all when <see langword="null"/>.</summary>
    public bool? IncludeNeighbors { get; init; }

    /// <summary>Gets the device's interfaces to draw.</summary>
    public IReadOnlyList<string>? Interfaces { get; init; }

    /// <summary>Gets the topology the neighbors are found by, such as <see cref="NetBrainTopologyName.Layer3"/>; not sent when <see langword="default"/>.</summary>
    public NetBrainTopologyName NeighborType { get; init; }

    internal override TriggerMapWire ToWire() => new()
    {
        MapCreateMode = (int)Mode,
        DevicePara = new(Device, IncludeNeighbors, Interfaces, NeighborType == default ? null : NeighborType.ToString()),
    };
}
