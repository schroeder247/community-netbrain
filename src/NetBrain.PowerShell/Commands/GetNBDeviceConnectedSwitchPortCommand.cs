// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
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
    public string Ip { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWrite(ct => Service.Topology.GetConnectedSwitchPortAsync(Ip, ct), Ip);
}
