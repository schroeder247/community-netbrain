// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a domain in a tenant.</para>
/// <para type="description">Names the tenant by name or id, or takes tenants from Get-NBTenant through the pipeline. From R10.1 NetBrain requires a licence per module, drawn from the tenant's: -Module @{ Foundation = 50 }, or -License (Get-NBLicenseTemplate -Tenant answers one to fill in). Up to R10.0a, -MaximumNodes. Writes the new domain, with the id NetBrain gave it.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBDomain", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainDomain))]
public sealed class NewNBDomainCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The tenant, by name or id.</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true)]
    [Alias("TenantId", "Id")]
    public string Tenant { get; set; } = string.Empty;

    /// <summary><para type="description">The domain's name.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Alias("DomainName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">The licence amount per module, such as @{ Foundation = 50 } (R10.1 and later).</para></summary>
    [Parameter]
    public IDictionary? Module { get; set; }

    /// <summary><para type="description">The licence amount per network technology, such as @{ 'Cisco ACI' = 2 } (R10.1 and later).</para></summary>
    [Parameter]
    public IDictionary? NetworkTechnology { get; set; }

    /// <summary><para type="description">A whole licence; -Module and -NetworkTechnology change its amounts (R10.1 and later).</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainLicenseInfo))]
    public NetBrainLicenseInfo? License { get; set; }

    /// <summary><para type="description">The licence nodes the domain may use (7.1 to R10.0a).</para></summary>
    [Parameter]
    [ValidateRange(1, int.MaxValue)]
    public int? MaximumNodes { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Tenant, "Create domain " + Name)) return;
        NetBrainLicenseInfo? license = NetBrainLicenseParameters.Merge(License, Module, NetworkTechnology);
        NetBrainDomainDefinition domain = new() { Name = Name, Description = Description, License = license, MaximumNodes = MaximumNodes };
        string wanted = Tenant;
        NetBrainTenantsClient tenants = Service.Tenants;
        _ = TryWrite(async ct =>
        {
            NetBrainTenant tenant = await NetBrainTenantLookup.FindTenantAsync(tenants, wanted, ct).ConfigureAwait(false);
            string id = await tenants.CreateDomainAsync(tenant.Id, domain, ct).ConfigureAwait(false);
            return new NetBrainDomain { Id = id, Name = domain.Name, TenantId = tenant.Id, Description = domain.Description, LicenseInfo = license };
        }, Name);
    }
}
