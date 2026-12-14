// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell;

/// <summary>Finds the tenant or domain a command names by name or id, as Get-NBTenant and Get-NBDomain list them.</summary>
internal static class NetBrainTenantLookup
{
    /// <summary>Answers the tenant numbered or named <paramref name="nameOrId"/>, the id matched first.</summary>
    public static async Task<NetBrainTenant> FindTenantAsync(NetBrainTenantsClient tenants, string nameOrId, CancellationToken cancellationToken) =>
        await tenants.FindAsync(nameOrId, cancellationToken).ConfigureAwait(false)
        ?? await tenants.FindByNameAsync(nameOrId, cancellationToken).ConfigureAwait(false)
        ?? throw new NetBrainNotFoundException("No tenant is named '" + nameOrId + "'; Get-NBTenant lists them.");

    /// <summary>
    /// Answers the domain named or numbered <paramref name="nameOrId"/>, in <paramref name="tenantNameOrId"/> or, when
    /// that is <see langword="null"/>, in any tenant the user can reach; a name more than one tenant uses is refused.
    /// </summary>
    public static async Task<NetBrainDomain> FindDomainAsync(NetBrainTenantsClient tenants, string? tenantNameOrId, string nameOrId, CancellationToken cancellationToken)
    {
        if (tenantNameOrId is not null)
        {
            NetBrainTenantClient tenant = tenants[(await FindTenantAsync(tenants, tenantNameOrId, cancellationToken).ConfigureAwait(false)).Id];
            IReadOnlyList<NetBrainDomain> own = await tenant.GetDomainsAsync(cancellationToken).ConfigureAwait(false);
            return own.FirstOrDefault(d => Matches(d.Id, nameOrId)) ?? own.FirstOrDefault(d => Matches(d.Name, nameOrId))
                ?? throw new NetBrainNotFoundException("Tenant '" + tenantNameOrId + "' has no domain named '" + nameOrId + "'; Get-NBDomain lists them.");
        }
        // No tenant named: every tenant's domains, a name more than one tenant uses refused.
        IReadOnlyList<NetBrainTenant> chosen = await tenants.GetAllAsync(cancellationToken).ConfigureAwait(false);
        List<NetBrainDomain> domains = [];
        foreach (NetBrainTenant tenant in chosen) domains.AddRange(await tenants.GetDomainsAsync(tenant.Id, cancellationToken).ConfigureAwait(false));
        if (domains.FirstOrDefault(d => Matches(d.Id, nameOrId)) is { } byId) return byId;
        List<NetBrainDomain> named = domains.FindAll(d => Matches(d.Name, nameOrId));
        return named.Count switch
        {
            1 => named[0],
            0 => throw new NetBrainNotFoundException("No tenant has a domain named '" + nameOrId + "'; Get-NBDomain lists them."),
            _ => throw new ArgumentException(named.Count + " tenants have a domain named '" + nameOrId + "'; name the tenant with -Tenant, or the domain by id."),
        };
    }

    private static bool Matches(string value, string wanted) => string.Equals(value, wanted, StringComparison.OrdinalIgnoreCase);
}
