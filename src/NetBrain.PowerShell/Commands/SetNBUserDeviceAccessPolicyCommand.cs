// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gives a user exactly these device access policies, in place of those the user holds.</para>
/// <para type="description">An empty -Policy (@()) removes every policy from the user.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBUserDeviceAccessPolicy", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBUserDeviceAccessPolicyCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The user name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string UserName { get; set; } = string.Empty;

    /// <summary><para type="description">The policy names.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    [AllowEmptyCollection]
    [Alias("PolicyName")]
    public string[] Policy { get; set; } = [];

    /// <summary><para type="description">The user's authentication server (NetBrain for a local account); every server when left out.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? AuthenticationServer { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(UserName, "Set device access policies to " + string.Join(", ", Policy))) return;
        string userName = UserName;
        string? server = AuthenticationServer;
        string[] policies = Policy;
        NetBrainDeviceAccessPoliciesClient client = Service.DeviceAccessPolicies;
        _ = TryRun(ct => client.ReplaceUserPoliciesAsync(userName, policies, server, ct), userName);
    }
}
