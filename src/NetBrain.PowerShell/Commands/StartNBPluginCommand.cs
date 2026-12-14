// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Runs a plugin once, as Debug Run does (R13).</para>
/// <para type="description">Takes a plugin from Get-NBPlugin or Set-NBPlugin through the pipeline (its Path). -Input is the text the plugin's run(input) gets. Writes the run's ExecutionId and Status; with -Wait, waits for the run to finish. Read why a run failed with Get-NBPluginLog.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBPlugin", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(PSObject))]
public sealed class StartNBPluginCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The plugin's full path.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Path { get; set; } = string.Empty;

    /// <summary><para type="description">The text the plugin gets.</para></summary>
    [Parameter(Position = 1)]
    public string? Input { get; set; }

    /// <summary><para type="description">Waits for the run to finish.</para></summary>
    [Parameter]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">Seconds between state checks while waiting.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 3;

    /// <summary><para type="description">Seconds to wait in all.</para></summary>
    [Parameter]
    [ValidateRange(1, 86400)]
    public int TimeoutSec { get; set; } = 600;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Start-NBPlugin") is not { } r13 || !ShouldProcess(Path, "Run the plugin")) return;
        string path = Path;
        string? input = Input;
        bool wait = Wait;
        NetBrainPollingOptions polling = new() { Interval = TimeSpan.FromSeconds(PollIntervalSec), Timeout = TimeSpan.FromSeconds(TimeoutSec) };
        NetBrainPluginsClient plugins = r13.Plugins;
        _ = TryRun(async ct =>
        {
            NetBrainPluginRun run = wait
                ? await plugins.RunAndWaitAsync(path, input, polling, ct).ConfigureAwait(false)
                : new(await plugins.RunAsync(path, input, cancellationToken: ct).ConfigureAwait(false), NetBrainPluginRunStatus.NoStart);
            NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(GetNBPluginRunCommand.Run(run.ExecutionId, run.Status)));
        }, path);
    }
}
