// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Topology;

/// <summary>Represents what to look up in the One-IP table; every value is matched by NetBrain, none on this machine.</summary>
public sealed record NetBrainOneIpQuery
{
    /// <summary>Gets the IP address.</summary>
    public string? Ip { get; init; }

    /// <summary>Gets the subnet.</summary>
    public string? LanSegment { get; init; }

    /// <summary>Gets the MAC address.</summary>
    public string? Mac { get; init; }

    /// <summary>Gets the switch name.</summary>
    public string? SwitchName { get; init; }

    /// <summary>Gets the DNS name.</summary>
    public string? Dns { get; init; }

    /// <summary>Gets the row source.</summary>
    public string? Source { get; init; }

    /// <summary>Gets how many rows to ask for per page; the default is 100.</summary>
    public int PageSize { get; init; } = 100;
}
