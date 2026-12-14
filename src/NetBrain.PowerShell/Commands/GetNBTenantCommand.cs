// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the tenants the signed-in user can reach.</para>
/// <para type="description">-Name filters by name, wildcards allowed.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBTenant")]
[OutputType(typeof(NetBrainTenant))]
public sealed class GetNBTenantCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The tenant name; wildcards allowed.</para></summary>
    [Parameter(Position = 0)]
    [SupportsWildcards]
    [ArgumentCompleter(typeof(NetBrainTenantCompleter))]
    public string? Name { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        WildcardPattern? pattern = Name is null ? null : new WildcardPattern(Name, WildcardOptions.IgnoreCase);
        _ = TryWriteEach(ct => Service.Tenants.ListAsync(ct), t => pattern?.IsMatch(t.Name) ?? true, Server);
    }
}
