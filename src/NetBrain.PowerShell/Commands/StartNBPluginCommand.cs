// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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

    /// <summary><para type="description">How long to pause between state checks while waiting, such as 30s; a bare number is seconds. 3 seconds when left out.</para></summary>
    [Parameter]
    [Alias("PollIntervalSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 3600)]
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(3);

    /// <summary><para type="description">How long to wait in all, such as 30m; a bare number is seconds. 10 minutes when left out.</para></summary>
    [Parameter]
    [Alias("TimeoutSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 86400)]
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(600);

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Start-NBPlugin") is not { } r13 || !ShouldProcess(Path, "Run the plugin")) return;
        string path = Path;
        string? input = Input;
        bool wait = Wait;
        TimeSpan poll = PollInterval, timeout = Timeout;
        NetBrainPluginsClient plugins = r13.Plugins;
        _ = TryRun(async ct =>
        {
            (string id, NetBrainPluginRunStatus status) = wait
                ? await plugins.RunAndWaitAsync(path, input, poll, timeout, ct).ConfigureAwait(false)
                : (await plugins.StartAsync(path, input, cancellationToken: ct).ConfigureAwait(false), NetBrainPluginRunStatus.NoStart);
            NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteObject(GetNBPluginRunCommand.Run(id, status)));
        }, path);
    }
}
