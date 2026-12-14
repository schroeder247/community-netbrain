// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes a domain.</para>
/// <para type="description">Names the domain by name or id (with -Tenant when a name is in more than one tenant), or takes domains from Get-NBDomain through the pipeline. Asks for confirmation unless -Confirm:$false.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBDomain", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBDomainCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The domain, by name or id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("DomainId", "Id")]
    public string Domain { get; set; } = string.Empty;

    /// <summary><para type="description">The domain's tenant, by name or id; any tenant the user can reach when left out.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    [Alias("TenantId")]
    public string? Tenant { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Domain, "Delete domain")) return;
        string wanted = Domain;
        string? tenant = Tenant;
        NetBrainTenantsClient tenants = Service.Tenants;
        _ = TryRun(async ct =>
        {
            NetBrainDomain domain = await NetBrainTenantLookup.FindDomainAsync(tenants, tenant, wanted, ct).ConfigureAwait(false);
            await tenants.DeleteDomainAsync(domain.Id, ct).ConfigureAwait(false);
        }, wanted);
    }
}
