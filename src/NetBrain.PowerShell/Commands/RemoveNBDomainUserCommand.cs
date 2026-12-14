// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Takes users' access to a domain away.</para>
/// <para type="description">Names the users, or takes them from Get-NBUser through the pipeline. The working domain (Set-NBDomain) unless -Domain names one.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBDomainUser", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class RemoveNBDomainUserCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The users, by name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string[] UserName { get; set; } = [];

    /// <summary><para type="description">The domain, by name or id; the working domain when left out.</para></summary>
    [Parameter]
    public string? Domain { get; set; }

    /// <summary><para type="description">The domain's tenant, by name or id, when a domain name is in more than one.</para></summary>
    [Parameter]
    public string? Tenant { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string names = string.Join(", ", UserName);
        if (!ShouldProcess(Domain ?? "the working domain", "Take access away from " + names)) return;
        string[] users = UserName;
        string? wanted = Domain;
        string? tenant = Tenant;
        NetBrainTenantsClient tenants = Service.Tenants;
        _ = TryRun(async ct =>
        {
            string? domainId = wanted is null ? null : (await NetBrainTenantLookup.FindDomainAsync(tenants, tenant, wanted, ct).ConfigureAwait(false)).Id;
            await tenants.RemoveDomainUsersAsync(domainId, users, ct).ConfigureAwait(false);
        }, names);
    }
}
