// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gives users access to a tenant.</para>
/// <para type="description">Names the users, or takes them from Get-NBUser through the pipeline; -TenantAdmin makes them the tenant's administrators. The working tenant (Set-NBDomain) unless -Tenant names one.</para>
/// </summary>
[Cmdlet(VerbsCommon.Add, "NBTenantUser", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class AddNBTenantUserCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The users, by name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string[] UserName { get; set; } = [];

    /// <summary><para type="description">The tenant, by name or id; the working tenant when left out.</para></summary>
    [Parameter]
    public string? Tenant { get; set; }

    /// <summary><para type="description">Makes the users the tenant's administrators; -TenantAdmin:$false makes them ordinary users.</para></summary>
    [Parameter]
    public SwitchParameter TenantAdmin { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string names = string.Join(", ", UserName);
        if (!ShouldProcess(Tenant ?? "the working tenant", "Give access to " + names)) return;
        bool? admin = MyInvocation.BoundParameters.ContainsKey(nameof(TenantAdmin)) ? TenantAdmin.IsPresent : null;
        NetBrainTenantUserAssignment[] users = [.. UserName.Select(u => new NetBrainTenantUserAssignment { UserName = u, IsTenantAdmin = admin })];
        string? wanted = Tenant;
        NetBrainTenantsClient tenants = Service.Tenants;
        _ = TryRun(async ct =>
        {
            string? tenantId = wanted is null ? null : (await NetBrainTenantLookup.FindTenantAsync(tenants, wanted, ct).ConfigureAwait(false)).Id;
            await tenants.AddUsersAsync(tenantId, users, ct).ConfigureAwait(false);
        }, names);
    }
}
