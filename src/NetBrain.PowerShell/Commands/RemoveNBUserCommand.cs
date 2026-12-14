// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes a NetBrain user account.</para>
/// <para type="description">Name the authentication server when accounts of several servers share the name. Asks for confirmation unless -Confirm:$false.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBUser", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBUserCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The user name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("UserName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The account's authentication server (NetBrain for a local account).</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? AuthenticationServer { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string target = AuthenticationServer is null ? Name : Name + " (" + AuthenticationServer + ")";
        if (!ShouldProcess(target, "Delete user")) return;
        string name = Name;
        string? server = AuthenticationServer;
        NetBrainUsersClient users = Service.Users;
        _ = TryRun(ct => users.DeleteAsync(name, server, ct), name);
    }
}
