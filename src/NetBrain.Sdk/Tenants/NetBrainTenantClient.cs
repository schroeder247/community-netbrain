// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Tenants;

/// <summary>
/// One tenant, named by its id: what <see cref="NetBrainTenantsClient"/>'s indexer answers, without a call (ADR 0009 §6).
/// Each method is the tenants client's method for this tenant, so the 8.x family's client
/// (<see cref="NetBrainV8TenantsClient"/>) sends its own bodies here too.
/// </summary>
/// <example>
/// <code>
/// NetBrainTenantClient lab = netbrain.Tenants[tenantId];
/// IReadOnlyList&lt;NetBrainDomain&gt; domains = await lab.GetDomainsAsync();
/// await lab.AddUsersAsync([new NetBrainTenantUserAssignment { UserName = "jdoe" }]);
/// </code>
/// </example>
public class NetBrainTenantClient
{
    private readonly NetBrainTenantsClient? _tenants;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainTenantClient()
    {
        TenantId = string.Empty;
    }

    internal NetBrainTenantClient(NetBrainTenantsClient tenants, string tenantId)
    {
        _tenants = tenants;
        TenantId = tenantId;
    }

    /// <summary>Gets the tenant's id.</summary>
    public virtual string TenantId { get; }

    private NetBrainTenantsClient Tenants =>
        _tenants ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Answers the tenant, from the tenants the user can reach.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tenant.</returns>
    /// <exception cref="NetBrainNotFoundException">The user can reach no tenant with this id.</exception>
    public virtual Task<NetBrainTenant> GetAsync(CancellationToken cancellationToken = default) => Tenants.GetAsync(TenantId, cancellationToken);

    /// <summary>Answers the tenant, from the tenants the user can reach, or <see langword="null"/> when there is none with this id.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tenant, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainTenant?> FindAsync(CancellationToken cancellationToken = default) => Tenants.FindAsync(TenantId, cancellationToken);

    /// <summary>Answers the tenant's domains the user can reach.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The domains.</returns>
    public virtual Task<IReadOnlyList<NetBrainDomain>> GetDomainsAsync(CancellationToken cancellationToken = default) =>
        Tenants.GetDomainsAsync(TenantId, cancellationToken);

    /// <summary>Answers this tenant's domain named <paramref name="name"/>.</summary>
    /// <param name="name">The domain's name, in any case.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The domain.</returns>
    /// <exception cref="NetBrainNotFoundException">The tenant has no domain of that name.</exception>
    public virtual Task<NetBrainDomain> GetDomainByNameAsync(string name, CancellationToken cancellationToken = default) =>
        Tenants.GetDomainByNameAsync(TenantId, name, cancellationToken);

    /// <summary>Answers this tenant's domain named <paramref name="name"/>, or <see langword="null"/> when there is none.</summary>
    /// <param name="name">The domain's name, in any case.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The domain, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainDomain?> FindDomainByNameAsync(string name, CancellationToken cancellationToken = default) =>
        Tenants.FindDomainByNameAsync(TenantId, name, cancellationToken);

    /// <summary>Changes the tenant, as <see cref="NetBrainTenantsClient.UpdateAsync"/> does: NetBrain sets what it is sent.</summary>
    /// <param name="tenant">The tenant as it is to be.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has changed it.</returns>
    public virtual Task UpdateAsync(NetBrainTenantDefinition tenant, CancellationToken cancellationToken = default) =>
        Tenants.UpdateAsync(TenantId, tenant, cancellationToken);

    /// <summary>Deletes the tenant and its domains.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteAsync(CancellationToken cancellationToken = default) => Tenants.DeleteAsync(TenantId, cancellationToken);

    /// <summary>Gives users access to the tenant.</summary>
    /// <param name="users">The users, and whether each administers the tenant.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has given it.</returns>
    public virtual Task AddUsersAsync(IReadOnlyList<NetBrainTenantUserAssignment> users, CancellationToken cancellationToken = default) =>
        Tenants.AddUsersAsync(TenantId, users, cancellationToken);

    /// <summary>Creates a domain in the tenant.</summary>
    /// <param name="domain">The domain, with its licence (or, in the 8.x family, its node count).</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The new domain's id.</returns>
    public virtual Task<string> CreateDomainAsync(NetBrainDomainDefinition domain, CancellationToken cancellationToken = default) =>
        Tenants.CreateDomainAsync(TenantId, domain, cancellationToken);

    /// <summary>Changes one of the tenant's domains, as <see cref="NetBrainTenantsClient.UpdateDomainAsync"/> does.</summary>
    /// <param name="domainId">The domain's id.</param>
    /// <param name="domain">The domain as it is to be.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has changed it.</returns>
    public virtual Task UpdateDomainAsync(string domainId, NetBrainDomainDefinition domain, CancellationToken cancellationToken = default) =>
        Tenants.UpdateDomainAsync(TenantId, domainId, domain, cancellationToken);

    /// <summary>Answers the tenant's id.</summary>
    /// <returns>The id.</returns>
    public override string ToString() => TenantId;
}
