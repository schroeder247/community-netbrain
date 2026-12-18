// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Topology;

/// <summary>Reads and builds NetBrain's topology (Topology Management): the calls every release family shares.</summary>
public class NetBrainTopologyClient
{
    private readonly NetBrainTransport? _transport;
    private readonly bool _pagesOneIpTable;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainTopologyClient()
    {
    }

    internal NetBrainTopologyClient(NetBrainTransport transport, bool pagesOneIpTable = true)
    {
        _transport = transport;
        _pagesOneIpTable = pagesOneIpTable;
    }

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers the switch port an end system is connected to.</summary>
    /// <param name="ip">The end system's IP address.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The switch and port.</returns>
    public virtual Task<NetBrainConnectedSwitchPort> GetConnectedSwitchPortAsync(string ip, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ip);
        return Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Topology/Devices/{ip}/ConnectedSwitchPort").Route("ip", ip),
            NetBrainJsonContext.Default.ConnectedSwitchPortEnvelope,
            reply => new NetBrainConnectedSwitchPort(ip, reply.Hostname ?? string.Empty, reply.Interface ?? string.Empty), cancellationToken);
    }

    /// <summary>
    /// Starts building the layer 2 or layer 3 topology of every device in the domain and returns; follow it with
    /// <see cref="GetBuildStatusAsync"/> or use <see cref="RunBuildAndWaitAsync"/>. One build runs per domain at a time.
    /// </summary>
    /// <param name="topology"><see cref="NetBrainTopologyType.Layer2"/> (<c>POST /V1/CMDB/Topology/Tasks/L2</c>) or <see cref="NetBrainTopologyType.Layer3"/> (<c>…/L3</c>).</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The build task's id.</returns>
    /// <remarks>
    /// NetBrain documents the layer 3 build in every release, but its page has no method line before R12, only its address
    /// line and examples, which agree (docs/upstream-defects.md, METHOD-LINE-722362); the endpoint catalog takes the method
    /// from those examples, so it lists the build in every family.
    /// </remarks>
    public virtual async Task<string> StartBuildAsync(NetBrainTopologyType topology, CancellationToken cancellationToken = default)
    {
        string path = topology switch
        {
            NetBrainTopologyType.Layer2 => "/V1/CMDB/Topology/Tasks/L2",
            NetBrainTopologyType.Layer3 => "/V1/CMDB/Topology/Tasks/L3",
            _ => throw new ArgumentOutOfRangeException(nameof(topology), topology, "NetBrain builds the layer 2 or the layer 3 topology on request."),
        };
        string taskId = await Transport.SendAsync(NetBrainRequest.Post(path), DeviceDataJsonContext.Default.TopologyBuildEnvelope,
            static reply => reply.TaskId is { Length: > 0 } id ? id : throw new InvalidDataException("NetBrain started the build but sent no task id."), cancellationToken).ConfigureAwait(false);
        NetBrainLog.TopologyBuildStarted(Transport.Logger, topology.ToString(), taskId);
        return taskId;
    }

    /// <summary>Answers a topology build task's state (<c>GET /V1/CMDB/Topology/Tasks/{taskId}/Status</c>).</summary>
    /// <param name="taskId">The id <see cref="StartBuildAsync"/> answered.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state.</returns>
    /// <exception cref="NetBrainApiException">No such task, or it has not started yet (791006, <see cref="NetBrainApiErrorKind.NotFound"/>).</exception>
    public virtual Task<NetBrainTopologyBuildStatus> GetBuildStatusAsync(string taskId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Topology/Tasks/{taskId}/Status").Route("taskId", taskId),
            DeviceDataJsonContext.Default.TopologyBuildStatusEnvelope, static reply => BuildStatus(reply.Status), cancellationToken);
    }

    /// <summary>
    /// Starts a topology build and waits for it to finish. Each build has its own task id, so no earlier build's state
    /// is taken for this one's; while NetBrain answers that the task does not exist yet (791006, which its page gives for a
    /// task not started yet), the wait goes on.
    /// </summary>
    /// <param name="topology"><see cref="NetBrainTopologyType.Layer2"/> or <see cref="NetBrainTopologyType.Layer3"/>.</param>
    /// <param name="polling">How often to ask and how long to wait; every 10 seconds for up to 1 hour when unset.</param>
    /// <param name="cancellationToken">Cancels the wait (the build goes on on the server).</param>
    /// <returns>The build task's id.</returns>
    /// <exception cref="TimeoutException">The build did not finish within the polling timeout.</exception>
    public virtual async Task<string> RunBuildAndWaitAsync(NetBrainTopologyType topology, NetBrainPollingOptions? polling = null, CancellationToken cancellationToken = default)
    {
        string taskId = await StartBuildAsync(topology, cancellationToken).ConfigureAwait(false);
        return await WaitForBuildAsync(taskId, polling, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Waits for a topology build this or another process started to finish. While NetBrain answers that the task does
    /// not exist yet (791006, which its page gives for a task not started yet), the wait goes on.
    /// </summary>
    /// <param name="taskId">The build's task id, as <see cref="StartBuildAsync"/> answered it.</param>
    /// <param name="polling">How often to ask and how long to wait; every 10 seconds for up to 1 hour when unset.</param>
    /// <param name="cancellationToken">Cancels the wait (the build goes on on the server).</param>
    /// <returns>The build task's id.</returns>
    /// <exception cref="TimeoutException">The build did not finish within the polling timeout.</exception>
    public virtual Task<string> WaitForBuildAsync(string taskId, NetBrainPollingOptions? polling = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return NetBrainPoller.PollAsync(Transport.Time, polling, TimeSpan.FromSeconds(10), TimeSpan.FromHours(1), "Topology build " + taskId,
            async (_, _, ct) =>
            {
                string state;
                try
                {
                    NetBrainTopologyBuildStatus status = await GetBuildStatusAsync(taskId, ct).ConfigureAwait(false);
                    state = status.ToString();
                    if (status == NetBrainTopologyBuildStatus.Finished)
                    {
                        NetBrainLog.TopologyBuildPolled(Transport.Logger, taskId, state);
                        return NetBrainPoll<string>.Done(taskId, state);
                    }
                }
                catch (NetBrainApiException refusal) when (refusal.Kind == NetBrainApiErrorKind.NotFound)
                {
                    state = "not started";
                }
                NetBrainLog.TopologyBuildPolled(Transport.Logger, taskId, state);
                return NetBrainPoll<string>.Pending(state);
            }, cancellationToken);
    }

    /// <summary>The most devices Get Device Neighbors answers per call (10 to 100; 50 when not asked).</summary>
    private const int NeighborPage = 100;

    /// <summary>
    /// Answers the neighbor connections of devices in the given topologies
    /// (<c>GET /V1/CMDB/Topology/Devices/Neighbors</c>, in the <c>version=1</c> form NetBrain documents from 8.01).
    /// </summary>
    /// <param name="hostnames">The devices.</param>
    /// <param name="types">
    /// The topologies; <see cref="NetBrainTopologyType.Layer3"/> and <see cref="NetBrainTopologyType.Layer2"/> when empty.
    /// <see cref="NetBrainTopologyType.Layer2Overlay"/> is documented from R12.
    /// </param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One entry per connection.</returns>
    /// <remarks>
    /// NetBrain answers this call a page of devices at a time: 50 unless <c>limit</c> asks for up to 100, the rest from
    /// <c>skip</c> on (R12/Topology Management/Get Device Neighbors by Topology Type API.md:60-61; the same table is in
    /// 8.01 to R11.1b's Version_1 page). Servers older than 8.01 know only the <c>version=0</c> form. So the
    /// devices are asked for 100 at a time, and each such call is paged on, <c>skip</c> advanced by the devices answered,
    /// until every device asked for is answered, or a page is empty or brings no device not answered already (a name
    /// NetBrain does not know, or a server that ignores <c>skip</c>).
    /// </remarks>
    public virtual Task<IReadOnlyList<NetBrainNeighbor>> GetNeighborsAsync(IReadOnlyList<string> hostnames, IReadOnlyList<NetBrainTopologyType>? types = null, CancellationToken cancellationToken = default) =>
        NeighborsAsync(hostnames, types, null, cancellationToken);

    private protected async Task<IReadOnlyList<NetBrainNeighbor>> NeighborsAsync(IReadOnlyList<string> hostnames, IReadOnlyList<NetBrainTopologyType>? types, bool? filterBus, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(hostnames);
        if (hostnames.Count == 0) throw new ArgumentException("Name at least one device.", nameof(hostnames));
        IReadOnlyList<NetBrainTopologyType> topologies = types is { Count: > 0 } ? types : [NetBrainTopologyType.Layer3, NetBrainTopologyType.Layer2];
        string[] topoTypes = [.. topologies.Select(t => ((int)t).ToString(CultureInfo.InvariantCulture))];
        List<NetBrainNeighbor> neighbors = [];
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
                    .Query("limit", NeighborPage)
                    .Query("filterBus", filterBus);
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
                        neighbors.Add(new NetBrainNeighbor(hostname, neighbor.Interface, neighbor.Media, neighbor.Topology,
                            neighbor.ConnectedDevice?.Device, neighbor.ConnectedDevice?.Interface));
                    }
                }
                if (!more || answered.Count >= asked) break;
                skip += page.Count;
            }
        }
        return neighbors;
    }

    /// <summary>
    /// Lists One-IP table rows matching <paramref name="query"/> (<c>GET /V1/CMDB/Topology/OneIPTable</c>), a page at a
    /// time as the caller reads.
    /// </summary>
    /// <param name="query">What to match.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>The rows.</returns>
    /// <remarks>
    /// R12.1 and later page by cursor, R10.1 to R12 by index (<c>beginIndex</c> and <c>count</c>). The 8.x releases
    /// document no paging: they are asked once and answer every matching row.
    /// </remarks>
    public virtual IAsyncEnumerable<NetBrainOneIpEntry> EnumerateOneIpTableAsync(NetBrainOneIpQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return OneIpPagesAsync(query, cancellationToken);
    }

    private async IAsyncEnumerable<NetBrainOneIpEntry> OneIpPagesAsync(NetBrainOneIpQuery query, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string? after = null;
        int? begin = null;
        while (true)
        {
            NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/Topology/OneIPTable")
                .Query("ip", query.Ip).Query("lan", query.LanSegment).Query("mac", query.Mac).Query("switch_name", query.SwitchName)
                .Query("dns", query.Dns).Query("source", query.Source);
            if (_pagesOneIpTable) request = request.Query("count", query.PageSize).Query("afterId", after).Query("beginIndex", begin);
            OneIpEnvelope page = await Transport.SendAsync(request, NetBrainJsonContext.Default.OneIpEnvelope, static reply => reply, cancellationToken).ConfigureAwait(false);
            List<NetBrainOneIpEntry> entries = page.Entries ?? [];
            foreach (NetBrainOneIpEntry entry in entries) yield return entry;
            if (!_pagesOneIpTable) yield break;
            if (page.Paging is { } paging)
            {
                // R12.1 and later page by cursor.
                if (paging is not { HasMore: true, NextAfterId: { Length: > 0 } next } || string.Equals(next, after, StringComparison.Ordinal)) yield break;
                after = next;
            }
            else
            {
                // R10.1 to R12.0 have no cursor and answer no paging block: a full page means more, from the next index.
                // A short page is the last; so is a long one, from a server that ignores count and answers everything.
                if (entries.Count != query.PageSize) yield break;
                begin = (begin ?? 0) + entries.Count;
            }
        }
    }

    private static NetBrainTopologyBuildStatus BuildStatus(JsonElement? status) => status switch
    {
        { ValueKind: JsonValueKind.String } text => text.GetString()?.Trim().ToUpperInvariant() switch
        {
            "RUNNING" or "1" => NetBrainTopologyBuildStatus.Running,
            "FINISHED" or "2" => NetBrainTopologyBuildStatus.Finished,
            _ => NetBrainTopologyBuildStatus.Unknown,
        },
        { ValueKind: JsonValueKind.Number } code when code.TryGetInt32(out int value) && value is 1 or 2 => (NetBrainTopologyBuildStatus)value,
        _ => NetBrainTopologyBuildStatus.Unknown,
    };
}
