// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Interfaces;

/// <summary>Names a kind of interface NetBrain keeps attributes for (<c>interfaceType</c>).</summary>
public enum NetBrainInterfaceType
{
    /// <summary>Interfaces parsed from the configuration, as the layer 2 topology uses them (<c>intfs</c>).</summary>
    Physical = 0,

    /// <summary>IPv4 interfaces, as the layer 3 topology uses them (<c>ipIntfs</c>).</summary>
    Ipv4,

    /// <summary>IPv6 interfaces (<c>ip6Intfs</c>).</summary>
    Ipv6,

    /// <summary>IPsec VPN interfaces (<c>ipsecVpnIntfs</c>).</summary>
    IpsecVpn,

    /// <summary>GRE VPN interfaces (<c>greVpnIntfs</c>).</summary>
    GreVpn,
}
