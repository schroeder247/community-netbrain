// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Discovery;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the live access log of each device a discovery task reached.</para>
/// <para type="description">-ManagementIp limits the logs to those addresses. Use it to see why a device's Telnet, SSH or SNMP access failed.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDiscoveryLiveLog")]
[OutputType(typeof(NetBrainDiscoveryLiveLog))]
public sealed class GetNBDiscoveryLiveLogCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task, by name or id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Name", "Id")]
    public string Task { get; set; } = string.Empty;

    /// <summary><para type="description">Only these addresses.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    [Alias("Ip", "MgmtIp")]
    public string[]? ManagementIp { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWriteEach(ct => Service.Discovery.GetLiveAccessLogAsync(Task, ManagementIp, ct), target: Task);
}
