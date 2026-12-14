// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DeviceSettings;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Changes a device's front server, locks or live status.</para>
/// <para type="description">Names the device by hostname (or takes devices from Get-NBDevice through the pipeline) or by management IP. Only what is given is sent. From R10.1 a device has three locks, -ManagementIpLocked, -FrontServerLocked and -LiveAccessLocked (CLI, SNMP and API settings); -Locked is the one lock of earlier releases. -ManagementIpLocked:$false unlocks.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBDeviceBasicSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBDeviceBasicSettingCommand : NetBrainDeviceSettingCmdlet
{
    /// <summary><para type="description">The front server's name.</para></summary>
    [Parameter]
    public string? FrontServer { get; set; }

    /// <summary><para type="description">Locks the device's settings (the one lock before R10.1).</para></summary>
    [Parameter]
    public SwitchParameter Locked { get; set; }

    /// <summary><para type="description">Locks the management IP (R10.1 and later).</para></summary>
    [Parameter]
    public SwitchParameter ManagementIpLocked { get; set; }

    /// <summary><para type="description">Locks the front server (R10.1 and later).</para></summary>
    [Parameter]
    public SwitchParameter FrontServerLocked { get; set; }

    /// <summary><para type="description">Locks the CLI, SNMP and API settings (R10.1 and later).</para></summary>
    [Parameter]
    public SwitchParameter LiveAccessLocked { get; set; }

    /// <summary><para type="description">The live status, as NetBrain numbers it.</para></summary>
    [Parameter]
    public int? LiveStatus { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainDeviceKey device = Device;
        if (!ShouldProcess(device.ToString(), "Change basic settings")) return;
        NetBrainBasicSettingsChange change = new()
        {
            FrontServer = FrontServer,
            Locked = Given(nameof(Locked), Locked),
            ManagementIpLocked = Given(nameof(ManagementIpLocked), ManagementIpLocked),
            FrontServerLocked = Given(nameof(FrontServerLocked), FrontServerLocked),
            LiveAccessLocked = Given(nameof(LiveAccessLocked), LiveAccessLocked),
            LiveStatus = LiveStatus,
        };
        NetBrainSharedDeviceSettingsClient settings = Service.SharedDeviceSettings;
        _ = TryRun(ct => settings.UpdateBasicAsync(device, change, ct), device.ToString());
    }
}
