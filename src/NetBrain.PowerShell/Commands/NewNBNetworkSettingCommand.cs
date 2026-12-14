// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.NetworkSettings;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Adds a network setting: a Telnet/SSH login, privilege login, SNMP credential, jump box or SSH private key.</para>
/// <para type="description">-Kind and -Alias name it; the other parameters each belong to some kinds, and one given for another kind is refused. Passwords come as PSCredentials (Get-Credential), community strings and keys as SecureStrings, or a key from -KeyPath.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBNetworkSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class NewNBNetworkSettingCommand : NetBrainNetworkSettingCmdlet
{
    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainNetworkSettingsChange change = BuildChange();
        if (!ShouldProcess(Kind + " " + Alias, "Add network setting")) return;
        NetBrainNetworkSettingsClient settings = Service.NetworkSettings;
        _ = TryRun(ct => settings.CreateAsync(change, ct), Alias);
    }
}
