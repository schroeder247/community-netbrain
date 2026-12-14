// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Topology;

/// <summary>Names a topology NetBrain keeps (<c>topoType</c>).</summary>
public enum NetBrainTopologyType
{
    /// <summary>No topology; not a value NetBrain accepts.</summary>
    None = 0,

    /// <summary>The layer 3 topology.</summary>
    Layer3 = 1,

    /// <summary>The layer 2 topology.</summary>
    Layer2 = 2,

    /// <summary>The IPv6 layer 3 topology.</summary>
    Ipv6Layer3 = 3,

    /// <summary>The layer 3 VPN topology.</summary>
    Layer3Vpn = 4,

    /// <summary>The layer 2 overlay topology.</summary>
    Layer2Overlay = 5,
}
