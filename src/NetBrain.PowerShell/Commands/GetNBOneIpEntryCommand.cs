// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Net.NetworkInformation;
using Community.NetBrain.Services;
using Community.NetBrain.Topology;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets One-IP table rows: where addresses live and how they connect (R12 and later).</para>
/// <para type="description">Rows stream as NetBrain pages them; every value given is matched by NetBrain.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBOneIpEntry")]
[OutputType(typeof(NetBrainOneIpEntry))]
public sealed class GetNBOneIpEntryCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The IP address.</para></summary>
    [Parameter(Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("ManagementIp", "MgmtIp")]
    public IPAddress? Ip { get; set; }

    /// <summary><para type="description">The MAC address, such as 0022.bdf8.19ff or 00-22-BD-F8-19-FF.</para></summary>
    [Parameter]
    public PhysicalAddress? Mac { get; set; }

    /// <summary><para type="description">The subnet, such as 10.1.1.0/24.</para></summary>
    [Parameter]
    public IPNetwork? LanSegment { get; set; }

    /// <summary><para type="description">The switch name.</para></summary>
    [Parameter]
    public string? SwitchName { get; set; }

    /// <summary><para type="description">The DNS name.</para></summary>
    [Parameter]
    public string? Dns { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Get-NBOneIpEntry") is not { } r12) return;
        NetBrainOneIpQuery query = new() { Ip = Ip, Mac = Mac, LanSegment = LanSegment, SwitchName = SwitchName, Dns = Dns };
        _ = TryStream(ct => r12.Topology.EnumerateOneIpTableAsync(query, ct), Ip?.ToString() ?? Mac?.ToString());
    }
}
