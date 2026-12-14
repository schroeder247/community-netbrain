// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.AssessmentLibrary;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Uninstalls installed assessment assets from the domain (R13.0.1 and later).</para>
/// <para type="description">Give -LocalVersion or -LibraryVersion (not both), and/or -AfId: at least one, so nothing is removed by accident. The library stays in NetBrain Download. Writes the task's id; with -Wait, waits for it to end and writes its state.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Uninstall, "NBAssessmentAsset", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(string), typeof(NetBrainAssessmentTask))]
public sealed class UninstallNBAssessmentAssetCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">Installed (local) versions.</para></summary>
    [Parameter]
    public string[]? LocalVersion { get; set; }

    /// <summary><para type="description">Library versions.</para></summary>
    [Parameter]
    public string[]? LibraryVersion { get; set; }

    /// <summary><para type="description">Assessment features' ids, all their versions.</para></summary>
    [Parameter(ValueFromPipelineByPropertyName = true)]
    [Alias("Id")]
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
        NetBrainAssessmentUninstallRequest selection = new() { LocalVersions = LocalVersion ?? [], LibraryVersions = LibraryVersion ?? [], AfIds = AfId ?? [] };
        if ((selection.LocalVersions.Count > 0 && selection.LibraryVersions.Count > 0) || (selection.LocalVersions.Count == 0 && selection.LibraryVersions.Count == 0 && selection.AfIds.Count == 0))
        {
            WriteError(new ErrorRecord(new PSArgumentException("Give -LocalVersion or -LibraryVersion (not both), and/or -AfId."), "BadSelection", ErrorCategory.InvalidArgument, null));
            return;
        }
        if (R13("Uninstall-NBAssessmentAsset") is not { } r13 || !ShouldProcess("Golden Assessment Library", "Uninstall assessment assets")) return;
        bool wait = Wait;
        TimeSpan poll = PollInterval, timeout = Timeout;
        NetBrainAssessmentLibraryClient library = r13.AssessmentLibrary;
        _ = TryRun(async ct =>
        {
            string taskId = await library.UninstallAsync(selection, ct).ConfigureAwait(false);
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
