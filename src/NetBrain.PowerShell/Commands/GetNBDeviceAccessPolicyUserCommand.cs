// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the users of the current domain who hold a device access policy.</para>
/// <para type="description">Each by name and authentication server; pipe them to Get-NBUser for the whole account.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceAccessPolicyUser")]
[OutputType(typeof(NetBrainUserReference))]
public sealed class GetNBDeviceAccessPolicyUserCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The policy name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("PolicyName")]
    public string Name { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string name = Name;
        NetBrainDeviceAccessPoliciesClient policies = Service.DeviceAccessPolicies;
        _ = TryWriteEach(ct => policies.GetPolicyUsersAsync(name, ct), target: name);
    }
}
