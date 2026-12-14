// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Runtime.CompilerServices;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.NetworkDefinitions;

/// <summary>
/// Manages Network Definitions (R12.3 and later): the device type and driver NetBrain gives the devices in an address
/// range. A change NetBrain answers with <c>success: false</c> throws <see cref="NetBrainApiException"/>, as a refusal does.
/// </summary>
public class NetBrainNetworkDefinitionsClient
{
    private const string Definitions = "/V1/network-definition";

    /// <summary>The definitions a page holds.</summary>
    private const int Page = 100;

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainNetworkDefinitionsClient()
    {
    }

    internal NetBrainNetworkDefinitionsClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Reads every Network Definition (<c>GET /V1/network-definition</c>), 100 to a page, as they are enumerated.</summary>
    /// <param name="cancellationToken">Cancels reading.</param>
    /// <returns>The definitions.</returns>
    /// <remarks>The page goes in the query, as the Python example sends it; the cURL example sends a body with its GET (docs/upstream-defects.md, NB-API-083).</remarks>
    public virtual async IAsyncEnumerable<NetBrainNetworkDefinition> EnumerateAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        for (int index = 1; ; index++)
        {
            NetworkDefinitionsEnvelope reply = await Transport.SendAsync(NetBrainRequest.Get(Definitions).Query("pageIndex", index).Query("pageSize", Page),
                NetworkDefinitionsJsonContext.Default.NetworkDefinitionsEnvelope, static r => r, cancellationToken).ConfigureAwait(false);
            List<NetBrainNetworkDefinition> page = reply.NetworkDefinitions ?? [];
            foreach (NetBrainNetworkDefinition definition in page) yield return definition;
            if (reply.HasMore != true || page.Count == 0) yield break;
        }
    }

    /// <summary>Creates a Network Definition (<c>POST /V1/network-definition</c>).</summary>
    /// <param name="definition">The device type, driver and range.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes once NetBrain has created it.</returns>
    /// <exception cref="NetBrainApiException">NetBrain refused it, or answered <c>success: false</c>.</exception>
    public virtual Task CreateAsync(NetBrainNetworkDefinitionSpec definition, CancellationToken cancellationToken = default) =>
        SuccessAsync(NetBrainRequest.Post(Definitions).Body(Body(null, definition), NetworkDefinitionsJsonContext.Default.NetworkDefinitionRequest), cancellationToken);

    /// <summary>Updates a Network Definition (<c>PUT /V1/network-definition</c>).</summary>
    /// <param name="id">The definition's id.</param>
    /// <param name="definition">The device type, driver and range.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes once NetBrain has updated it.</returns>
    /// <exception cref="NetBrainApiException">NetBrain refused it, or answered <c>success: false</c>.</exception>
    public virtual Task UpdateAsync(string id, NetBrainNetworkDefinitionSpec definition, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return SuccessAsync(NetBrainRequest.Put(Definitions).Body(Body(id, definition), NetworkDefinitionsJsonContext.Default.NetworkDefinitionRequest), cancellationToken);
    }

    /// <summary>Deletes a Network Definition (<c>DELETE /V1/network-definition</c>, the id in the body as the examples send it).</summary>
    /// <param name="id">The definition's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the definition is deleted.</returns>
    public virtual Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return Transport.SendAsync(NetBrainRequest.Delete(Definitions).Body(new NetworkDefinitionIdRequest(id), NetworkDefinitionsJsonContext.Default.NetworkDefinitionIdRequest), cancellationToken);
    }

    private static NetworkDefinitionRequest Body(string? id, NetBrainNetworkDefinitionSpec definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.DeviceTypeName, nameof(definition));
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.DriverName, nameof(definition));
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.IpAddressRange, nameof(definition));
        return new NetworkDefinitionRequest(id, definition.DeviceTypeName, definition.DriverName, definition.IpAddressRange, definition.IsRegex);
    }

    private async Task SuccessAsync(NetBrainRequest request, CancellationToken cancellationToken)
    {
        if (!await Transport.SendAsync(request, NetworkDefinitionsJsonContext.Default.SuccessEnvelope, static reply => reply.Succeeded ?? true, cancellationToken).ConfigureAwait(false))
            throw NetBrainApiException.Unsuccessful(Transport.Logger, request);
    }
}
