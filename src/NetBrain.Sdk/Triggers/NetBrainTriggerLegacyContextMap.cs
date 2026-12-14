// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>Represents the context map of a device that is not Cisco ACI (mode 5, <c>context_map_legacy_device_para</c>).</summary>
public sealed record NetBrainTriggerLegacyContextMap : NetBrainTriggerMap
{
    /// <summary>Gets the device; the request's <see cref="NetBrainTriggerRequest.Device"/> when <see langword="null"/>.</summary>
    public string? Device { get; init; }

    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.LegacyDeviceContext;

    internal override TriggerMapWire ToWire() => new()
    {
        MapCreateMode = (int)Mode,
        LegacyPara = new(Device),
    };
}
