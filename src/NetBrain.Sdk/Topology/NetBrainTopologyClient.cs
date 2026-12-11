// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;

namespace Community.NetBrain.Topology;

/// <summary>Reads NetBrain's topology (Topology Management): the calls every release family shares.</summary>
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
}
