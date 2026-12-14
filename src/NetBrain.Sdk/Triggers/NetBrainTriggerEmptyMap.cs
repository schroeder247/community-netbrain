// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>Represents an empty map (mode 4).</summary>
public sealed record NetBrainTriggerEmptyMap : NetBrainTriggerMap
{
    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.EmptyMap;

    internal override TriggerMapWire ToWire() => new() { MapCreateMode = (int)Mode };
}
