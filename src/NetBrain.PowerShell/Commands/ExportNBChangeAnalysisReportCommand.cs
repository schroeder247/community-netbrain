// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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

    /// <summary><para type="description">How long to pause between progress checks, such as 30s; a bare number is seconds. 3 seconds when left out.</para></summary>
    [Parameter]
    [Alias("PollIntervalSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 3600)]
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(3);

    /// <summary><para type="description">How long to wait in all, such as 30m; a bare number is seconds. 30 minutes when left out.</para></summary>
    [Parameter]
    [Alias("TimeoutSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 86400)]
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(1800);

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string target = GetUnresolvedProviderPathFromPSPath(Path);
        if (!ShouldProcess(target, "Export a Change Analysis report")) return;
        NetBrainChangeAnalysisExport report = new() { Start = Moment(Start), End = Moment(End), DataTypes = DataType, DeviceIds = DeviceId ?? [] };
        NetBrainChangeAnalysisClient analysis = Service.ChangeAnalysis;
        TimeSpan poll = PollInterval, timeout = Timeout;
        _ = TryWrite(ct => NetBrainFileSave.SetAsync(target, "ChangeAnalysisReport.zip", (stream, c) => analysis.ExportAsync(report, stream, poll, timeout, c), ct), target);
    }

    private static DateTimeOffset Moment(DateTime time) =>
        time.Kind == DateTimeKind.Unspecified ? new DateTimeOffset(DateTime.SpecifyKind(time, DateTimeKind.Local)) : new DateTimeOffset(time);
}
