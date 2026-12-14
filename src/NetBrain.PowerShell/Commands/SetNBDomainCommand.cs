// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Sets the tenant and domain a connection works in.</para>
/// <para type="description">Takes a domain from Get-NBDomain through the pipeline, or a tenant and a domain by name or id. The choice holds for the connection's later sessions too.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBDomain", DefaultParameterSetName = "ByName", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Low)]
[Alias("Set-NBSessionDomain")]
[OutputType(typeof(void))]
public sealed class SetNBDomainCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">A domain from Get-NBDomain.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ParameterSetName = "ByObject")]
    public NetBrainDomain? InputObject { get; set; }

    /// <summary><para type="description">The tenant, by name or id.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "ByName")]
    [ArgumentCompleter(typeof(NetBrainTenantCompleter))]
    public string Tenant { get; set; } = string.Empty;

    /// <summary><para type="description">The domain, by name or id; the tenant alone when left out.</para></summary>
    [Parameter(ParameterSetName = "ByName")]
    [ArgumentCompleter(typeof(NetBrainDomainCompleter))]
    public string? Domain { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Server.Name, "Work in " + (InputObject is { } chosen ? "domain " + chosen.Name : "tenant " + Tenant + (Domain is null ? string.Empty : ", domain " + Domain)))) return;
        _ = TryRun(async ct =>
    {
        if (InputObject is { } domain)
        {
            await Server.Client.SetWorkingDomainAsync(domain.TenantId, domain.Id, ct).ConfigureAwait(false);
            return;
        }
        IReadOnlyList<NetBrainTenant> tenants = await Service.Tenants.ListAsync(ct).ConfigureAwait(false);
        NetBrainTenant tenant = tenants.FirstOrDefault(t => Matches(t.Id, t.Name, Tenant))
            ?? throw new NetBrainApiException(NetBrainApiErrorKind.NotFound, "No tenant is named '" + Tenant + "'; Get-NBTenant lists them.");
        string? domainId = null;
        if (Domain is not null)
        {
            IReadOnlyList<NetBrainDomain> domains = await Service.Tenants.ListDomainsAsync(tenant.Id, ct).ConfigureAwait(false);
            domainId = domains.FirstOrDefault(d => Matches(d.Id, d.Name, Domain))?.Id
                ?? throw new NetBrainApiException(NetBrainApiErrorKind.NotFound, "Tenant '" + tenant.Name + "' has no domain named '" + Domain + "'.");
        }
        await Server.Client.SetWorkingDomainAsync(tenant.Id, domainId, ct).ConfigureAwait(false);
    }, InputObject ?? (object)Tenant);
    }

    private static bool Matches(string id, string name, string wanted) =>
        string.Equals(id, wanted, StringComparison.OrdinalIgnoreCase) || string.Equals(name, wanted, StringComparison.OrdinalIgnoreCase);
}
