// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Benchmark;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Runs a benchmark task now.</para>
/// <para type="description">Returns at once; with -Wait, follows the run and writes it when it ends (the run is the one this command started, never the previous one). Pipe the run to Get-NBBenchmarkResult.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBBenchmarkTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainBenchmarkRun))]
public sealed class StartNBBenchmarkTaskCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Task", "TaskName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">Waits for the run to end and writes it.</para></summary>
    [Parameter]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">Seconds between state checks while waiting.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 10;

    /// <summary><para type="description">Seconds to wait in all.</para></summary>
    [Parameter]
    [ValidateRange(1, 604800)]
    public int TimeoutSec { get; set; } = 14400;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Run benchmark task")) return;
        if (Wait)
            _ = TryWrite(ct => Service.Benchmark.RunAndWaitAsync(Name, new NetBrainPollingOptions { Interval = TimeSpan.FromSeconds(PollIntervalSec), Timeout = TimeSpan.FromSeconds(TimeoutSec) }, ct), Name);
        else
            _ = TryRun(ct => Service.Benchmark.StartAsync(Name, ct), Name);
    }
}
