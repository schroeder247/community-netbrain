// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.AssessmentLibrary;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Installs the Golden Assessment Library's assets into the domain and generates golden assets from them, on the live network (R13.0.1 and later).</para>
/// <para type="description">Every eligible asset unless -LibraryVersion or -AfId narrows them. Assets without relevant devices are skipped unless -IncludeIrrelevant; the golden configuration is verified, member intents run and AI insights imported unless -SkipGoldenConfigVerification, -SkipMemberIntent or -SkipAIInsight; locally changed assets are left alone unless -OverwriteLocalModified. A full library can take more than an hour. Writes the task's id; with -Wait, waits for it to end and writes its state.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBAssessmentGeneration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(string), typeof(NetBrainAssessmentTask))]
public sealed class StartNBAssessmentGenerationCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">Library versions, matched exactly.</para></summary>
    [Parameter]
    public string[]? LibraryVersion { get; set; }

    /// <summary><para type="description">Assessment features' ids.</para></summary>
    [Parameter]
    public string[]? AfId { get; set; }

    /// <summary><para type="description">Also generates assets without relevant devices.</para></summary>
    [Parameter]
    public SwitchParameter IncludeIrrelevant { get; set; }

    /// <summary><para type="description">Does not verify the golden configuration afterwards.</para></summary>
    [Parameter]
    public SwitchParameter SkipGoldenConfigVerification { get; set; }

    /// <summary><para type="description">Does not run the member intents afterwards.</para></summary>
    [Parameter]
    public SwitchParameter SkipMemberIntent { get; set; }

    /// <summary><para type="description">Does not import AI insights.</para></summary>
    [Parameter]
    public SwitchParameter SkipAIInsight { get; set; }

    /// <summary><para type="description">Overwrites assets changed locally.</para></summary>
    [Parameter]
    public SwitchParameter OverwriteLocalModified { get; set; }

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
        if (R13("Start-NBAssessmentGeneration") is not { } r13 || !ShouldProcess("Golden Assessment Library", "Generate golden assets")) return;
        NetBrainAssessmentGenerate options = new()
        {
            Selection = new() { LibraryVersions = LibraryVersion ?? [], AfIds = AfId ?? [] },
            RequireRelevantDevice = IncludeIrrelevant ? false : null,
            VerifyGoldenConfig = SkipGoldenConfigVerification ? false : null,
            RunMemberIntent = SkipMemberIntent ? false : null,
            ImportAIInsight = SkipAIInsight ? false : null,
            OverwriteLocalModified = OverwriteLocalModified ? true : null,
        };
        bool wait = Wait;
        TimeSpan poll = PollInterval, timeout = Timeout;
        NetBrainAssessmentLibraryClient library = r13.AssessmentLibrary;
        _ = TryRun(async ct =>
        {
            string taskId = await library.GenerateAsync(options, ct).ConfigureAwait(false);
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
