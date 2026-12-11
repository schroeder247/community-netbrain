// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>Represents the site map of a device (mode 1, <c>map_device_sitemap_para</c>).</summary>
/// <param name="Device">The device whose site map opens.</param>
public sealed record NetBrainTriggerSiteMap(string Device) : NetBrainTriggerMap
{
    /// <summary>Gets the device whose site map opens.</summary>
    public string Device { get; init; } = !string.IsNullOrWhiteSpace(Device) ? Device : throw new ArgumentException("Name the device.", nameof(Device));

    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.SiteMap;

    /// <summary>Gets whether a copy of the site map is opened rather than the map itself.</summary>
    public bool? Duplicate { get; init; }

    internal override TriggerMapWire ToWire() => new()
    {
        MapCreateMode = (int)Mode,
        SiteMapPara = new(Device, Duplicate),
    };
}
