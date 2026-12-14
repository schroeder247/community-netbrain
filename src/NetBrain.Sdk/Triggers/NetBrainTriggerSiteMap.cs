// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>Represents the site map of a device (mode 1, <c>map_device_sitemap_para</c>).</summary>
public sealed record NetBrainTriggerSiteMap : NetBrainTriggerMap
{
    /// <summary>Gets the device whose site map opens.</summary>
    public required string Device { get; init => field = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Name the device.", nameof(Device)); }

    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.SiteMap;

    /// <summary>Gets whether a copy of the site map is opened rather than the map itself.</summary>
    public bool? Duplicate { get; init; }

    internal override TriggerMapWire ToWire() => new()
    {
        MapCreateMode = (int)Mode,
        SiteMapPara = new(TriggerRunRequest.Named(Device, nameof(Device)), Duplicate),
    };
}
