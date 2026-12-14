// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Devices;
using Community.NetBrain.Interfaces;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Adds a customized attribute to NetBrain's device schema: of devices, of one kind of interface, or of modules.</para>
/// <para type="description">Of devices unless -InterfaceType or -Module says otherwise. Set values afterwards with Set-NBDeviceAttribute, Set-NBInterfaceAttribute or Set-NBDeviceModuleAttribute.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBDeviceAttributeDefinition", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium, DefaultParameterSetName = "Device")]
[OutputType(typeof(void))]
public sealed class NewNBDeviceAttributeDefinitionCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The attribute's name (case-sensitive).</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Alias("AttributeName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The data type.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public NetBrainAttributeDataType DataType { get; set; }

    /// <summary><para type="description">The name NetBrain's user interface shows.</para></summary>
    [Parameter]
    public string? DisplayName { get; set; }

    /// <summary><para type="description">The device types it applies to, such as 'Cisco Router'; all when left out.</para></summary>
    [Parameter]
    public string[]? DeviceType { get; set; }

    /// <summary><para type="description">The data type of each value of a List attribute.</para></summary>
    [Parameter]
    public NetBrainAttributeDataType? ItemDataType { get; set; }

    /// <summary><para type="description">The columns of a Table attribute: [Community.NetBrain.Devices.NetBrainAttributeColumn] objects.</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainAttributeColumn))]
    public NetBrainAttributeColumn[]? Column { get; set; }

    /// <summary><para type="description">Indexes the attribute for NetBrain's full-scope search.</para></summary>
    [Parameter]
    public SwitchParameter FullSearch { get; set; }

    /// <summary><para type="description">Adds it to this kind of interface.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "Interface")]
    public NetBrainInterfaceType InterfaceType { get; set; }

    /// <summary><para type="description">Adds it to modules.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "Module")]
    public SwitchParameter Module { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string of = ParameterSetName switch { "Interface" => InterfaceType + " interfaces", "Module" => "modules", _ => "devices" };
        if (!ShouldProcess(Name, "Add attribute of " + of)) return;
        NetBrainAttributeDefinition attribute = new()
        {
            Name = Name,
            DataType = DataType,
            DisplayName = DisplayName,
            DeviceTypes = DeviceType,
            ItemDataType = ItemDataType,
            Columns = Column,
            FullSearch = FullSearch,
        };
        _ = TryRun(ct => ParameterSetName switch
        {
            "Interface" => Service.Interfaces.CreateAttributeAsync(InterfaceType, attribute, ct),
            "Module" => Service.Modules.CreateAttributeAsync(attribute, ct),
            _ => Service.Devices.CreateAttributeAsync(attribute, ct),
        }, Name);
    }
}
