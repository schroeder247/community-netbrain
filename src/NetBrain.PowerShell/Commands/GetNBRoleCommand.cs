// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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
    public string? Name { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainRolesClient roles = Service.Roles;
        if (Name is { } name && !WildcardPattern.ContainsWildcardCharacters(name))
        {
            _ = TryWrite(ct => roles.GetAsync(name, ct), name);
            return;
        }
        WildcardPattern? pattern = Name is null ? null : new WildcardPattern(Name, WildcardOptions.IgnoreCase);
        _ = TryWriteEach(ct => roles.GetAllAsync(ct), r => pattern?.IsMatch(r.Name) ?? true, Server);
    }
}
