// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets what domains use of their licences: nodes per module and network technology, and seats (R12 and later).</para>
/// <para type="description">Every domain the user can reach, or those of -Tenant, or -Domain alone (each by name or id); takes domains from Get-NBDomain through the pipeline.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDomainLicenseUsage")]
[OutputType(typeof(NetBrainDomainLicenseUsage))]
public sealed class GetNBDomainLicenseUsageCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">Only this tenant's domains, by name or id.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    [Alias("TenantId")]
    public string? Tenant { get; set; }

    /// <summary><para type="description">Only this domain, by name or id.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("DomainId", "Id")]
    public string? Domain { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Get-NBDomainLicenseUsage") is not { } r12) return;
        NetBrainR12TenantsClient tenants = r12.Tenants;
        string? tenant = Tenant;
        string? domain = Domain;
        _ = TryWriteEach(async ct =>
        {
            if (domain is not null)
            {
                NetBrainDomain found = await NetBrainTenantLookup.FindDomainAsync(tenants, tenant, domain, ct).ConfigureAwait(false);
                return await tenants.GetDomainLicenseUsageAsync(found.TenantId, found.Id, ct).ConfigureAwait(false);
            }
            string? tenantId = tenant is null ? null : (await NetBrainTenantLookup.FindTenantAsync(tenants, tenant, ct).ConfigureAwait(false)).Id;
            return await tenants.GetDomainLicenseUsageAsync(tenantId, null, ct).ConfigureAwait(false);
        }, target: domain ?? tenant);
    }
}
