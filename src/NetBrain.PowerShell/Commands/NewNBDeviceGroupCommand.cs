// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DeviceGroups;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a device group.</para>
/// <para type="description">Answers the new group's id.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBDeviceGroup", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(string))]
public sealed class NewNBDeviceGroupCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The group's name or full path.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">Shared or Private.</para></summary>
    [Parameter]
    public NetBrainDeviceGroupType Type { get; set; } = NetBrainDeviceGroupType.Shared;

    /// <summary><para type="description">The description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Create device group")) return;
        _ = TryWrite(ct => Service.DeviceGroups.CreateAsync(Name, Type, Description, ct), Name);
    }
}
