// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a role.</para>
/// <para type="description">The name has up to 128 characters and none of / : * ? " &lt; &gt; | $ or a backslash.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBRole", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class NewNBRoleCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The role's name.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Alias("RoleName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The privileges the role grants.</para></summary>
    [Parameter(Position = 1)]
    public NetBrainPrivilege[]? Privilege { get; set; }

    /// <summary><para type="description">The description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Create role")) return;
        string name = Name;
        string? description = Description;
        NetBrainPrivilege[]? privileges = Privilege;
        NetBrainRolesClient roles = Service.Roles;
        _ = TryRun(ct => roles.CreateAsync(name, description, privileges, ct), name);
    }
}
