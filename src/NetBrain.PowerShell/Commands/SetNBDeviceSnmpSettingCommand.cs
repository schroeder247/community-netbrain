// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Security;
using Community.NetBrain.DeviceSettings;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Changes how NetBrain polls a device's SNMP: version, port, community strings or SNMPv3 credential, CPU and memory OIDs, and another management IP to poll on.</para>
/// <para type="description">Names the device by hostname (or takes devices from Get-NBDevice through the pipeline) or by management IP. Only what is given is sent. Community strings are SecureStrings (Read-Host -AsSecureString). -V3Credential names an SNMPv3 credential by its alias.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBDeviceSnmpSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBDeviceSnmpSettingCommand : NetBrainDeviceSettingCmdlet
{
    /// <summary><para type="description">The SNMP version: 1, 2 or 3.</para></summary>
    [Parameter]
    [ValidateRange(1, 3)]
    public int? Version { get; set; }

    /// <summary><para type="description">The SNMP port.</para></summary>
    [Parameter]
    [ValidateRange(1, 65535)]
    public int? Port { get; set; }

    /// <summary><para type="description">The read community string.</para></summary>
    [Parameter]
    public SecureString? ReadCommunity { get; set; }

    /// <summary><para type="description">The write community string.</para></summary>
    [Parameter]
    public SecureString? WriteCommunity { get; set; }

    /// <summary><para type="description">The alias of the SNMPv3 credential to use.</para></summary>
    [Parameter]
    public string? V3Credential { get; set; }

    /// <summary><para type="description">The OID CPU use is read from.</para></summary>
    [Parameter]
    public string? CpuOid { get; set; }

    /// <summary><para type="description">The OID memory use is read from.</para></summary>
    [Parameter]
    public string? MemoryOid { get; set; }

    /// <summary><para type="description">Polls SNMP on -CustomizedManagementIp; -UseCustomizedManagementIp:$false stops it.</para></summary>
    [Parameter]
    public SwitchParameter UseCustomizedManagementIp { get; set; }

    /// <summary><para type="description">Another management IP address to poll SNMP on.</para></summary>
    [Parameter]
    public IPAddress? CustomizedManagementIp { get; set; }

    /// <summary><para type="description">The read community string on the other management IP.</para></summary>
    [Parameter]
    public SecureString? CustomizedReadCommunity { get; set; }

    /// <summary><para type="description">The write community string on the other management IP.</para></summary>
    [Parameter]
    public SecureString? CustomizedWriteCommunity { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainDeviceKey device = Device;
        if (!ShouldProcess(device.ToString(), "Change SNMP settings")) return;
        NetBrainCustomizedManagementIp? other = CustomizedManagementIp is null && CustomizedReadCommunity is null && CustomizedWriteCommunity is null ? null : new()
        {
            ManagementIp = CustomizedManagementIp,
            ReadCommunity = Plain(CustomizedReadCommunity),
            WriteCommunity = Plain(CustomizedWriteCommunity),
        };
        NetBrainSnmpSettings change = new()
        {
            Version = Version,
            Port = Port,
            ReadCommunity = Plain(ReadCommunity),
            WriteCommunity = Plain(WriteCommunity),
            V3Credential = V3Credential,
            RetrieveCpuOid = CpuOid,
            RetrieveMemoryOid = MemoryOid,
            UseCustomizedManagementIp = Given(nameof(UseCustomizedManagementIp), UseCustomizedManagementIp),
            CustomizedManagementIp = other,
        };
        NetBrainSharedDeviceSettingsClient settings = Service.SharedDeviceSettings;
        _ = TryRun(ct => settings.UpdateSnmpAsync(device, change, ct), device.ToString());
    }

    private static string? Plain(SecureString? secret) => secret is null ? null : new NetworkCredential(string.Empty, secret).Password;
}
