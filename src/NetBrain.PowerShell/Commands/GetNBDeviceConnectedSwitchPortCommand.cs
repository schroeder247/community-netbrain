// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using Community.NetBrain.Topology;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the switch port an end system is connected to.</para>
/// <para type="description">Pipe devices from Get-NBDevice: their management address binds to -Ip.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceConnectedSwitchPort")]
[Alias("Get-NBConnectedSwitchPort")]
[OutputType(typeof(NetBrainConnectedSwitchPort))]
public sealed class GetNBDeviceConnectedSwitchPortCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The end system's IP address.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("MgmtIp", "ManagementIp")]
    public IPAddress Ip { get; set; } = IPAddress.None;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        IPAddress ip = Ip;
        _ = TryWrite(ct => Service.Topology.GetConnectedSwitchPortAsync(ip, ct), ip.ToString());
    }
}
