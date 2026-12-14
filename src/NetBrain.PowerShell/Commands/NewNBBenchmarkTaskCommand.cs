// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Benchmark;
using Community.NetBrain.Discovery;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a benchmark task.</para>
/// <para type="description">Build -Schedule with [Community.NetBrain.Discovery.NetBrainDiscoverySchedule]::Daily(1, '02:00') and its siblings; the task covers -DeviceGroup, -Site, or every device of the domain when both are left out. -RetrieveData and -PluginStage need R13.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBBenchmarkTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class NewNBBenchmarkTaskCommand : NetBrainBenchmarkTaskCmdlet
{
    /// <summary><para type="description">When it runs, in the server's time zone.</para></summary>
    [Parameter(Mandatory = true)]
    public NetBrainDiscoverySchedule? Schedule { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Create benchmark task")) return;
        NetBrainBenchmarkTaskDefinition task = Definition(Schedule);
        if (task.Scope is null) task = task with { Scope = NetBrainBenchmarkScope.AllDevices };
        _ = TryRun(ct => Service.Benchmark.CreateAsync(task, ct), Name);
    }
}
