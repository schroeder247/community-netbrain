// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gives users access to a domain, with their roles there.</para>
/// <para type="description">Names the users, or takes them from Get-NBUser through the pipeline. -Role takes DomainAdmin, DomainUser, PowerUser, Engineer, Guest, NetworkChangeCreator and NetworkChangeExecutor. The working domain (Set-NBDomain) unless -Domain names one.</para>
/// </summary>
[Cmdlet(VerbsCommon.Add, "NBDomainUser", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class AddNBDomainUserCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The users, by name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string[] UserName { get; set; } = [];

    /// <summary><para type="description">The roles the users hold in the domain.</para></summary>
    [Parameter]
    public NetBrainDomainRole[]? Role { get; set; }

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
        if (!ShouldProcess(Domain ?? "the working domain", "Give access to " + names)) return;
        NetBrainDomainUserAssignment[] users = [.. UserName.Select(u => new NetBrainDomainUserAssignment { UserName = u, Roles = Role })];
        string? wanted = Domain;
        string? tenant = Tenant;
        NetBrainTenantsClient tenants = Service.Tenants;
        _ = TryRun(async ct =>
        {
            string? domainId = wanted is null ? null : (await NetBrainTenantLookup.FindDomainAsync(tenants, tenant, wanted, ct).ConfigureAwait(false)).Id;
            await tenants.AddDomainUsersAsync(domainId, users, ct).ConfigureAwait(false);
        }, names);
    }
}
