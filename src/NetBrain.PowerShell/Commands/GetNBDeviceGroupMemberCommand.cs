// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the hostnames of the devices in a device group.</para>
/// <para type="description">Pipe groups from Get-NBDeviceGroup, or name one by id with -Group.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceGroupMember")]
[OutputType(typeof(string))]
public sealed class GetNBDeviceGroupMemberCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The group's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Id", "GroupId")]
    public string Group { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWriteEach(ct => Service.DeviceGroups.GetMembersAsync(Group, ct), target: Group);
}
