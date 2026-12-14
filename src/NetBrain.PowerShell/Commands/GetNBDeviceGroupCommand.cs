// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DeviceGroups;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets device groups.</para>
/// <para type="description">-Name filters by the group's full path, wildcards allowed.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceGroup")]
[OutputType(typeof(NetBrainDeviceGroup))]
public sealed class GetNBDeviceGroupCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The group's path; wildcards allowed.</para></summary>
    [Parameter(Position = 0)]
    [SupportsWildcards]
    public string? Name { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        WildcardPattern? pattern = Name is null ? null : new WildcardPattern(Name, WildcardOptions.IgnoreCase);
        _ = TryWriteEach(ct => Service.DeviceGroups.GetAllAsync(ct), g => pattern?.IsMatch(g.Name) ?? true, Server);
    }
}
