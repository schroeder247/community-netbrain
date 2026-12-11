// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Runtime.CompilerServices;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Topology;

/// <summary>
/// The topology calls of R12 and later: neighbors by topology type and the One-IP table, in the shapes R12 documents
/// (both changed fields in R12 and R12.1).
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

    /// <summary>Answers the neighbor connections of devices in the given topologies.</summary>
    /// <param name="hostnames">The devices.</param>
    /// <param name="types">The topologies; <see cref="NetBrainTopologyType.Layer3"/> and <see cref="NetBrainTopologyType.Layer2"/> when empty.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One entry per connection.</returns>
    public virtual Task<IReadOnlyList<NetBrainNeighbor>> GetNeighborsAsync(IReadOnlyList<string> hostnames, IReadOnlyList<NetBrainTopologyType>? types = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(hostnames);
        if (hostnames.Count == 0) throw new ArgumentException("Name at least one device.", nameof(hostnames));
        IReadOnlyList<NetBrainTopologyType> topologies = types is { Count: > 0 } ? types : [NetBrainTopologyType.Layer3, NetBrainTopologyType.Layer2];
        // NetBrain takes repeated parameters (hostname=a&hostname=b); a JSON array in the query fails with HTTP 500.
        NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/Topology/Devices/Neighbors")
            .Query("hostname", hostnames)
            .Query("topoType", topologies.Select(t => ((int)t).ToString(System.Globalization.CultureInfo.InvariantCulture)))
            .Query("version", "1");
        return Transport.SendAsync(request, NetBrainJsonContext.Default.NeighborsEnvelope, static reply => (IReadOnlyList<NetBrainNeighbor>)[..
            from entry in reply.Topology ?? []
            from neighbor in entry.Neighbors ?? []
            select new NetBrainNeighbor(entry.Hostname ?? string.Empty, neighbor.Interface, neighbor.Media, neighbor.Topology,
                neighbor.ConnectedDevice?.Device, neighbor.ConnectedDevice?.Interface)], cancellationToken);
    }

    /// <summary>Lists One-IP table rows matching <paramref name="query"/>, a page at a time as the caller reads.</summary>
    /// <param name="query">What to match.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>The rows.</returns>
    public virtual IAsyncEnumerable<NetBrainOneIpEntry> EnumerateOneIpTableAsync(NetBrainOneIpQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return OneIpPagesAsync(query, cancellationToken);
    }

    private async IAsyncEnumerable<NetBrainOneIpEntry> OneIpPagesAsync(NetBrainOneIpQuery query, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string? after = null;
        while (true)
        {
            NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/Topology/OneIPTable")
                .Query("ip", query.Ip).Query("lan", query.LanSegment).Query("mac", query.Mac).Query("switch_name", query.SwitchName)
                .Query("dns", query.Dns).Query("source", query.Source).Query("count", query.PageSize).Query("afterId", after);
            OneIpEnvelope page = await Transport.SendAsync(request, NetBrainJsonContext.Default.OneIpEnvelope, static reply => reply, cancellationToken).ConfigureAwait(false);
            foreach (NetBrainOneIpEntry entry in page.Entries ?? []) yield return entry;
            if (page.Paging is not { HasMore: true, NextAfterId: { Length: > 0 } next } || string.Equals(next, after, StringComparison.Ordinal)) yield break;
            after = next;
        }
    }
}
