// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;
using Community.NetBrain.TriggeredAutomation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a TAF task's state and its Network Intents' results (R10.1 and later).</para>
/// <para type="description">Names the task by the id Start-NBTriggeredDiagnosis wrote, or takes it through the pipeline. On R12 and later, and with -Full or -ExcludeTaskId on R11.1b, it reads the full results: repeat runs, follow-up diagnoses, Change Management runbooks and NetBrain's AI summary. -ExcludeTaskId leaves out tasks an earlier answer's CurrentTaskIds named, to read only what is new.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBTriggeredDiagnosisResult")]
[OutputType(typeof(NetBrainTafResult))]
public sealed class GetNBTriggeredDiagnosisResultCommand : NetBrainTafCmdlet
{
    /// <summary><para type="description">The task's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string TaskId { get; set; } = string.Empty;

    /// <summary><para type="description">Tasks already read, to leave out (full results only).</para></summary>
    [Parameter]
    public string[]? ExcludeTaskId { get; set; }

    /// <summary><para type="description">Reads the full results on R11.1b, as R12 and later always do.</para></summary>
    [Parameter]
    public SwitchParameter Full { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Taf("Get-NBTriggeredDiagnosisResult") is not { } taf) return;
        string taskId = TaskId;
        NetBrainTafDomain? domain = Domain;
        string[]? exclude = ExcludeTaskId;
        bool full = Full || exclude is not null || Service is NetBrainR12Service;
        _ = full
            ? TryWrite(ct => taf.GetResultV2Async(taskId, exclude, domain, ct), taskId)
            : TryWrite(ct => taf.GetResultAsync(taskId, domain, ct), taskId);
    }
}
