// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Net.NetworkInformation;

namespace Community.NetBrain.Topology;

/// <summary>Represents what to look up in the One-IP table; every value is matched by NetBrain, none on this machine.</summary>
public sealed record NetBrainOneIpQuery
{
    /// <summary>Gets the IP address.</summary>
    public IPAddress? Ip { get; init; }

    /// <summary>Gets the subnet, such as <c>20.10.14.0/24</c>.</summary>
    public IPNetwork? LanSegment { get; init; }

    /// <summary>Gets the MAC address; sent as NetBrain writes it, <c>0022.BDF8.19FF</c>.</summary>
    public PhysicalAddress? Mac { get; init; }

    /// <summary>Gets the switch name.</summary>
    public string? SwitchName { get; init; }

    /// <summary>Gets the DNS name.</summary>
    public string? Dns { get; init; }

    /// <summary>Gets how the rows were learned, such as <see cref="NetBrainOneIpSource.Manual"/>; any way when <see langword="default"/>.</summary>
    public NetBrainOneIpSource Source { get; init; }

    /// <summary>Gets how many rows to ask for per page; the default is 100.</summary>
    public int PageSize { get; init; } = 100;
}
