// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;
using Community.NetBrain.Topology;

namespace Community.NetBrain.Triggers;

/// <summary>Represents a map of several devices (mode 9, <c>map_devices_para</c>).</summary>
/// <remarks>
/// NetBrain's overview page puts <c>include_neighbor</c> and <c>neighbor_type</c> in <c>map_devices_para</c> (R13/Trigger
/// Diagnosis API/Trigger Diagnosis API.md:99), its page for this mode in <c>map_setting</c> (Trigger Map API -- Open
/// Multi devices map.md:43), and its example uses neither; they are sent in <c>map_devices_para</c>, as the single-device
/// map sends them.
/// </remarks>
public sealed record NetBrainTriggerDevicesMap : NetBrainTriggerMap
{
    /// <summary>Gets the devices.</summary>
    public required IReadOnlyList<string> Devices { get; init => field = value is { Count: > 0 } ? value : throw new ArgumentException("Name at least one device.", nameof(Devices)); }

    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.MultipleDevices;

    /// <summary>Gets whether NetBrain links the devices itself.</summary>
    public bool? AutoLink { get; init; }

    /// <summary>Gets the topology the devices are linked by: <see cref="NetBrainTopologyName.Layer2"/> or <see cref="NetBrainTopologyName.Layer3"/>; not sent when <see langword="default"/>.</summary>
    public NetBrainTopologyName AutoLinkType { get; init; }

    /// <summary>Gets whether the devices' neighbors are drawn too.</summary>
    public bool? IncludeNeighbors { get; init; }

    /// <summary>Gets the topology the neighbors are found by: <see cref="NetBrainTopologyName.Layer3"/>, <see cref="NetBrainTopologyName.Ipv6Layer3"/> or <see cref="NetBrainTopologyName.Layer2"/>; not sent when <see langword="default"/>.</summary>
    public NetBrainTopologyName NeighborType { get; init; }

    internal override TriggerMapWire ToWire() => new()
    {
        MapCreateMode = (int)Mode,
        DevicesPara = new(
            Devices is { Count: > 0 } ? Devices : throw new ArgumentException("Name at least one device.", nameof(Devices)),
            AutoLink, AutoLinkType == default ? null : AutoLinkType.ToString(), IncludeNeighbors, NeighborType == default ? null : NeighborType.ToString()),
    };
}
