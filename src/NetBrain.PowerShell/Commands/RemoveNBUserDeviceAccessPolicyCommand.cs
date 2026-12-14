// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Takes device access policies from a user.</para>
/// <para type="description">The user keeps the policies not named.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBUserDeviceAccessPolicy", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class RemoveNBUserDeviceAccessPolicyCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The user name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string UserName { get; set; } = string.Empty;

    /// <summary><para type="description">The policy names.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    [Alias("PolicyName")]
    public string[] Policy { get; set; } = [];

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(UserName, "Remove device access policies " + string.Join(", ", Policy))) return;
        string userName = UserName;
        string[] policies = Policy;
        NetBrainDeviceAccessPoliciesClient client = Service.DeviceAccessPolicies;
        _ = TryRun(ct => client.RemoveUserPoliciesAsync(userName, policies, ct), userName);
    }
}
