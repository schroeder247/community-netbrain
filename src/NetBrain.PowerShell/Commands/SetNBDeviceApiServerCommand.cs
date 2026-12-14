// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DeviceSettings;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Sets the API server a device uses through an API plugin, or takes it away.</para>
/// <para type="description">Names the device by hostname (or takes devices from Get-NBDevice through the pipeline) or by management IP. -Plugin names the API plugin (such as a cloud's API adapter) and -ApiServer its API server; -Clear takes the plugin's server away.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBDeviceApiServer", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBDeviceApiServerCommand : NetBrainDeviceSettingCmdlet
{
    /// <summary><para type="description">The API plugin's name.</para></summary>
    [Parameter(Mandatory = true)]
    public string Plugin { get; set; } = string.Empty;

    /// <summary><para type="description">The API server's name.</para></summary>
    [Parameter]
    public string? ApiServer { get; set; }

    /// <summary><para type="description">Takes the plugin's API server away.</para></summary>
    [Parameter]
    public SwitchParameter Clear { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Clear.IsPresent == !string.IsNullOrEmpty(ApiServer))
        {
            ThrowTerminatingError(new ErrorRecord(new PSArgumentException("Give -ApiServer to set the plugin's API server, or -Clear to take it away."), "ServerOrClear", ErrorCategory.InvalidArgument, Plugin));
            return;
        }
        NetBrainDeviceKey device = Device;
        if (!ShouldProcess(device.ToString(), Clear ? "Take the API server of " + Plugin + " away" : "Use API server " + ApiServer + " for " + Plugin)) return;
        NetBrainApiServerAssignment[] servers = [new() { Plugin = Plugin, Server = Clear ? null : ApiServer }];
        NetBrainSharedDeviceSettingsClient settings = Service.SharedDeviceSettings;
        _ = TryRun(ct => settings.UpdateApiServersAsync(device, servers, ct), device.ToString());
    }
}
