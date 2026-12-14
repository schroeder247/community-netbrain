// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Brings NetBrain's accounts in line with the users of its AD and LDAP authentication servers (R11.1a and later).</para>
/// <para type="description">Both kinds of server unless -ServerType names one. The signed-in user needs the user management privilege.</para>
/// </summary>
[Cmdlet(VerbsData.Sync, "NBExternalUser", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SyncNBExternalUserCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">ActiveDirectory, Ldap or both.</para></summary>
    [Parameter(Position = 0)]
    [ValidateSet(nameof(NetBrainAuthenticationType.ActiveDirectory), nameof(NetBrainAuthenticationType.Ldap))]
    public NetBrainAuthenticationType[]? ServerType { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainAuthenticationType[] types = ServerType is { Length: > 0 } given ? given : [NetBrainAuthenticationType.ActiveDirectory, NetBrainAuthenticationType.Ldap];
        if (Require<NetBrainR11Service>("Sync-NBExternalUser") is not { } r11) return;
        if (!ShouldProcess(Server.Name, "Synchronize " + string.Join(" and ", types) + " users")) return;
        NetBrainR11UsersClient users = r11.Users;
        _ = TryRun(ct => users.SyncExternalUsersAsync(types, ct), Server);
    }
}
