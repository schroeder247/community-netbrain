// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ChangeManagement;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Runs a Change Management task now (R12.3 and later).</para>
/// <para type="description">Writes the execution's id, for Get-NBChangeTaskExecution; with -Wait, follows it and writes its last state once it finishes or stops. -TimeToLiveMinutes bounds the execution on the server (a day when left out).</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBChangeTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(string), typeof(NetBrainChangeExecution))]
public sealed class StartNBChangeTaskCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task's runbook id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string RunbookId { get; set; } = string.Empty;

    /// <summary><para type="description">Minutes the execution may take on the server, more than one.</para></summary>
    [Parameter]
    [ValidateRange(2, int.MaxValue)]
    public int? TimeToLiveMinutes { get; set; }

    /// <summary><para type="description">Waits for the execution to finish or stop and writes its last state.</para></summary>
    [Parameter]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">Seconds between state checks while waiting.</para></summary>
    [Parameter]
    [ValidateRange(1, 3600)]
    public int PollIntervalSec { get; set; } = 10;

    /// <summary><para type="description">Seconds to wait in all.</para></summary>
    [Parameter]
    [ValidateRange(1, 86400)]
    public int TimeoutSec { get; set; } = 3600;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(RunbookId, "Run Change Management task")) return;
        if (Require<NetBrainR12Service>("Start-NBChangeTask") is not { } r12) return;
        string runbookId = RunbookId;
        TimeSpan? ttl = TimeToLiveMinutes is { } minutes ? TimeSpan.FromMinutes(minutes) : null;
        NetBrainR12ChangeManagementClient cm = r12.ChangeManagement;
        if (Wait)
        {
            NetBrainPollingOptions polling = new() { Interval = TimeSpan.FromSeconds(PollIntervalSec), Timeout = TimeSpan.FromSeconds(TimeoutSec) };
            _ = TryWrite(ct => cm.ExecuteAndWaitAsync(runbookId, ttl, polling, ct), runbookId);
        }
        else
        {
            _ = TryWrite(ct => cm.ExecuteAsync(runbookId, ttl, ct), runbookId);
        }
    }
}
