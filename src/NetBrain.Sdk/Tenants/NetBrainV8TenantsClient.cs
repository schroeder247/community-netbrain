// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Runtime.ExceptionServices;
using System.Text.Json.Serialization.Metadata;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Tenants;

/// <summary>
/// The tenant and domain calls of the 8.x family (7.1 to R10.0a): tenants and domains are created and changed on
/// <c>/V1</c> with a licence node count (<c>maximumNodes</c>), where R10.1 and later take a licence per module on
/// <c>/V3</c>.
/// </summary>
/// <remarks>
/// R10 and R10.0a document Add Tenant and Add Domain on <c>/V2</c>, while their own examples call <c>/V1</c> and their
/// error examples still require <c>maximumNodes</c>, which the <c>/V2</c> tables leave out (docs/upstream-defects.md,
/// NB-API-014 and NB-API-062). So these are sent to <c>/V1</c>, documented through V8.03 and called by every 8.x
/// example, with the node count; a server that answers HTTP 404 there is sent the same body once more on <c>/V2</c>
/// (logged as event 1500). Update stayed on <c>/V1</c> until R10.1. License Node Information is read the same way.
/// </remarks>
public class NetBrainV8TenantsClient : NetBrainTenantsClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainV8TenantsClient()
    {
    }

    internal NetBrainV8TenantsClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <summary>Creates a tenant (<c>POST /V1/CMDB/Tenants</c>, or <c>/V2</c> on R10 and R10.0a).</summary>
    /// <param name="tenant">The tenant, with its <see cref="NetBrainTenantDefinition.MaximumNodes"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The new tenant's id.</returns>
    /// <exception cref="ArgumentException">The tenant has no node count, or one below 1; NetBrain requires one above 0.</exception>
    public override Task<string> CreateAsync(NetBrainTenantDefinition tenant, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentException.ThrowIfNullOrWhiteSpace(tenant.Name, nameof(tenant));
        if (tenant.MaximumNodes is not > 0)
        {
            throw new ArgumentException("The 8.x family requires the tenant's licence nodes (MaximumNodes), above 0; the licence per module (License) is R10.1's.", nameof(tenant));
        }
        V8TenantRequest body = new(null, tenant.Name, tenant.MaximumNodes, tenant.Description);
        return SendMovedAsync(version => NetBrainRequest.Post("/" + version + "/CMDB/Tenants").Body(body, TenantsJsonContext.Default.V8TenantRequest),
            TenantsJsonContext.Default.CreatedTenantEnvelope, static reply => reply.TenantId ?? string.Empty, cancellationToken);
    }

    /// <summary>Changes a tenant's name, node count or description (<c>PUT /V1/CMDB/Tenants</c>).</summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="tenant">The tenant as it is to be; NetBrain requires the name, and leaves the node count and description as they are when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public override Task UpdateAsync(string tenantId, NetBrainTenantDefinition tenant, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentException.ThrowIfNullOrWhiteSpace(tenant.Name, nameof(tenant));
        V8TenantRequest body = new(tenantId, tenant.Name, tenant.MaximumNodes, tenant.Description);
        return Transport.SendAsync(NetBrainRequest.Put("/V1/CMDB/Tenants").Body(body, TenantsJsonContext.Default.V8TenantRequest), cancellationToken);
    }

    /// <summary>Creates a domain in a tenant (<c>POST /V1/CMDB/Domains</c>, or <c>/V2</c> on R10 and R10.0a).</summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="domain">The domain, with its <see cref="NetBrainDomainDefinition.MaximumNodes"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The new domain's id.</returns>
    /// <remarks>
    /// The id is read from <c>domainId</c>, as the page's example answers it; its table names the field <c>tenantId</c>
    /// (docs/upstream-defects.md, NB-API-059).
    /// </remarks>
    public override Task<string> CreateDomainAsync(string tenantId, NetBrainDomainDefinition domain, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        ArgumentNullException.ThrowIfNull(domain);
        ArgumentException.ThrowIfNullOrWhiteSpace(domain.Name, nameof(domain));
        V8DomainRequest body = new(null, tenantId, domain.Name, domain.MaximumNodes, domain.Description);
        return SendMovedAsync(version => NetBrainRequest.Post("/" + version + "/CMDB/Domains").Body(body, TenantsJsonContext.Default.V8DomainRequest),
            TenantsJsonContext.Default.CreatedDomainEnvelope, static reply => reply.DomainId ?? string.Empty, cancellationToken);
    }

    /// <summary>Changes a domain's name, node count or description (<c>PUT /V1/CMDB/Domains</c>).</summary>
    /// <param name="tenantId">The id of the domain's tenant; the 8.x body does not carry it.</param>
    /// <param name="domainId">The domain's id.</param>
    /// <param name="domain">The domain as it is to be; the node count and description are left as they are when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>The domain is named <c>DomainId</c>, capitalized, as the page's table and examples write it (docs/upstream-defects.md, NB-API-059).</remarks>
    public override Task UpdateDomainAsync(string tenantId, string domainId, NetBrainDomainDefinition domain, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(domainId);
        ArgumentNullException.ThrowIfNull(domain);
        ArgumentException.ThrowIfNullOrWhiteSpace(domain.Name, nameof(domain));
        V8DomainRequest body = new(domainId, null, domain.Name, domain.MaximumNodes, domain.Description);
        return Transport.SendAsync(NetBrainRequest.Put("/V1/CMDB/Domains").Body(body, TenantsJsonContext.Default.V8DomainRequest), cancellationToken);
    }

    /// <summary>
    /// Answers the system's licence nodes and each tenant's and domain's share of them (License Node Information,
    /// <c>GET /V1/System/nodeinfo</c>, or <c>/V2</c> on R10 and R10.0a), documented from 8.02.
    /// </summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The licence nodes.</returns>
    /// <remarks>
    /// Sent to <c>/V1</c>, which 8.02 and 8.03 document and every example of the page calls, R10's included; a server
    /// that answers HTTP 404 there is asked once more on <c>/V2</c> (logged as event 1500). R10's page lists a tenant id
    /// and a domain id as path parameters, but its path has no place for them and no example sends them, so none are
    /// sent (docs/upstream-defects.md, NB-API-066). R10.1 and later answer a licence per module:
    /// <see cref="NetBrainR11TenantsClient.GetSystemLicenseAsync"/>.
    /// </remarks>
    public virtual Task<NetBrainLicenseNodes> GetSystemLicenseAsync(CancellationToken cancellationToken = default) =>
        SendMovedAsync(version => NetBrainRequest.Get("/" + version + "/System/nodeinfo"), TenantsJsonContext.Default.LicenseNodesEnvelope,
            static reply => new NetBrainLicenseNodes
            {
                TotalMaximumNodes = reply.TotalMaximumNodes,
                TotalFreeNodes = reply.TotalFreeNodes,
                TotalUsedNodes = reply.TotalUsedNodes,
                Tenants = reply.Tenants ?? [],
                Modules = reply.Module ?? [],
                NetworkTechnologies = reply.Tech ?? [],
                Extra = reply.Rest,
            }, cancellationToken);

    /// <summary>Sends a call on <c>/V1</c> and, on HTTP 404, once more on <c>/V2</c>, where R10 and R10.0a document it.</summary>
    private async Task<TResult> SendMovedAsync<TEnvelope, TResult>(Func<string, NetBrainRequest> request, JsonTypeInfo<TEnvelope> envelope, Func<TEnvelope, TResult> select, CancellationToken cancellationToken)
        where TEnvelope : NetBrainEnvelope
    {
        NetBrainApiException notServed;
        try
        {
            return await Transport.SendAsync(request("V1"), envelope, select, cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.HttpStatus == 404)
        {
            notServed = refusal;
        }
        NetBrainRequest moved = request("V2");
        NetBrainLog.TenantCallMoved(Transport.Logger, moved.Method.Method, notServed.Path ?? moved.Template, moved.Template);
        try
        {
            return await Transport.SendAsync(moved, envelope, select, cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.HttpStatus == 404)
        {
            // Neither path is served: the documented 8.x path's refusal is the one to report.
            ExceptionDispatchInfo.Throw(notServed);
            throw;
        }
    }
}
