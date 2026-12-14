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
/// <para type="synopsis">Changes a domain's name, description or licence.</para>
/// <para type="description">Names the domain by name or id (with -Tenant when a name is in more than one tenant), or takes domains from Get-NBDomain through the pipeline. NetBrain replaces what it is sent, so what is not given is sent as the domain has it now: -Module and -NetworkTechnology change only the amounts they name. -MaximumNodes is the licence up to R10.0a. Set-NBDomain, by contrast, chooses the domain a connection works in.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBDomainProperty", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBDomainPropertyCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The domain, by name or id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("DomainId", "Id")]
    public string Domain { get; set; } = string.Empty;

    /// <summary><para type="description">The domain's tenant, by name or id; any tenant the user can reach when left out.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    [Alias("TenantId")]
    public string? Tenant { get; set; }

    /// <summary><para type="description">A new name.</para></summary>
    [Parameter]
    public string? NewName { get; set; }

    /// <summary><para type="description">A new description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">New licence amounts per module, such as @{ Foundation = 80 } (R10.1 and later).</para></summary>
    [Parameter]
    public IDictionary? Module { get; set; }

    /// <summary><para type="description">New licence amounts per network technology (R10.1 and later).</para></summary>
    [Parameter]
    public IDictionary? NetworkTechnology { get; set; }

    /// <summary><para type="description">A whole new licence (R10.1 and later); -Module and -NetworkTechnology change its amounts.</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainLicenseInfo))]
    public NetBrainLicenseInfo? License { get; set; }

    /// <summary><para type="description">A new count of licence nodes (7.1 to R10.0a).</para></summary>
    [Parameter]
    [ValidateRange(1, int.MaxValue)]
    public int? MaximumNodes { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Domain, "Change domain")) return;
        string wanted = Domain;
        string? tenant = Tenant;
        NetBrainTenantsClient tenants = Service.Tenants;
        _ = TryRun(async ct =>
        {
            NetBrainDomain current = await NetBrainTenantLookup.FindDomainAsync(tenants, tenant, wanted, ct).ConfigureAwait(false);
            NetBrainDomainDefinition changed = new()
            {
                Name = NewName ?? current.Name,
                Description = Description ?? current.Description,
                License = NetBrainLicenseParameters.Merge(License ?? current.LicenseInfo, Module, NetworkTechnology),
                MaximumNodes = MaximumNodes,
            };
            await tenants.UpdateDomainAsync(current.TenantId, current.Id, changed, ct).ConfigureAwait(false);
        }, wanted);
    }
}
