// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets roles and the privileges they grant.</para>
/// <para type="description">A name without wildcards asks NetBrain for that role (an error when there is none); a name with wildcards, or none, lists every role and keeps those that match.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBRole")]
[OutputType(typeof(NetBrainRole))]
public sealed class GetNBRoleCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The role's name; wildcards allowed.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("RoleName")]
    [SupportsWildcards]
    [ArgumentCompleter(typeof(NetBrainRoleCompleter))]
    public string? Name { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainRolesClient roles = Service.Roles;
        if (Name is { } name && !WildcardPattern.ContainsWildcardCharacters(name))
        {
            _ = TryWrite(async ct => await roles.GetAsync(name, ct).ConfigureAwait(false)
                ?? throw new NetBrainApiException(NetBrainApiErrorKind.NotFound, "NetBrain has no role named '" + name + "'."), name);
            return;
        }
        WildcardPattern? pattern = Name is null ? null : new WildcardPattern(Name, WildcardOptions.IgnoreCase);
        _ = TryWriteEach(ct => roles.ListAsync(ct), r => pattern?.IsMatch(r.Name) ?? true, Server);
    }
}
