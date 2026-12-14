// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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
    public string Tenant { get; set; } = string.Empty;

    /// <summary><para type="description">The domain, by name or id; the tenant alone when left out.</para></summary>
    [Parameter(ParameterSetName = "ByName")]
    public string? Domain { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Server.Name, "Work in " + (InputObject is { } chosen ? "domain " + chosen.Name : "tenant " + Tenant + (Domain is null ? string.Empty : ", domain " + Domain)))) return;
        _ = TryRun(ct => InputObject is { } domain
            ? Server.Client.SetWorkingDomainIdAsync(domain.TenantId, domain.Id, ct)
            : Server.Client.SetWorkingDomainAsync(Tenant, Domain, ct), InputObject ?? (object)Tenant);
    }
}
