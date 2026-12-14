// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Net.Sockets;

namespace Community.NetBrain.Paths;

/// <summary>
/// Represents a path to calculate: from <see cref="Source"/>, through a gateway NetBrain resolved for it, to
/// <see cref="Destination"/>. Leave <see cref="SourceGateway"/> out to have the calculation take the first gateway NetBrain
/// resolves for the source, or resolve them first (<see cref="NetBrainPathsClient.ResolveGatewaysAsync(IPAddress, CancellationToken)"/>)
/// and pass one of its answers unchanged: NetBrain accepts a gateway built by hand and then fails the calculation.
/// </summary>
/// <remarks>
/// To calculate from a client whose gateway NetBrain cannot resolve, resolve the gateways of an unused address in the
/// subnet of the gateway interface you want and pass that entry with the client's own <see cref="Source"/>;
/// resolving the gateway device's own address makes the path start at the gateway instead (R13's documentation).
/// </remarks>
public sealed record NetBrainPathRequest
{
    /// <summary>Gets the source address.</summary>
    public required IPAddress Source { get; init => field = value ?? throw new ArgumentNullException(nameof(Source)); }

    /// <summary>
    /// Gets the source's gateway, as <see cref="NetBrainPathsClient.ResolveGatewaysAsync(IPAddress, CancellationToken)"/>
    /// answered it, or <see langword="null"/> for the first gateway NetBrain resolves for <see cref="Source"/> when the
    /// calculation starts.
    /// </summary>
    public NetBrainPathGateway? SourceGateway { get; init; }

    /// <summary>Gets the destination address.</summary>
    public required IPAddress Destination { get; init => field = value ?? throw new ArgumentNullException(nameof(Destination)); }

    /// <summary>Gets the source port, for TCP or UDP; <see langword="null"/> for none.</summary>
    public int? SourcePort { get; init; }

    /// <summary>Gets the destination port, for TCP or UDP; <see langword="null"/> for none.</summary>
    public int? DestinationPort { get; init; }

    /// <summary>Gets the IP protocol of the traffic; <see cref="ProtocolType.IPv4"/> (4) unless set, as NetBrain's examples use.</summary>
    public ProtocolType Protocol { get; init; } = ProtocolType.IPv4;

    /// <summary>Gets whether the calculation reads the devices live rather than the current baseline.</summary>
    public bool Live { get; init; }

    /// <summary>Gets the advanced settings (R10.1 and later, and 8.x servers that resolve gateways in that form).</summary>
    public NetBrainPathOptions? Options { get; init; }

    /// <summary>Gets the routing scheme (R10.1 and later, and 8.x servers that resolve gateways in that form).</summary>
    public NetBrainRoutingScheme? RoutingScheme { get; init; }

    /// <summary>Gets the group the calculation is for (R10.1 and later, and 8.x servers that resolve gateways in that form).</summary>
    /// <remarks>
    /// Calculate Path says the group is needed for unicast (R13/Path Management/Calculate Path API.md:46), while Path
    /// Browser calls it the multicast group (R13/Path Browser/Get Saved Paths API.md:65); it is sent as given and not checked.
    /// </remarks>
    public string? Group { get; init; }

    /// <summary>
    /// Gets which path NetBrain 7.x and 8.x calculate; only for a gateway resolved in their form (<c>sourceGwIP</c>);
    /// <see cref="NetBrainPathType.L3"/> when <see langword="null"/> there, and refused with any other gateway.
    /// </summary>
    public NetBrainPathType? PathType { get; init; }
}
