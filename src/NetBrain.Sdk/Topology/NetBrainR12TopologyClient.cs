// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;

namespace Community.NetBrain.Topology;

/// <summary>
/// The topology calls of R12 and later: the core's, with neighbors that can leave out shared links (<c>filterBus</c>).
/// </summary>
public class NetBrainR12TopologyClient : NetBrainTopologyClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR12TopologyClient()
    {
    }

    internal NetBrainR12TopologyClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <summary>
    /// Answers the neighbor connections of devices in the given topologies, as
    /// <see cref="NetBrainTopologyClient.GetNeighborsAsync(IReadOnlyList{string}, IReadOnlyList{NetBrainTopologyType}?, CancellationToken)"/>
    /// does, optionally without the neighbors that share a link (<c>filterBus</c>, R12 and later).
    /// </summary>
    /// <param name="hostnames">The devices.</param>
    /// <param name="types">The topologies; <see cref="NetBrainTopologyType.Layer3"/> and <see cref="NetBrainTopologyType.Layer2"/> when empty.</param>
    /// <param name="excludeSharedLinks">
    /// <see langword="true"/> to leave out the neighbors on the same link (uplink or downlink) in the same medium, as
    /// NetBrain's <c>filterBus</c> does; <see langword="false"/> for every neighbor.
    /// </param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One entry per connection.</returns>
    public virtual Task<IReadOnlyList<NetBrainNeighbor>> GetNeighborsAsync(IReadOnlyList<string> hostnames, IReadOnlyList<NetBrainTopologyType>? types, bool excludeSharedLinks, CancellationToken cancellationToken = default) =>
        NeighborsAsync(hostnames, types, excludeSharedLinks, cancellationToken);
}
