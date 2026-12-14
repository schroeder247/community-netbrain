// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.NetworkDefinitions;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Updates a Network Definition: its device type, driver and address range (R12.3 and later).</para>
/// <para type="description">-IpRange takes an address or a range such as 172.24.31.0-172.24.32.0; -Regex matches it as a regular expression. NetBrain's success: false is written as a NetBrainRefused error.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBNetworkDefinition", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBNetworkDefinitionCommand : NetBrainR12Cmdlet
{
    /// <summary><para type="description">The definition's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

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
        if (R12("Set-NBNetworkDefinition") is not { } r12) return;
        NetBrainNetworkDefinitionSpec definition = new() { DeviceTypeName = DeviceType, DriverName = Driver, IpAddressRange = IpRange, IsRegex = Regex.IsPresent ? true : null };
        string id = Id;
        if (!ShouldProcess(id, "update the Network Definition")) return;
        _ = TryRun(ct => r12.NetworkDefinitions.UpdateAsync(id, definition, ct), id);
    }
}
