// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gives a user device access policies, beside those the user holds.</para>
/// <para type="description">The signed-in user needs the share policy management privilege.</para>
/// </summary>
[Cmdlet(VerbsCommon.Add, "NBUserDeviceAccessPolicy", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class AddNBUserDeviceAccessPolicyCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The user name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string UserName { get; set; } = string.Empty;

    /// <summary><para type="description">The policy names.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    [Alias("PolicyName")]
    public string[] Policy { get; set; } = [];

    /// <summary><para type="description">The user's authentication server (NetBrain for a local account); every server when left out.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? AuthenticationServer { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(UserName, "Add device access policies " + string.Join(", ", Policy))) return;
        string userName = UserName;
        string? server = AuthenticationServer;
        string[] policies = Policy;
        NetBrainDeviceAccessPoliciesClient client = Service.DeviceAccessPolicies;
        _ = TryRun(ct => client.AddUserPoliciesAsync(userName, policies, server, ct), userName);
    }
}
