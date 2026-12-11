// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>Represents the context map of a device that is not Cisco ACI (mode 5, <c>context_map_legacy_device_para</c>).</summary>
/// <param name="Device">The device; the request's <see cref="NetBrainTriggerRequest.Device"/> when <see langword="null"/>.</param>
public sealed record NetBrainTriggerLegacyContextMap(string? Device = null) : NetBrainTriggerMap
{
    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.LegacyDeviceContext;

    internal override TriggerMapWire ToWire() => new()
    {
        MapCreateMode = (int)Mode,
        LegacyPara = new(Device),
    };
}
