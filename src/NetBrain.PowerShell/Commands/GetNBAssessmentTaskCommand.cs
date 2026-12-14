// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.AssessmentLibrary;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets an Assessment Library analyze, generate or uninstall task's state (R13.0.1 and later).</para>
/// <para type="description">For a few seconds after a task starts NetBrain answers 791006 (not found); try again.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBAssessmentTask")]
[OutputType(typeof(NetBrainAssessmentTask))]
public sealed class GetNBAssessmentTaskCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">The task's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string TaskId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Get-NBAssessmentTask") is not { } r13) return;
        string id = TaskId;
        _ = TryWrite(ct => r13.AssessmentLibrary.GetTaskAsync(id, ct), id);
    }
}
