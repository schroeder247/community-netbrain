// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.NetworkSettings;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes a network setting named by its kind and alias.</para>
/// <para type="description">Takes settings from Get-NBNetworkSetting through the pipeline. Asks for confirmation unless -Confirm:$false.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBNetworkSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBNetworkSettingCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The kind: TelnetLogin, PrivilegeLogin, Snmp, JumpBox or PrivateKey.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public NetBrainNetworkSettingKind Kind { get; set; }

    /// <summary><para type="description">The setting's alias.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ValueFromPipelineByPropertyName = true)]
    [Alias("Name")]
    public string Alias { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Kind + " " + Alias, "Delete network setting")) return;
        NetBrainNetworkSettingKind kind = Kind;
        string alias = Alias;
        NetBrainNetworkSettingsClient settings = Service.NetworkSettings;
        _ = TryRun(ct => settings.DeleteAsync(kind, alias, ct), alias);
    }
}
