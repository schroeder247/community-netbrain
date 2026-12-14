// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Paths;

/// <summary>Represents how traffic is routed along a path (<c>routingScheme</c>).</summary>
/// <remarks>Calculate Path documents <see cref="Unicast"/> and <see cref="Multicast"/>; a triggered path map documents all five.</remarks>
public enum NetBrainRoutingScheme
{
    /// <summary>One source to one destination.</summary>
    Unicast = 0,

    /// <summary>One source to a group.</summary>
    Multicast = 1,

    /// <summary>One source to every host of a segment (triggered path maps only).</summary>
    Broadcast = 2,

    /// <summary>One source to the nearest of several destinations (triggered path maps only).</summary>
    Anycast = 3,

    /// <summary>One source to the hosts of an area (triggered path maps only).</summary>
    Geocast = 4,
}
