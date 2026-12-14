// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.AssessmentLibrary;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Analyzes which devices the Golden Assessment Library's assets apply to, on the live network (R13.0.1 and later).</para>
/// <para type="description">Every eligible asset unless -LibraryVersion or -AfId narrows them; nothing is installed. Run it before Start-NBAssessmentGeneration. Writes the task's id; with -Wait, waits for it to end and writes its state.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBAssessmentAnalysis", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(string), typeof(NetBrainAssessmentTask))]
public sealed class StartNBAssessmentAnalysisCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">Library versions, matched exactly.</para></summary>
    [Parameter]
    public string[]? LibraryVersion { get; set; }

    /// <summary><para type="description">Assessment features' ids.</para></summary>
    [Parameter]
    public string[]? AfId { get; set; }

    /// <summary><para type="description">Waits for it to end.</para></summary>
    [Parameter]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">How long to pause between state checks while waiting, such as 30s; a bare number is seconds. 10 seconds when left out.</para></summary>
    [Parameter]
    [Alias("PollIntervalSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 3600)]
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary><para type="description">How long to wait in all, such as 30m; a bare number is seconds. 2 hours when left out.</para></summary>
    [Parameter]
    [Alias("TimeoutSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 86400)]
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(7200);

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Start-NBAssessmentAnalysis") is not { } r13 || !ShouldProcess("Golden Assessment Library", "Analyze relevance")) return;
        NetBrainAssessmentSelection selection = new() { LibraryVersions = LibraryVersion ?? [], AfIds = AfId ?? [] };
        NetBrainAssessmentLibraryClient library = r13.AssessmentLibrary;
        bool wait = Wait;
        TimeSpan poll = PollInterval, timeout = Timeout;
        _ = TryRun(async ct =>
        {
            string taskId = await library.AnalyzeAsync(selection, ct).ConfigureAwait(false);
            if (!wait)
            {
                NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(taskId));
                return;
            }
            NetBrainAssessmentTask ended = await library.WaitAsync(taskId, poll, timeout, cancellationToken: ct).ConfigureAwait(false);
            NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(ended));
        });
    }
}
