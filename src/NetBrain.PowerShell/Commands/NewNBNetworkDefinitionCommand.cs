// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.NetworkDefinitions;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a Network Definition: a device type and driver for the devices in an address range (R12.3 and later).</para>
/// <para type="description">-IpRange takes an address or a range such as 172.24.31.0-172.24.32.0; -Regex matches it as a regular expression. NetBrain's success: false is written as a NetBrainRefused error.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBNetworkDefinition", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class NewNBNetworkDefinitionCommand : NetBrainR12Cmdlet
{
    /// <summary><para type="description">The device type's name, such as 'Cisco Router'.</para></summary>
    [Parameter(Mandatory = true)]
    public string DeviceType { get; set; } = string.Empty;

    /// <summary><para type="description">The driver's name.</para></summary>
    [Parameter(Mandatory = true)]
    public string Driver { get; set; } = string.Empty;

    /// <summary><para type="description">An address, or a range.</para></summary>
    [Parameter(Mandatory = true)]
    public string IpRange { get; set; } = string.Empty;

    /// <summary><para type="description">Matches -IpRange as a regular expression.</para></summary>
    [Parameter]
    public SwitchParameter Regex { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R12("New-NBNetworkDefinition") is not { } r12) return;
        NetBrainNetworkDefinitionSpec definition = new() { DeviceTypeName = DeviceType, DriverName = Driver, IpAddressRange = IpRange, IsRegex = Regex.IsPresent ? true : null };
        string range = IpRange;
        if (!ShouldProcess(range, "create the Network Definition")) return;
        _ = TryRun(ct => r12.NetworkDefinitions.CreateAsync(definition, ct), range);
    }
}
