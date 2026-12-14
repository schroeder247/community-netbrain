// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Discovery;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets what a discovery task's last run found.</para>
/// <para type="description">-ManagementIp limits the results to those addresses.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDiscoveryResult")]
[OutputType(typeof(NetBrainDiscoveryResult))]
public sealed class GetNBDiscoveryResultCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task, by name or id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Name", "Id")]
    [ArgumentCompleter(typeof(NetBrainDiscoveryTaskCompleter))]
    public string Task { get; set; } = string.Empty;

    /// <summary><para type="description">Only these addresses.</para></summary>
    [Parameter]
    [Alias("Ip", "MgmtIp")]
    public string[]? ManagementIp { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWriteEach(ct => Service.Discovery.GetResultsAsync(Task, ManagementIp, ct), target: Task);
}
