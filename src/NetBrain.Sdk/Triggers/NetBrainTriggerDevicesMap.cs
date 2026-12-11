// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>Represents a map of several devices (mode 9, <c>map_devices_para</c>).</summary>
/// <param name="Devices">The devices.</param>
/// <remarks>
/// NetBrain's overview page puts <c>include_neighbor</c> and <c>neighbor_type</c> in <c>map_devices_para</c> (R13/Trigger
/// Diagnosis API/Trigger Diagnosis API.md:99), its page for this mode in <c>map_setting</c> (Trigger Map API -- Open
/// Multi devices map.md:43), and its example uses neither; they are sent in <c>map_devices_para</c>, as the single-device
/// map sends them.
/// </remarks>
public sealed record NetBrainTriggerDevicesMap(IReadOnlyList<string> Devices) : NetBrainTriggerMap
{
    /// <summary>Gets the devices.</summary>
    public IReadOnlyList<string> Devices { get; init; } = Devices is { Count: > 0 } ? Devices : throw new ArgumentException("Name at least one device.", nameof(Devices));

    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.MultipleDevices;

    /// <summary>Gets whether NetBrain links the devices itself.</summary>
    public bool? AutoLink { get; init; }

    /// <summary>Gets the topology the devices are linked by, such as <c>L2_Topo_Type</c> or <c>L3_Topo_Type</c>.</summary>
    public string? AutoLinkType { get; init; }

    /// <summary>Gets whether the devices' neighbors are drawn too.</summary>
    public bool? IncludeNeighbors { get; init; }

    /// <summary>Gets the topology the neighbors are found by, such as <c>L3_Topo_Type</c>, <c>Ipv6_L3_Topo_Type</c> or <c>L2_Topo_Type</c>.</summary>
    public string? NeighborType { get; init; }

    internal override TriggerMapWire ToWire() => new()
    {
        MapCreateMode = (int)Mode,
        DevicesPara = new(Devices, AutoLink, AutoLinkType, IncludeNeighbors, NeighborType),
    };
}
