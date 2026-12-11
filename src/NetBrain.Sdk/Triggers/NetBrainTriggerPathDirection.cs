// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Triggers;

/// <summary>Represents which way a triggered path map follows the traffic (<c>map_path_para.direction</c>).</summary>
public enum NetBrainTriggerPathDirection
{
    /// <summary>No direction; not a value NetBrain accepts.</summary>
    None = 0,

    /// <summary>From the source to the destination.</summary>
    OneWay = 1,

    /// <summary>There and back.</summary>
    RoundTrip = 2,
}
