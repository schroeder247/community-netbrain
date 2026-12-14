// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DownloadLibraries;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Uninstalls a NetBrain Download library's installed tasks, or some of them, from the domain (R13.0.1 and later).</para>
/// <para type="description">-TaskId uninstalls only those tasks; every installed task when left out. Tasks that depend on them are not checked. Writes the tasks being uninstalled and those skipped; with -Wait, waits until the library is idle and writes its tasks.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Uninstall, "NBDownloadLibrary", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(NetBrainDownloadUninstallResult), typeof(NetBrainDownloadTask))]
public sealed class UninstallNBDownloadLibraryCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The library's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Id")]
    public string LibraryId { get; set; } = string.Empty;

    /// <summary><para type="description">Only these tasks.</para></summary>
    [Parameter]
    public string[]? TaskId { get; set; }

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
        if (R13("Uninstall-NBDownloadLibrary") is not { } r13) return;
        string id = LibraryId;
        string[]? tasks = TaskId;
        if (!ShouldProcess(id, tasks is null ? "Uninstall the library" : "Uninstall tasks " + string.Join(", ", tasks))) return;
        bool wait = Wait;
        TimeSpan poll = PollInterval, timeout = Timeout;
        _ = TryRun(async ct =>
        {
            var started = await r13.DownloadLibraries.UninstallAsync(id, tasks, ct).ConfigureAwait(false);
            if (!wait)
            {
                NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(started, enumerateCollection: true));
                return;
            }
            IReadOnlyList<NetBrainDownloadTask> after = await r13.DownloadLibraries.WaitAsync(id, poll, timeout, ct).ConfigureAwait(false);
            NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(after, enumerateCollection: true));
        }, id);
    }
}
