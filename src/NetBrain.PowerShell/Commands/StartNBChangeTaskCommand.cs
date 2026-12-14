// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ChangeManagement;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Runs a Change Management task now (R12.3 and later).</para>
/// <para type="description">Writes the execution's id, for Get-NBChangeTaskExecution; with -Wait, follows it and writes its last state once it finishes or stops. -TimeToLive bounds the execution on the server (a day when left out): 90m, 2h, 01:30:00, or a number of minutes.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBChangeTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(string), typeof(NetBrainChangeExecution))]
public sealed class StartNBChangeTaskCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task's runbook id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string RunbookId { get; set; } = string.Empty;

    /// <summary><para type="description">How long the execution may take on the server, more than a minute: 90m, 2h, 01:30:00, or a number of minutes.</para></summary>
    [Parameter]
    [Alias("TimeToLiveMinutes")]
    [NetBrainDurationTransformation(60)]
    public TimeSpan? TimeToLive { get; set; }

    /// <summary><para type="description">Waits for the execution to finish or stop and writes its last state.</para></summary>
    [Parameter]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">How long to pause between state checks while waiting, such as 30s; a bare number is seconds. 10 seconds when left out.</para></summary>
    [Parameter]
    [Alias("PollIntervalSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 3600)]
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary><para type="description">How long to wait in all, such as 30m; a bare number is seconds. 1 hour when left out.</para></summary>
    [Parameter]
    [Alias("TimeoutSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 86400)]
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(3600);

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        TimeSpan? ttl = TimeToLive;
        if (ttl is { } span && span <= TimeSpan.FromMinutes(1))
        {
            WriteError(new ErrorRecord(new PSArgumentOutOfRangeException(nameof(TimeToLive), span, "NetBrain takes a time to live of more than one minute."), "TimeToLiveTooShort", ErrorCategory.InvalidArgument, span));
            return;
        }
        if (!ShouldProcess(RunbookId, "Run Change Management task")) return;
        if (Require<NetBrainR12Service>("Start-NBChangeTask") is not { } r12) return;
        string runbookId = RunbookId;
        NetBrainR12ChangeManagementClient cm = r12.ChangeManagement;
        if (Wait)
        {
            TimeSpan poll = PollInterval, timeout = Timeout;
            _ = TryWrite(ct => cm.RunAndWaitAsync(runbookId, ttl, poll, timeout, ct), runbookId);
        }
        else
        {
            _ = TryWrite(ct => cm.StartAsync(runbookId, ttl, ct), runbookId);
        }
    }
}
