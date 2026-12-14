// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Interfaces;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a device's interfaces with their attributes.</para>
/// <para type="description">Every physical interface unless -Name or -Type says otherwise; -Attribute reads one attribute; -NameOnly writes the interface names alone.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBInterface", DefaultParameterSetName = "Attributes")]
[OutputType(typeof(NetBrainInterface), typeof(string))]
public sealed class GetNBInterfaceCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The device.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Hostname { get; set; } = string.Empty;

    /// <summary><para type="description">One interface, by its full name.</para></summary>
    [Parameter(Position = 1, ParameterSetName = "Attributes")]
    [Alias("InterfaceName")]
    public string? Name { get; set; }

    /// <summary><para type="description">Which kind of interface; Physical when left out.</para></summary>
    [Parameter(ParameterSetName = "Attributes")]
    public NetBrainInterfaceType? Type { get; set; }

    /// <summary><para type="description">One attribute, such as descr or a customized attribute.</para></summary>
    [Parameter(ParameterSetName = "Attributes")]
    [Alias("AttributeName")]
    public string? Attribute { get; set; }

    /// <summary><para type="description">Writes the interface names alone.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "Names")]
    public SwitchParameter NameOnly { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (NameOnly)
            _ = TryWriteEach(ct => Service.Interfaces.GetNamesAsync(Hostname, ct), target: Hostname);
        else
            _ = TryWriteEach(ct => Service.Interfaces.GetAttributesAsync(Hostname, Name, Type, Attribute, ct), target: Hostname);
    }
}
