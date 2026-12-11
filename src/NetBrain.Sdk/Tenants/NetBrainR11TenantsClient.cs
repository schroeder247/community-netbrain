// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Tenants;

/// <summary>
/// The tenant and domain calls from R10.1: the core's, with the licence templates new tenants and domains are filled in
/// from, the system's licence, and the sharing of automation resources between tenants.
/// </summary>
public class NetBrainR11TenantsClient : NetBrainTenantsClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR11TenantsClient()
    {
    }

    internal NetBrainR11TenantsClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <summary>
    /// Answers the licence a new tenant can be given, every module and network technology with an amount of 0, to fill in
    /// and pass as <see cref="NetBrainTenantDefinition.License"/> (<c>GET /V3/CMDB/Tenants/LicenseTemplate</c>).
    /// </summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The template.</returns>
    public virtual Task<NetBrainLicenseInfo> GetLicenseTemplateAsync(CancellationToken cancellationToken = default) =>
        GetLicenseAsync(NetBrainRequest.Get("/V3/CMDB/Tenants/LicenseTemplate"), cancellationToken);

    /// <summary>
    /// Answers the licence a new domain of a tenant can be given, to fill in and pass as
    /// <see cref="NetBrainDomainDefinition.License"/> (<c>GET /V3/CMDB/Domains/LicenseTemplate/{tenantId}</c>).
    /// </summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The template.</returns>
    public virtual Task<NetBrainLicenseInfo> GetDomainLicenseTemplateAsync(string tenantId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        return GetLicenseAsync(NetBrainRequest.Get("/V3/CMDB/Domains/LicenseTemplate/{tenantId}").Route("tenantId", tenantId), cancellationToken);
    }

    /// <summary>
    /// Answers the system's licence, module by module and technology by technology, with each one's most and remaining
    /// amount and its status (License Node Information, <c>GET /V3/System/nodeinfo</c>).
    /// </summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The licence.</returns>
    /// <remarks>
    /// The 8.x family's License Node Information has another shape in each of its releases and stays reachable through
    /// <see cref="Services.NetBrainService.SendAsync"/> (docs/upstream-defects.md, NB-API-066).
    /// </remarks>
    public virtual Task<NetBrainLicenseInfo> GetSystemLicenseAsync(CancellationToken cancellationToken = default) =>
        GetLicenseAsync(NetBrainRequest.Get("/V3/System/nodeinfo"), cancellationToken);

    /// <summary>
    /// Shares automation resources of the working tenant with other tenants, by exporting and importing them
    /// (<c>POST /V1/CMDB/Tenants/AutomationResources</c>).
    /// </summary>
    /// <param name="resources">The resources.</param>
    /// <param name="tenants">The target tenants, by name: NetBrain's page leaves the form open, and its reply names tenants by name (docs/upstream-defects.md, NB-API-064).</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>How each resource went in each tenant.</returns>
    public virtual Task<IReadOnlyList<NetBrainSharedAutomationResource>> ShareAutomationResourcesAsync(IReadOnlyList<NetBrainAutomationResource> resources, IReadOnlyList<string>? tenants = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(resources);
        if (resources.Count == 0) throw new ArgumentException("Name at least one resource.", nameof(resources));
        foreach (NetBrainAutomationResource resource in resources)
        {
            if (resource is null || string.IsNullOrWhiteSpace(resource.Type) || string.IsNullOrWhiteSpace(resource.SourcePath))
                throw new ArgumentException("Every resource needs a type and a source path.", nameof(resources));
        }
        ShareResourcesRequest body = new(resources, tenants);
        return Transport.SendAsync(NetBrainRequest.Post("/V1/CMDB/Tenants/AutomationResources").Body(body, TenantsJsonContext.Default.ShareResourcesRequest),
            TenantsJsonContext.Default.SharedResourcesEnvelope, static reply => (IReadOnlyList<NetBrainSharedAutomationResource>)(reply.Resources ?? []), cancellationToken);
    }

    /// <summary>
    /// Sends a call whose reply NetBrain's example gives with status code 0 or 790200 and reads it as
    /// <typeparamref name="TEnvelope"/>; any other status code is a refusal (docs/upstream-defects.md, NB-API-063).
    /// </summary>
    private protected async Task<TEnvelope> SendLenientAsync<TEnvelope>(NetBrainRequest request, JsonTypeInfo<TEnvelope> envelope, CancellationToken cancellationToken)
        where TEnvelope : NetBrainEnvelope
    {
        JsonElement reply = await Transport.SendRawAsync(request, cancellationToken).ConfigureAwait(false);
        return reply.Deserialize(envelope) ?? throw new InvalidDataException("NetBrain answered " + request.Method.Method + " " + request.Template + " with an empty body.");
    }

    private async Task<NetBrainLicenseInfo> GetLicenseAsync(NetBrainRequest request, CancellationToken cancellationToken) =>
        (await SendLenientAsync(request, TenantsJsonContext.Default.LicenseInfoEnvelope, cancellationToken).ConfigureAwait(false)).LicenseInfo ?? new NetBrainLicenseInfo();
}
