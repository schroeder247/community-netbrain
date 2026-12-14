// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Changes a role: its name, description or privileges.</para>
/// <para type="description">Only what is given changes; -Privilege replaces the role's privileges.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBRole", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBRoleCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The role's name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("RoleName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">A new name.</para></summary>
    [Parameter]
    public string? NewName { get; set; }

    /// <summary><para type="description">The privileges the role grants from now on.</para></summary>
    [Parameter]
    public NetBrainPrivilege[]? Privilege { get; set; }

    /// <summary><para type="description">A new description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, NewName is null ? "Update role" : "Update role and rename it to " + NewName)) return;
        string name = Name;
        string? newName = NewName, description = Description;
        NetBrainPrivilege[]? privileges = Privilege;
        NetBrainRolesClient roles = Service.Roles;
        _ = TryRun(ct => roles.UpdateAsync(name, newName, description, privileges, ct), name);
    }
}
