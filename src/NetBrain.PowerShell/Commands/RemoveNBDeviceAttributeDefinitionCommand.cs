// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Interfaces;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Removes a customized attribute from NetBrain's device schema: of devices, of one kind of interface, or of modules.</para>
/// <para type="description">Of devices unless -InterfaceType or -Module says otherwise; every value of the attribute goes with it. Asks for confirmation unless -Confirm:$false.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBDeviceAttributeDefinition", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High, DefaultParameterSetName = "Device")]
[OutputType(typeof(void))]
public sealed class RemoveNBDeviceAttributeDefinitionCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The attribute's name (case-sensitive).</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("AttributeName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">Removes it from this kind of interface.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "Interface")]
    public NetBrainInterfaceType InterfaceType { get; set; }

    /// <summary><para type="description">Removes it from modules.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "Module")]
    public SwitchParameter Module { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string of = ParameterSetName switch { "Interface" => InterfaceType + " interfaces", "Module" => "modules", _ => "devices" };
        if (!ShouldProcess(Name, "Remove attribute of " + of + " and all its values")) return;
        _ = TryRun(ct => ParameterSetName switch
        {
            "Interface" => Service.Interfaces.DeleteAttributeAsync(InterfaceType, Name, ct),
            "Module" => Service.Modules.DeleteAttributeAsync(Name, ct),
            _ => Service.Devices.DeleteAttributeAsync(Name, ct),
        }, Name);
    }
}
