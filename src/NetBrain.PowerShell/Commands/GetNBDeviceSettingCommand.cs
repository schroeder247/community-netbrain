// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using Community.NetBrain.DeviceSettings;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the settings NetBrain reaches devices with: front server, locks, CLI, SNMP and API servers.</para>
/// <para type="description">Every device of the working domain, or those named by -Hostname (or piped from Get-NBDevice) or -ManagementIp. -Section reads only the CLI, SNMP or API server settings, each a call of its own. SNMP community strings come back in clear, as NetBrain answers them; CLI passwords do not come back.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceSetting")]
[OutputType(typeof(NetBrainDeviceSettings))]
public sealed class GetNBDeviceSettingCommand : NetBrainServerCmdlet
{
    private readonly List<string> _hostnames = [];

    /// <summary><para type="description">The devices by hostname.</para></summary>
    [Parameter(Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string[]? Hostname { get; set; }

    /// <summary><para type="description">The devices by management IP address.</para></summary>
    [Parameter]
    public IPAddress[]? ManagementIp { get; set; }

    /// <summary><para type="description">Which settings: All (the default), Cli, Snmp or ApiServers.</para></summary>
    [Parameter]
    public NetBrainDeviceSettingsSection Section { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Hostname is { } names) _hostnames.AddRange(names);
    }

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        // Devices piped from a search that found none are no devices, not every device.
        if (MyInvocation.ExpectingInput && _hostnames.Count == 0 && ManagementIp is not { Length: > 0 })
        {
            base.EndProcessing();
            return;
        }
        // Piped devices are asked for together, 100 to a call, as NetBrain takes many names at once.
        NetBrainDeviceSettingsQuery query = new() { Section = Section, Hostnames = _hostnames, ManagementIps = ManagementIp };
        NetBrainSharedDeviceSettingsClient settings = Service.SharedDeviceSettings;
        _ = TryStream(ct => settings.EnumerateAsync(query, ct), Server);
        base.EndProcessing();
    }
}
