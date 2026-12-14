// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DeviceSettings;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// The base of the commands that change a device's shared settings: the device by hostname (from Get-NBDevice or
/// Get-NBDeviceSetting through the pipeline) or by management IP, or by both, as NetBrain's examples send them.
/// </summary>
public abstract class NetBrainDeviceSettingCmdlet : NetBrainServerCmdlet
{
    private protected NetBrainDeviceSettingCmdlet()
    {
    }

    /// <summary><para type="description">The device's hostname.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    public string? Hostname { get; set; }

    /// <summary><para type="description">The device's management IP; with -Hostname, sent beside it.</para></summary>
    [Parameter]
    public string? ManagementIp { get; set; }

    /// <summary>Gets the device as the SDK names it; a command given neither a hostname nor a management IP stops here.</summary>
    private protected NetBrainDeviceKey Device
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Hostname) && string.IsNullOrWhiteSpace(ManagementIp))
            {
                ThrowTerminatingError(new ErrorRecord(new PSArgumentException("Name the device with -Hostname or -ManagementIp, or pipe it from Get-NBDevice."),
                    "DeviceNotNamed", ErrorCategory.InvalidArgument, null));
            }
            return new(string.IsNullOrWhiteSpace(Hostname) ? null : Hostname, string.IsNullOrWhiteSpace(ManagementIp) ? null : ManagementIp);
        }
    }

    /// <summary>Answers a switch's value when the command was given it, else <see langword="null"/>.</summary>
    private protected bool? Given(string name, SwitchParameter value) => MyInvocation.BoundParameters.ContainsKey(name) ? value.IsPresent : null;
}
