// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Adds devices to a device group.</para>
/// <para type="description">By hostname; supports -WhatIf and -Confirm.</para>
/// </summary>
[Cmdlet(VerbsCommon.Add, "NBDeviceGroupMember", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class AddNBDeviceGroupMemberCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The group's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Alias("Id", "GroupId")]
    public string Group { get; set; } = string.Empty;

    /// <summary><para type="description">The devices' hostnames.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ValueFromPipelineByPropertyName = true)]
    public string[] Hostname { get; set; } = [];

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Group, "Add " + string.Join(", ", Hostname))) return;
        _ = TryRun(ct => Service.DeviceGroups.AddMembersAsync(Group, Hostname, ct), Group);
    }
}
