// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>
/// Represents the map a triggered diagnosis opens (<c>map_setting</c>): one derived type per map mode NetBrain documents,
/// each writing its own parameter object beside <c>map_create_mode</c>.
/// </summary>
public abstract record NetBrainTriggerMap
{
    private protected NetBrainTriggerMap()
    {
    }

    /// <summary>Gets the map mode (<c>map_create_mode</c>).</summary>
    public abstract NetBrainTriggerMapMode Mode { get; }

    /// <summary>Writes the map setting as NetBrain names it.</summary>
    internal abstract TriggerMapWire ToWire();
}
