// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Net.NetworkInformation;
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

    /// <summary>The most devices Get Device Neighbors answers per call (10 to 100; 50 when not asked).</summary>
    private const int NeighborPage = 100;

    /// <summary>Answers the neighbor connections of devices in the given topologies, read whole.</summary>
    /// <param name="hostnames">The devices.</param>
    /// <param name="types">The topologies; <see cref="NetBrainTopologyType.Layer3"/> and <see cref="NetBrainTopologyType.Layer2"/> when empty.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One entry per connection.</returns>
    /// <remarks>Reads <see cref="EnumerateNeighborsAsync"/> to its end.</remarks>
    public virtual async Task<IReadOnlyList<NetBrainNeighbor>> GetNeighborsAsync(IReadOnlyList<string> hostnames, IReadOnlyList<NetBrainTopologyType>? types = null, CancellationToken cancellationToken = default) =>
        await EnumerateNeighborsAsync(hostnames, types, cancellationToken).ToListAsync(cancellationToken).ConfigureAwait(false);

    /// <summary>Lists the neighbor connections of devices in the given topologies, a page at a time as the caller reads.</summary>
    /// <param name="hostnames">The devices.</param>
    /// <param name="types">The topologies; <see cref="NetBrainTopologyType.Layer3"/> and <see cref="NetBrainTopologyType.Layer2"/> when empty.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>One entry per connection.</returns>
    /// <remarks>
    /// From R12, NetBrain answers this call a page of devices at a time: 50 unless <c>limit</c> asks for up to 100, the
    /// rest from <c>skip</c> on (R12/Topology Management/Get Device Neighbors by Topology Type API.md:60-61). So the
    /// devices are asked for 100 at a time, and each such call is paged on, <c>skip</c> advanced by the devices answered,
    /// until every device asked for is answered, or a page is empty or brings no device not answered already (a name
    /// NetBrain does not know, or a server that ignores <c>skip</c>).
    /// </remarks>
    public virtual IAsyncEnumerable<NetBrainNeighbor> EnumerateNeighborsAsync(IReadOnlyList<string> hostnames, IReadOnlyList<NetBrainTopologyType>? types = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(hostnames);
        if (hostnames.Count == 0) throw new ArgumentException("Name at least one device.", nameof(hostnames));
        IReadOnlyList<NetBrainTopologyType> topologies = types is { Count: > 0 } ? types : [NetBrainTopologyType.Layer3, NetBrainTopologyType.Layer2];
        return NeighborPagesAsync([.. hostnames], [.. topologies.Select(t => ((int)t).ToString(System.Globalization.CultureInfo.InvariantCulture))], cancellationToken);
    }

    private async IAsyncEnumerable<NetBrainNeighbor> NeighborPagesAsync(string[] hostnames, string[] topoTypes, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        foreach (string[] batch in hostnames.Chunk(NeighborPage))
        {
            HashSet<string> answered = new(StringComparer.OrdinalIgnoreCase);
            int asked = batch.Distinct(StringComparer.OrdinalIgnoreCase).Count();
            for (int skip = 0; ;)
            {
                // NetBrain takes repeated parameters (hostname=a&hostname=b); a JSON array in the query fails with HTTP 500.
                NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/Topology/Devices/Neighbors")
                    .Query("hostname", batch)
                    .Query("topoType", topoTypes)
                    .Query("version", "1")
                    .Query("skip", skip)
                    .Query("limit", NeighborPage);
                List<NeighborEntryWire> page = await Transport.SendAsync(request, NetBrainJsonContext.Default.NeighborsEnvelope,
                    static reply => reply.Topology ?? [], cancellationToken).ConfigureAwait(false);
                bool more = false;
                foreach (NeighborEntryWire entry in page)
                {
                    string hostname = entry.Hostname ?? string.Empty;
                    if (!answered.Add(hostname)) continue;
                    more = true;
                    foreach (NeighborWire neighbor in entry.Neighbors ?? [])
                    {
                        yield return new NetBrainNeighbor
                        {
                            Device = hostname,
                            Interface = neighbor.Interface,
                            Media = neighbor.Media,
                            Topology = NetBrainTopologyName.TryParse(neighbor.Topology, out NetBrainTopologyName topology) ? topology : default,
                            NeighborDevice = neighbor.ConnectedDevice?.Device,
                            NeighborInterface = neighbor.ConnectedDevice?.Interface,
                        };
                    }
                }
                if (!more || answered.Count >= asked) break;
                skip += page.Count;
            }
        }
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

    /// <summary>Lists the One-IP table rows of an IP address: where it lives and how it connects.</summary>
    /// <param name="ip">The address.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>The rows.</returns>
    public virtual IAsyncEnumerable<NetBrainOneIpEntry> EnumerateOneIpTableAsync(IPAddress ip, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ip);
        return EnumerateOneIpTableAsync(new NetBrainOneIpQuery { Ip = ip }, cancellationToken);
    }

    /// <summary>Lists the One-IP table rows of a MAC address: the addresses it holds and the switch ports it is on.</summary>
    /// <param name="mac">The MAC address.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>The rows.</returns>
    public virtual IAsyncEnumerable<NetBrainOneIpEntry> EnumerateOneIpTableAsync(PhysicalAddress mac, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(mac);
        return EnumerateOneIpTableAsync(new NetBrainOneIpQuery { Mac = mac }, cancellationToken);
    }

    private async IAsyncEnumerable<NetBrainOneIpEntry> OneIpPagesAsync(NetBrainOneIpQuery query, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string? after = null;
        int? begin = null;
        while (true)
        {
            NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/Topology/OneIPTable")
                .Query("ip", query.Ip?.ToString())
                .Query("lan", query.LanSegment?.ToString())
                .Query("mac", query.Mac is null ? null : NetBrainValues.MacText(query.Mac))
                .Query("switch_name", query.SwitchName)
                .Query("dns", query.Dns)
                .Query("source", query.Source == default ? null : query.Source.ToString())
                .Query("count", query.PageSize)
                .Query("afterId", after)
                .Query("beginIndex", begin);
            OneIpEnvelope page = await Transport.SendAsync(request, NetBrainJsonContext.Default.OneIpEnvelope, static reply => reply, cancellationToken).ConfigureAwait(false);
            List<NetBrainOneIpEntry> entries = page.Entries ?? [];
            foreach (NetBrainOneIpEntry entry in entries) yield return entry;
            if (page.Paging is { } paging)
            {
                // R12.1 and later page by cursor.
                if (paging is not { HasMore: true, NextAfterId: { Length: > 0 } next } || string.Equals(next, after, StringComparison.Ordinal)) yield break;
                after = next;
            }
            else
            {
                // R12.0 has no cursor and answers no paging block: a full page means more, from the next index.
                if (entries.Count < query.PageSize) yield break;
                begin = (begin ?? 0) + entries.Count;
            }
        }
    }
}
