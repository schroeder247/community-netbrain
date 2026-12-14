// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.NetworkSettings;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the devices that use a Telnet/SSH login, by hostname (R11.1 and later).</para>
/// <para type="description">Names the login by alias, or takes logins from Get-NBNetworkSetting through the pipeline. Pages are read as the pipeline asks for them.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBNetworkSettingDevice")]
[OutputType(typeof(string))]
public sealed class GetNBNetworkSettingDeviceCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The Telnet/SSH login's alias.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Name")]
    public string Alias { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR11Service>("Get-NBNetworkSettingDevice") is not { } r11) return;
        string alias = Alias;
        NetBrainR11NetworkSettingsClient settings = r11.NetworkSettings;
        _ = TryStream(ct => settings.EnumerateDevicesAsync(alias, ct), alias);
    }
}
