// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json;
using Community.NetBrain.Http;

namespace Community.NetBrain.Topology;

/// <summary>Reads and builds NetBrain's topology (Topology Management): the calls every release family shares.</summary>
public class NetBrainTopologyClient
{
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainTopologyClient()
    {
    }

    internal NetBrainTopologyClient(NetBrainTransport transport) => _transport = transport;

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
    /// line and examples, which agree (docs/upstream-defects.md, METHOD-LINE-722362); the endpoint catalog therefore lists
    /// it from R12 on and <see cref="Services.NetBrainService.SendAsync"/> refuses it before, where this call does not.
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
    /// <param name="pollInterval">How often to ask for the state; 10 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 1 hour when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the build goes on on the server).</param>
    /// <returns>The build task's id.</returns>
    /// <exception cref="TimeoutException">The build did not finish within <paramref name="timeout"/>.</exception>
    public virtual async Task<string> RunBuildAndWaitAsync(NetBrainTopologyType topology, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        TimeSpan interval = pollInterval ?? TimeSpan.FromSeconds(10);
        TimeSpan limit = timeout ?? TimeSpan.FromHours(1);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero, nameof(pollInterval));
        TimeProvider time = Transport.Time;
        string taskId = await StartBuildAsync(topology, cancellationToken).ConfigureAwait(false);
        long started = time.GetTimestamp();
        while (true)
        {
            // The pause runs while the state is asked for, so polls start an interval apart however long a reply takes.
            Task pause = Task.Delay(interval, time, cancellationToken);
            string state;
            try
            {
                NetBrainTopologyBuildStatus status = await GetBuildStatusAsync(taskId, cancellationToken).ConfigureAwait(false);
                if (status == NetBrainTopologyBuildStatus.Finished)
                {
                    NetBrainLog.TopologyBuildPolled(Transport.Logger, taskId, status.ToString());
                    return taskId;
                }
                state = status.ToString();
            }
            catch (NetBrainApiException refusal) when (refusal.Kind == NetBrainApiErrorKind.NotFound)
            {
                state = "not started";
            }
            NetBrainLog.TopologyBuildPolled(Transport.Logger, taskId, state);
            if (time.GetElapsedTime(started) >= limit)
                throw new TimeoutException(string.Create(CultureInfo.InvariantCulture, $"Topology build {taskId} was still {state} after {limit}."));
            await pause.ConfigureAwait(false);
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
