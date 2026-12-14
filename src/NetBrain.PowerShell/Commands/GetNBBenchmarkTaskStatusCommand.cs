// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Benchmark;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a benchmark task's state.</para>
/// <para type="description">NetBrain has no call that lists benchmark tasks or reads their definition; name the task.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBBenchmarkTaskStatus")]
[OutputType(typeof(NetBrainBenchmarkTaskStatus))]
public sealed class GetNBBenchmarkTaskStatusCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Task", "TaskName")]
    public string Name { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWrite(ct => Service.Benchmark.GetStatusAsync(Name, ct), Name);
}
