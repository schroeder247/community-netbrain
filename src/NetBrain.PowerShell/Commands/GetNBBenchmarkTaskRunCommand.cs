// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Benchmark;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a benchmark task's runs.</para>
/// <para type="description">Scheduled and on-demand runs, as NetBrain orders them; pipe one to Get-NBBenchmarkResult.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBBenchmarkTaskRun")]
[OutputType(typeof(NetBrainBenchmarkRun))]
public sealed class GetNBBenchmarkTaskRunCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Task", "TaskName")]
    public string Name { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWriteEach(ct => Service.Benchmark.ListRunsAsync(Name, ct), target: Name);
}
