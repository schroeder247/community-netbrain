// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes a tenant and its domains.</para>
/// <para type="description">Names the tenant by name or id, or takes tenants from Get-NBTenant through the pipeline. Asks for confirmation unless -Confirm:$false.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBTenant", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBTenantCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The tenant, by name or id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("TenantId", "Id")]
    public string Tenant { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Tenant, "Delete tenant and its domains")) return;
        string wanted = Tenant;
        NetBrainTenantsClient tenants = Service.Tenants;
        _ = TryRun(async ct =>
        {
            NetBrainTenant tenant = await NetBrainTenantLookup.FindTenantAsync(tenants, wanted, ct).ConfigureAwait(false);
            await tenants.DeleteAsync(tenant.Id, ct).ConfigureAwait(false);
        }, wanted);
    }
}
