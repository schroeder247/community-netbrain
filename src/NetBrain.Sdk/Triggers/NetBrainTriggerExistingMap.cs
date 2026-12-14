// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>Represents a map that exists already (mode 2, <c>map_open_para</c>).</summary>
public sealed record NetBrainTriggerExistingMap : NetBrainTriggerMap
{
    /// <summary>Gets the map's id.</summary>
    public required string MapId { get; init => field = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Name the map by its id.", nameof(MapId)); }

    /// <summary>Gets whether a copy of the map is opened rather than the map itself; NetBrain refuses a map id without it.</summary>
    public required bool Duplicate { get; init; }

    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.ExistingMap;

    /// <summary>Gets the id of the site the map belongs to.</summary>
    public string? SiteId { get; init; }

    /// <summary>Gets the id of the device group the map belongs to.</summary>
    public string? DeviceGroupId { get; init; }

    internal override TriggerMapWire ToWire() => new()
    {
        MapCreateMode = (int)Mode,
        OpenPara = new(TriggerRunRequest.Named(MapId, nameof(MapId)), SiteId, DeviceGroupId, Duplicate),
    };
}
