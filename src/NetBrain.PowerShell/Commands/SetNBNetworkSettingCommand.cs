// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.NetworkSettings;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Changes a network setting named by its kind and alias.</para>
/// <para type="description">Only what is given is sent. Takes settings from Get-NBNetworkSetting through the pipeline. The parameters are New-NBNetworkSetting's; one given for another kind is refused. Set-NBCliLoginCredential changes a CLI account's password in every login that uses it (R12 and later).</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBNetworkSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBNetworkSettingCommand : NetBrainNetworkSettingCmdlet
{
    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainNetworkSettingsChange change = BuildChange();
        if (!ShouldProcess(Kind + " " + Alias, "Change network setting")) return;
        NetBrainNetworkSettingsClient settings = Service.NetworkSettings;
        _ = TryRun(ct => settings.UpdateAsync(change, ct), Alias);
    }
}
