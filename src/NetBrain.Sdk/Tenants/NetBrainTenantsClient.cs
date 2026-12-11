// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;

namespace Community.NetBrain.Tenants;

/// <summary>Reads the tenants and domains the signed-in user can reach (Tenants and Domains Management).</summary>
public class NetBrainTenantsClient
{
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainTenantsClient()
    {
    }

    internal NetBrainTenantsClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers the tenants the user can reach.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tenants.</returns>
    public virtual Task<IReadOnlyList<NetBrainTenant>> ListAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Tenants"), NetBrainJsonContext.Default.TenantsEnvelope,
            static reply => (IReadOnlyList<NetBrainTenant>)(reply.Tenants ?? []), cancellationToken);

    /// <summary>Answers the domains of a tenant the user can reach.</summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The domains.</returns>
    public virtual Task<IReadOnlyList<NetBrainDomain>> ListDomainsAsync(string tenantId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        return Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Domains").Query("tenantId", tenantId), NetBrainJsonContext.Default.DomainsEnvelope,
            static reply => (IReadOnlyList<NetBrainDomain>)(reply.Domains ?? []), cancellationToken);
    }
}
