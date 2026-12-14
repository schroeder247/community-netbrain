// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Benchmark;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets how a benchmark run went, device by device (R10.1 and later).</para>
/// <para type="description">The task's last run unless -RunId names one (pipe a run from Start-NBBenchmarkTask -Wait or Get-NBBenchmarkTaskRun). -Filter selects the devices; -NameOnly writes their hostnames alone.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBBenchmarkResult", DefaultParameterSetName = "Details")]
[OutputType(typeof(NetBrainBenchmarkDeviceResult), typeof(string))]
public sealed class GetNBBenchmarkResultCommand : NetBrainServerCmdlet
{
    private const int Batch = 100;

    /// <summary><para type="description">The task name.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Alias("TaskName", "Name")]
    public string Task { get; set; } = string.Empty;

    /// <summary><para type="description">The run; the task's last when left out.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    public string? RunId { get; set; }

    /// <summary><para type="description">Which devices.</para></summary>
    [Parameter]
    public NetBrainBenchmarkResultFilter Filter { get; set; } = NetBrainBenchmarkResultFilter.AllDevices;

    /// <summary><para type="description">Only the devices of this group (its full path).</para></summary>
    [Parameter]
    public string? IncludeDeviceGroup { get; set; }

    /// <summary><para type="description">Not the devices of this group (its full path).</para></summary>
    [Parameter]
    public string? ExcludeDeviceGroup { get; set; }

    /// <summary><para type="description">Writes the devices' hostnames alone.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "Names")]
    public SwitchParameter NameOnly { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR11Service>("Get-NBBenchmarkResult") is not { } r11) return;
        if (NameOnly)
        {
            _ = TryWriteEach(ct => r11.Benchmark.ListResultDevicesAsync(Task, new() { RunId = RunId, Filter = Filter, IncludeDeviceGroup = IncludeDeviceGroup, ExcludeDeviceGroup = ExcludeDeviceGroup }, ct), target: Task);
            return;
        }
        _ = TryStream(ct => DetailsAsync(r11, ct), Task);
    }

    private async IAsyncEnumerable<NetBrainBenchmarkDeviceResult> DetailsAsync(NetBrainR11Service r11, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
    {
        IReadOnlyList<string> devices = await r11.Benchmark.ListResultDevicesAsync(Task, new() { RunId = RunId, Filter = Filter, IncludeDeviceGroup = IncludeDeviceGroup, ExcludeDeviceGroup = ExcludeDeviceGroup }, cancellationToken).ConfigureAwait(false);
        // The details are asked for a batch of devices at a time, so a large run is neither one huge reply nor one call per device.
        foreach (string[] batch in devices.Chunk(Batch))
        {
            foreach (NetBrainBenchmarkDeviceResult result in await r11.Benchmark.GetResultDetailsAsync(Task, batch, RunId, cancellationToken).ConfigureAwait(false))
                yield return result;
        }
    }
}
