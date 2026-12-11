// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>Represents a map that exists already (mode 2, <c>map_open_para</c>).</summary>
/// <param name="MapId">The map's id.</param>
/// <param name="Duplicate">Whether a copy of the map is opened rather than the map itself; NetBrain refuses a map id without it.</param>
public sealed record NetBrainTriggerExistingMap(string MapId, bool Duplicate) : NetBrainTriggerMap
{
    /// <summary>Gets the map's id.</summary>
    public string MapId { get; init; } = !string.IsNullOrWhiteSpace(MapId) ? MapId : throw new ArgumentException("Name the map by its id.", nameof(MapId));

    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.ExistingMap;

    /// <summary>Gets the id of the site the map belongs to.</summary>
    public string? SiteId { get; init; }

    /// <summary>Gets the id of the device group the map belongs to.</summary>
    public string? DeviceGroupId { get; init; }

    internal override TriggerMapWire ToWire() => new()
    {
        MapCreateMode = (int)Mode,
        OpenPara = new(MapId, SiteId, DeviceGroupId, Duplicate),
    };
}
