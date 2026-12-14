// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell;

/// <summary>Finds the tenant or domain a command names by name or id, as Get-NBTenant and Get-NBDomain list them.</summary>
internal static class NetBrainTenantLookup
{
    /// <summary>Answers the tenant named or numbered <paramref name="nameOrId"/>.</summary>
    public static async Task<NetBrainTenant> FindTenantAsync(NetBrainTenantsClient tenants, string nameOrId, CancellationToken cancellationToken)
    {
        IReadOnlyList<NetBrainTenant> all = await tenants.ListAsync(cancellationToken).ConfigureAwait(false);
        return all.FirstOrDefault(t => Matches(t.Id, nameOrId)) ?? all.FirstOrDefault(t => Matches(t.Name, nameOrId))
            ?? throw new NetBrainApiException(NetBrainApiErrorKind.NotFound, "No tenant is named '" + nameOrId + "'; Get-NBTenant lists them.");
    }

    /// <summary>
    /// Answers the domain named or numbered <paramref name="nameOrId"/>, in <paramref name="tenantNameOrId"/> or, when
    /// that is <see langword="null"/>, in any tenant the user can reach; a name more than one tenant uses is refused.
    /// </summary>
    public static async Task<NetBrainDomain> FindDomainAsync(NetBrainTenantsClient tenants, string? tenantNameOrId, string nameOrId, CancellationToken cancellationToken)
    {
        IReadOnlyList<NetBrainTenant> chosen = tenantNameOrId is null
            ? await tenants.ListAsync(cancellationToken).ConfigureAwait(false)
            : [await FindTenantAsync(tenants, tenantNameOrId, cancellationToken).ConfigureAwait(false)];
        List<NetBrainDomain> domains = [];
        foreach (NetBrainTenant tenant in chosen) domains.AddRange(await tenants.ListDomainsAsync(tenant.Id, cancellationToken).ConfigureAwait(false));
        if (domains.FirstOrDefault(d => Matches(d.Id, nameOrId)) is { } byId) return byId;
        List<NetBrainDomain> named = domains.FindAll(d => Matches(d.Name, nameOrId));
        return named.Count switch
        {
            1 => named[0],
            0 => throw new NetBrainApiException(NetBrainApiErrorKind.NotFound, (tenantNameOrId is null ? "No tenant has a domain" : "Tenant '" + tenantNameOrId + "' has no domain")
                + " named '" + nameOrId + "'; Get-NBDomain lists them."),
            _ => throw new ArgumentException(named.Count + " tenants have a domain named '" + nameOrId + "'; name the tenant with -Tenant, or the domain by id."),
        };
    }

    private static bool Matches(string value, string wanted) => string.Equals(value, wanted, StringComparison.OrdinalIgnoreCase);
}
