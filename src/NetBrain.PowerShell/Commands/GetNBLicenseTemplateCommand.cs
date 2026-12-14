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
/// <para type="synopsis">Gets the licence a new tenant, or a new domain of a tenant, can be given (R10.1 and later).</para>
/// <para type="description">Every module and network technology with an amount of 0. Without -Tenant, the template for a new tenant; with it (by name or id, or tenants from Get-NBTenant through the pipeline), the template for a new domain of that tenant. Pass it to New-NBTenant or New-NBDomain with -License, and set amounts with -Module and -NetworkTechnology.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBLicenseTemplate")]
[OutputType(typeof(NetBrainLicenseInfo))]
public sealed class GetNBLicenseTemplateCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The tenant whose new domains the template is for, by name or id.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("TenantId", "Id")]
    public string? Tenant { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR11Service>("Get-NBLicenseTemplate") is not { } r11) return;
        NetBrainR11TenantsClient tenants = r11.Tenants;
        string? wanted = Tenant;
        _ = TryWrite(async ct => wanted is null
            ? await tenants.GetLicenseTemplateAsync(ct).ConfigureAwait(false)
            : await tenants.GetDomainLicenseTemplateAsync((await NetBrainTenantLookup.FindTenantAsync(tenants, wanted, ct).ConfigureAwait(false)).Id, ct).ConfigureAwait(false),
            wanted);
    }
}
