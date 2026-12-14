// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ChangeAnalysis;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Exports a Change Analysis report of what changed on devices between two times, and saves it (8.03 and later).</para>
/// <para type="description">-DataType takes NetBrain's data type codes, such as config/config, sysTable/routeTable or nctTable/BGP Neighbors. Every device in the domain unless -DeviceId narrows them. Waits until NetBrain has processed every file, then writes the report to -Path (a file, overwritten, or an existing folder, where it gets NetBrain's name) and its FileInfo. Times without a zone are local.</para>
/// </summary>
[Cmdlet(VerbsData.Export, "NBChangeAnalysisReport", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Low)]
[OutputType(typeof(FileInfo))]
public sealed class ExportNBChangeAnalysisReportCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The report's start.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public DateTime Start { get; set; }

    /// <summary><para type="description">The report's end.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public DateTime End { get; set; }

    /// <summary><para type="description">The data type codes, such as config/config.</para></summary>
    [Parameter(Mandatory = true)]
    public string[] DataType { get; set; } = [];

    /// <summary><para type="description">The devices' ids; every device when left out.</para></summary>
    [Parameter]
    public string[]? DeviceId { get; set; }

    /// <summary><para type="description">The file to write, or a folder to write it in.</para></summary>
    [Parameter(Mandatory = true)]
    public string Path { get; set; } = string.Empty;

    /// <summary><para type="description">Seconds between progress checks.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 3;

    /// <summary><para type="description">Seconds to wait in all.</para></summary>
    [Parameter]
    [ValidateRange(1, 86400)]
    public int TimeoutSec { get; set; } = 1800;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string target = GetUnresolvedProviderPathFromPSPath(Path);
        if (!ShouldProcess(target, "Export a Change Analysis report")) return;
        NetBrainChangeAnalysisExport report = new(Moment(Start), Moment(End)) { DataTypes = DataType, DeviceIds = DeviceId ?? [] };
        NetBrainChangeAnalysisClient analysis = Service.ChangeAnalysis;
        NetBrainPollingOptions polling = new() { Interval = TimeSpan.FromSeconds(PollIntervalSec), Timeout = TimeSpan.FromSeconds(TimeoutSec) };
        _ = TryWrite(ct => NetBrainFileSave.SaveAsync(target, "ChangeAnalysisReport.zip", (stream, c) => analysis.ExportAsync(report, stream, polling, c), ct), target);
    }

    private static DateTimeOffset Moment(DateTime time) =>
        time.Kind == DateTimeKind.Unspecified ? new DateTimeOffset(DateTime.SpecifyKind(time, DateTimeKind.Local)) : new DateTimeOffset(time);
}
