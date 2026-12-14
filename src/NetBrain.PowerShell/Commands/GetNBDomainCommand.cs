// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the domains of a tenant, or of every tenant the user can reach.</para>
/// <para type="description">Pipe tenants from Get-NBTenant, or name one with -Tenant (name or id). -Name filters, wildcards allowed.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDomain")]
[OutputType(typeof(NetBrainDomain))]
public sealed class GetNBDomainCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The tenant, by name or id; every reachable tenant when left out.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("TenantId", "Id")]
    [ArgumentCompleter(typeof(NetBrainTenantCompleter))]
    public string? Tenant { get; set; }

    /// <summary><para type="description">The domain name; wildcards allowed.</para></summary>
    [Parameter]
    [SupportsWildcards]
    [ArgumentCompleter(typeof(NetBrainDomainCompleter))]
    public string? Name { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        WildcardPattern? pattern = Name is null ? null : new WildcardPattern(Name, WildcardOptions.IgnoreCase);
        _ = TryWriteEach(async ct =>
        {
            IReadOnlyList<NetBrainTenant> tenants = await Service.Tenants.ListAsync(ct).ConfigureAwait(false);
            IEnumerable<NetBrainTenant> chosen = Tenant is null ? tenants : tenants.Where(t =>
                string.Equals(t.Id, Tenant, StringComparison.OrdinalIgnoreCase) || string.Equals(t.Name, Tenant, StringComparison.OrdinalIgnoreCase));
            List<NetBrainDomain> domains = [];
            foreach (NetBrainTenant tenant in chosen) domains.AddRange(await Service.Tenants.ListDomainsAsync(tenant.Id, ct).ConfigureAwait(false));
            return (IReadOnlyList<NetBrainDomain>)domains;
        }, d => pattern?.IsMatch(d.Name) ?? true, Tenant);
    }
}
