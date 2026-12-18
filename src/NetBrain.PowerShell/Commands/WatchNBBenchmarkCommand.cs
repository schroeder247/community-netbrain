// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Benchmark;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Follows a benchmark task's runs live: writes each run when it starts and again when its state changes, scheduled runs included.</para>
/// <para type="description">Runs until Ctrl+C. Only runs that start or change after it starts are written, unless -Since asks for the runs started since then first. Pipe a finished run to Get-NBBenchmarkResult. It polls every 30 seconds by default.</para>
/// </summary>
[Cmdlet(VerbsCommon.Watch, "NBBenchmark")]
[OutputType(typeof(NetBrainBenchmarkRun))]
public sealed class WatchNBBenchmarkCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Task", "TaskName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">Writes the runs started since this time first. Times without a zone are local.</para></summary>
    [Parameter]
    public DateTime? Since { get; set; }

    /// <summary><para type="description">Seconds between polls.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 30;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string name = Name;
        NetBrainWatchOptions options = NetBrainWatch.Options(PollIntervalSec, Since);
        NetBrainBenchmarkClient benchmark = Service.Benchmark;
        _ = TryStream(ct => benchmark.WatchAsync(name, options, ct), name);
    }
}
