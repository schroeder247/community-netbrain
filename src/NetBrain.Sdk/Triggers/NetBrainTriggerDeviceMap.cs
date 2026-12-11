// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>Represents a map of a device and its neighbors (mode 0, <c>map_device_para</c>).</summary>
/// <param name="Device">The device; the request's <see cref="NetBrainTriggerRequest.Device"/> when <see langword="null"/>.</param>
public sealed record NetBrainTriggerDeviceMap(string? Device = null) : NetBrainTriggerMap
{
    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.DeviceAndNeighbors;

    /// <summary>Gets whether the device's neighbors are drawn; NetBrain draws them all when <see langword="null"/>.</summary>
    public bool? IncludeNeighbors { get; init; }

    /// <summary>Gets the device's interfaces to draw.</summary>
    public IReadOnlyList<string>? Interfaces { get; init; }

    /// <summary>Gets the topology the neighbors are found by, such as <c>L3_Topo_Type</c>.</summary>
    public string? NeighborType { get; init; }

    internal override TriggerMapWire ToWire() => new()
    {
        MapCreateMode = (int)Mode,
        DevicePara = new(Device, IncludeNeighbors, Interfaces, NeighborType),
    };
}
