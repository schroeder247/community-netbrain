// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DownloadLibraries;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Installs a NetBrain Download library into the domain, or some of its tasks, with each task's default install variables (R13.0.1 and later).</para>
/// <para type="description">-TaskId installs only those tasks (Get-NBDownloadLibraryTask lists them); every task not deleted when left out. Their prerequisites must be among them or already installed. One library installs at a time. Writes the ids of the tasks being installed; with -Wait, waits until the library is idle and writes its tasks, whose Status tells how the install went.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Install, "NBDownloadLibrary", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(string), typeof(NetBrainDownloadTask))]
public sealed class InstallNBDownloadLibraryCommand : NetBrainR13Cmdlet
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

    /// <summary><para type="description">Seconds between state checks while waiting.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 10;

    /// <summary><para type="description">Seconds to wait in all.</para></summary>
    [Parameter]
    [ValidateRange(1, 86400)]
    public int TimeoutSec { get; set; } = 7200;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Install-NBDownloadLibrary") is not { } r13) return;
        string id = LibraryId;
        string[]? tasks = TaskId;
        if (!ShouldProcess(id, tasks is null ? "Install the library" : "Install tasks " + string.Join(", ", tasks))) return;
        bool wait = Wait;
        NetBrainPollingOptions polling = new() { Interval = TimeSpan.FromSeconds(PollIntervalSec), Timeout = TimeSpan.FromSeconds(TimeoutSec) };
        _ = TryRun(async ct =>
        {
            var started = await r13.DownloadLibraries.InstallAsync(id, tasks, ct).ConfigureAwait(false);
            if (!wait)
            {
                NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(started, enumerateCollection: true));
                return;
            }
            IReadOnlyList<NetBrainDownloadTask> after = await r13.DownloadLibraries.WaitAsync(id, polling, ct).ConfigureAwait(false);
            NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(after, enumerateCollection: true));
        }, id);
    }
}
