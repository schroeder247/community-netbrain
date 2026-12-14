// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Net;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a tenant.</para>
/// <para type="description">From R10.1 NetBrain requires a licence per module: -Module @{ Foundation = 100 }, with -NetworkTechnology @{ 'Cisco ACI' = 5 } where needed, or a whole licence with -License (Get-NBLicenseTemplate answers one to fill in). Up to R10.0a it requires a node count instead, -MaximumNodes. Writes the new tenant, with the id NetBrain gave it.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBTenant", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainTenant))]
public sealed class NewNBTenantCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The tenant's name: 2 to 20 characters.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Alias("TenantName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">The licence amount per module, such as @{ Foundation = 100; 'Change Management' = 10 } (R10.1 and later).</para></summary>
    [Parameter]
    public IDictionary? Module { get; set; }

    /// <summary><para type="description">The licence amount per network technology, such as @{ 'Cisco ACI' = 5; vCenter = 2 } (R10.1 and later).</para></summary>
    [Parameter]
    public IDictionary? NetworkTechnology { get; set; }

    /// <summary><para type="description">A whole licence, such as one from Get-NBLicenseTemplate; -Module and -NetworkTechnology change its amounts (R10.1 and later).</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainLicenseInfo))]
    public NetBrainLicenseInfo? License { get; set; }

    /// <summary><para type="description">The licence nodes the tenant may use (7.1 to R10.0a).</para></summary>
    [Parameter]
    [ValidateRange(1, int.MaxValue)]
    public int? MaximumNodes { get; set; }

    /// <summary><para type="description">The MongoDB servers of the tenant's own data database, when not the system's (R10.1 and later).</para></summary>
    [Parameter]
    public string[]? TenantDataServer { get; set; }

    /// <summary><para type="description">The replica set of the tenant's data database.</para></summary>
    [Parameter]
    public string? TenantDataReplicaSet { get; set; }

    /// <summary><para type="description">The MongoDB user and password of the tenant's data database.</para></summary>
    [Parameter]
    [Credential]
    public PSCredential? TenantDataCredential { get; set; }

    /// <summary><para type="description">The MongoDB servers of the tenant's own live data database (R10.1 and later).</para></summary>
    [Parameter]
    public string[]? LiveDataServer { get; set; }

    /// <summary><para type="description">The replica set of the tenant's live data database.</para></summary>
    [Parameter]
    public string? LiveDataReplicaSet { get; set; }

    /// <summary><para type="description">The MongoDB user and password of the tenant's live data database.</para></summary>
    [Parameter]
    [Credential]
    public PSCredential? LiveDataCredential { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Create tenant")) return;
        NetBrainLicenseInfo? license = NetBrainLicenseParameters.Merge(License, Module, NetworkTechnology);
        NetBrainTenantDatabaseOptions? databases = TenantDataServer is null && TenantDataCredential is null && LiveDataServer is null && LiveDataCredential is null ? null : new()
        {
            TenantData = Database(TenantDataServer, TenantDataReplicaSet, TenantDataCredential),
            LiveData = Database(LiveDataServer, LiveDataReplicaSet, LiveDataCredential),
        };
        NetBrainTenantDefinition tenant = new() { Name = Name, Description = Description, License = license, MaximumNodes = MaximumNodes, DatabaseOptions = databases };
        NetBrainTenantsClient tenants = Service.Tenants;
        _ = TryWrite(async ct =>
        {
            string id = await tenants.CreateAsync(tenant, ct).ConfigureAwait(false);
            return new NetBrainTenant { Id = id, Name = tenant.Name, Description = tenant.Description, LicenseInfo = license };
        }, Name);
    }

    private static NetBrainDatabaseConnection? Database(string[]? servers, string? replicaSet, PSCredential? credential) =>
        servers is null && replicaSet is null && credential is null ? null : new()
        {
            Servers = servers,
            ReplicaSet = replicaSet,
            User = credential?.UserName,
            Password = credential is null ? null : new NetworkCredential(string.Empty, credential.Password).Password,
        };
}
