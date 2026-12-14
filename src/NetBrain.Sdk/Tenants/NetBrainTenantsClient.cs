// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Tenants;

/// <summary>
/// Reads and manages tenants and domains and who can reach them (Tenants and Domains Management). Tenants and domains
/// are created and changed in the body R10.1 introduced, on <c>/V3</c>; the 8.x family's client
/// (<see cref="NetBrainV8TenantsClient"/>) sends the earlier one. Everything else is the same in every family.
/// </summary>
public class NetBrainTenantsClient
{
    private const string TenantsPath = "/V1/CMDB/Tenants";
    private const string DomainsPath = "/V1/CMDB/Domains";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainTenantsClient()
    {
    }

    internal NetBrainTenantsClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Gets a handle on the tenant whose id is <paramref name="tenantId"/>; no call is made until one of its methods is.</summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <returns>The handle.</returns>
    public virtual NetBrainTenantClient this[string tenantId]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
            return new NetBrainTenantClient(this, tenantId);
        }
    }

    /// <summary>Answers the tenants the user can reach.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tenants.</returns>
    public virtual Task<IReadOnlyList<NetBrainTenant>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get(TenantsPath), NetBrainJsonContext.Default.TenantsEnvelope,
            static reply => (IReadOnlyList<NetBrainTenant>)(reply.Tenants ?? []), cancellationToken);

    /// <summary>Answers the tenant whose id is <paramref name="tenantId"/>, from the tenants the user can reach (NetBrain reads no tenant by id).</summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tenant.</returns>
    /// <exception cref="NetBrainNotFoundException">The user can reach no tenant with that id.</exception>
    public virtual async Task<NetBrainTenant> GetAsync(string tenantId, CancellationToken cancellationToken = default) =>
        await FindAsync(tenantId, cancellationToken).ConfigureAwait(false)
        ?? throw new NetBrainNotFoundException("NetBrain lists no tenant with id '" + tenantId + "' that this user can reach.");

    /// <summary>
    /// Answers the tenant whose id is <paramref name="tenantId"/>, from the tenants the user can reach, or
    /// <see langword="null"/> when there is none (NetBrain reads no tenant by id).
    /// </summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tenant, or <see langword="null"/>.</returns>
    public virtual async Task<NetBrainTenant?> FindAsync(string tenantId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        IReadOnlyList<NetBrainTenant> tenants = await GetAllAsync(cancellationToken).ConfigureAwait(false);
        return tenants.FirstOrDefault(t => string.Equals(t.Id, tenantId, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Answers the tenant named <paramref name="name"/>, from the tenants the user can reach.</summary>
    /// <param name="name">The tenant's name, in any case.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tenant.</returns>
    /// <exception cref="NetBrainNotFoundException">The user can reach no tenant of that name.</exception>
    public virtual async Task<NetBrainTenant> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        await FindByNameAsync(name, cancellationToken).ConfigureAwait(false)
        ?? throw new NetBrainNotFoundException("NetBrain lists no tenant named '" + name + "' that this user can reach.");

    /// <summary>
    /// Answers the tenant named <paramref name="name"/>, from the tenants the user can reach, or <see langword="null"/>
    /// when there is none.
    /// </summary>
    /// <param name="name">The tenant's name, in any case.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tenant, or <see langword="null"/>.</returns>
    public virtual async Task<NetBrainTenant?> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        IReadOnlyList<NetBrainTenant> tenants = await GetAllAsync(cancellationToken).ConfigureAwait(false);
        return tenants.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Answers the domain named <paramref name="name"/> in a tenant the user can reach.</summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="name">The domain's name, in any case.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The domain.</returns>
    /// <exception cref="NetBrainNotFoundException">The tenant has no domain of that name.</exception>
    public virtual async Task<NetBrainDomain> GetDomainByNameAsync(string tenantId, string name, CancellationToken cancellationToken = default) =>
        await FindDomainByNameAsync(tenantId, name, cancellationToken).ConfigureAwait(false)
        ?? throw new NetBrainNotFoundException("NetBrain lists no domain named '" + name + "' in tenant '" + tenantId + "'.");

    /// <summary>
    /// Answers the domain named <paramref name="name"/> in a tenant the user can reach, or <see langword="null"/> when
    /// there is none.
    /// </summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="name">The domain's name, in any case.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The domain, or <see langword="null"/>.</returns>
    public virtual async Task<NetBrainDomain?> FindDomainByNameAsync(string tenantId, string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        IReadOnlyList<NetBrainDomain> domains = await GetDomainsAsync(tenantId, cancellationToken).ConfigureAwait(false);
        return domains.FirstOrDefault(d => string.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Answers the domains of a tenant the user can reach.</summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The domains.</returns>
    public virtual Task<IReadOnlyList<NetBrainDomain>> GetDomainsAsync(string tenantId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        return Transport.SendAsync(NetBrainRequest.Get(DomainsPath).Query("tenantId", tenantId), NetBrainJsonContext.Default.DomainsEnvelope,
            static reply => (IReadOnlyList<NetBrainDomain>)(reply.Domains ?? []), cancellationToken);
    }

    /// <summary>Creates a tenant (<c>POST /V3/CMDB/Tenants</c>).</summary>
    /// <param name="tenant">The tenant, with its <see cref="NetBrainTenantDefinition.License"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The new tenant's id.</returns>
    /// <exception cref="ArgumentException">The tenant has no licence, which NetBrain requires.</exception>
    public virtual Task<string> CreateAsync(NetBrainTenantDefinition tenant, CancellationToken cancellationToken = default)
    {
        RequireLicense(tenant?.Name, tenant?.License, nameof(tenant));
        TenantRequest body = new(null, tenant!.Name, tenant.Description, LicenseRequest.From(tenant.License), AdvancedOptionsRequest.From(tenant.DatabaseOptions));
        return Transport.SendAsync(NetBrainRequest.Post("/V3/CMDB/Tenants").Body(body, TenantsJsonContext.Default.TenantRequest),
            TenantsJsonContext.Default.CreatedTenantEnvelope, static reply => reply.TenantId ?? string.Empty, cancellationToken);
    }

    /// <summary>
    /// Changes a tenant (<c>PUT /V3/CMDB/Tenants</c>). NetBrain sets the name, description and licence to what it is sent,
    /// so <paramref name="tenant"/> carries them whole: read the tenant first (<see cref="GetAllAsync"/>) to keep what
    /// does not change.
    /// </summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="tenant">The tenant as it is to be.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="ArgumentException">The tenant has no licence, which NetBrain requires.</exception>
    public virtual Task UpdateAsync(string tenantId, NetBrainTenantDefinition tenant, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        RequireLicense(tenant?.Name, tenant?.License, nameof(tenant));
        TenantRequest body = new(tenantId, tenant!.Name, tenant.Description, LicenseRequest.From(tenant.License), AdvancedOptionsRequest.From(tenant.DatabaseOptions));
        return Transport.SendAsync(NetBrainRequest.Put("/V3/CMDB/Tenants").Body(body, TenantsJsonContext.Default.TenantRequest), cancellationToken);
    }

    /// <summary>Deletes a tenant and its domains.</summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>NetBrain's cURL example sends GET; the page documents DELETE, which this sends.</remarks>
    public virtual Task DeleteAsync(string tenantId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        return Transport.SendAsync(NetBrainRequest.Delete(TenantsPath + "/{tenantId}").Route("tenantId", tenantId), cancellationToken);
    }

    /// <summary>Gives users access to a tenant (<c>POST /V1/CMDB/Tenants/Users</c>).</summary>
    /// <param name="tenantId">The tenant's id; the working tenant when <see langword="null"/>.</param>
    /// <param name="users">The users, and whether each administers the tenant.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// Each user is sent as <c>userName</c>, as the page's table and its error messages name it; its examples write
    /// <c>username</c> and the administrator flag as a string (docs/upstream-defects.md, NB-API-060). The flag is sent
    /// as a JSON Boolean, as the table types it.
    /// </remarks>
    public virtual Task AddUsersAsync(string? tenantId, IReadOnlyList<NetBrainTenantUserAssignment> users, CancellationToken cancellationToken = default)
    {
        RequireUsers(users, static u => u?.UserName);
        TenantUsersRequest body = new(tenantId, [.. users.Select(static u => new TenantUserRequest(u.UserName, u.IsTenantAdmin))]);
        return Transport.SendAsync(NetBrainRequest.Post(TenantsPath + "/Users").Body(body, TenantsJsonContext.Default.TenantUsersRequest), cancellationToken);
    }

    /// <summary>Creates a domain in a tenant (<c>POST /V3/CMDB/Domains</c>).</summary>
    /// <param name="tenantId">The tenant's id.</param>
    /// <param name="domain">The domain, with its <see cref="NetBrainDomainDefinition.License"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The new domain's id.</returns>
    /// <exception cref="ArgumentException">The domain has no licence, which NetBrain requires.</exception>
    public virtual Task<string> CreateDomainAsync(string tenantId, NetBrainDomainDefinition domain, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        RequireLicense(domain?.Name, domain?.License, nameof(domain));
        DomainRequest body = new(tenantId, null, domain!.Name, domain.Description, LicenseRequest.From(domain.License));
        return Transport.SendAsync(NetBrainRequest.Post("/V3/CMDB/Domains").Body(body, TenantsJsonContext.Default.DomainRequest),
            TenantsJsonContext.Default.CreatedDomainEnvelope, static reply => reply.DomainId ?? string.Empty, cancellationToken);
    }

    /// <summary>
    /// Changes a domain (<c>PUT /V3/CMDB/Domains</c>). NetBrain sets the name, description and licence to what it is sent,
    /// so <paramref name="domain"/> carries them whole: read the domain first (<see cref="GetDomainsAsync"/>).
    /// </summary>
    /// <param name="tenantId">The id of the domain's tenant.</param>
    /// <param name="domainId">The domain's id.</param>
    /// <param name="domain">The domain as it is to be.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="ArgumentException">The domain has no licence, which NetBrain requires.</exception>
    public virtual Task UpdateDomainAsync(string tenantId, string domainId, NetBrainDomainDefinition domain, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        ArgumentException.ThrowIfNullOrWhiteSpace(domainId);
        RequireLicense(domain?.Name, domain?.License, nameof(domain));
        DomainRequest body = new(tenantId, domainId, domain!.Name, domain.Description, LicenseRequest.From(domain.License));
        return Transport.SendAsync(NetBrainRequest.Put("/V3/CMDB/Domains").Body(body, TenantsJsonContext.Default.DomainRequest), cancellationToken);
    }

    /// <summary>Deletes a domain.</summary>
    /// <param name="domainId">The domain's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task DeleteDomainAsync(string domainId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(domainId);
        return Transport.SendAsync(NetBrainRequest.Delete(DomainsPath + "/{domainId}").Route("domainId", domainId), cancellationToken);
    }

    /// <summary>Gives users access to a domain, with their roles there (<c>POST /V1/CMDB/Domains/Users</c>).</summary>
    /// <param name="domainId">The domain's id; the working domain when <see langword="null"/>.</param>
    /// <param name="users">The users and their roles.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task AddDomainUsersAsync(string? domainId, IReadOnlyList<NetBrainDomainUserAssignment> users, CancellationToken cancellationToken = default)
    {
        RequireUsers(users, static u => u?.UserName);
        DomainUsersRequest body = new(domainId, [.. users.Select(static u => new DomainUserRequest(u.UserName, u.Roles))]);
        return Transport.SendAsync(NetBrainRequest.Post(DomainsPath + "/Users").Body(body, TenantsJsonContext.Default.DomainUsersRequest), cancellationToken);
    }

    /// <summary>Takes users' access to a domain away (<c>PUT /V1/CMDB/Domains/Users</c>).</summary>
    /// <param name="domainId">The domain's id; the working domain when <see langword="null"/>.</param>
    /// <param name="userNames">The users, by name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// The users are sent as a list of names, as the page's examples send them; its table calls the list one of objects
    /// and names no field of them (docs/upstream-defects.md, NB-API-061).
    /// </remarks>
    public virtual Task RemoveDomainUsersAsync(string? domainId, IReadOnlyList<string> userNames, CancellationToken cancellationToken = default)
    {
        RequireUsers(userNames, static u => u);
        DomainUserNamesRequest body = new(domainId, userNames);
        return Transport.SendAsync(NetBrainRequest.Put(DomainsPath + "/Users").Body(body, TenantsJsonContext.Default.DomainUserNamesRequest), cancellationToken);
    }

    private static void RequireLicense(string? name, NetBrainLicenseInfo? license, string parameter)
    {
        if (name is null) throw new ArgumentNullException(parameter);
        ArgumentException.ThrowIfNullOrWhiteSpace(name, parameter);
        if (license is null)
        {
            throw new ArgumentException("NetBrain requires a licence per module from R10.1 (License); the 8.x family's node count (MaximumNodes) is not read here.", parameter);
        }
    }

    private static void RequireUsers<T>(IReadOnlyList<T> users, Func<T, string?> name)
    {
        ArgumentNullException.ThrowIfNull(users);
        if (users.Count == 0) throw new ArgumentException("Name at least one user.", nameof(users));
        foreach (T user in users)
        {
            if (string.IsNullOrWhiteSpace(name(user))) throw new ArgumentException("Every user needs a name.", nameof(users));
        }
    }
}
