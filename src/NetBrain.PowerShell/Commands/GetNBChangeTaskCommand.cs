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
/// <para type="synopsis">Gets a Change Management task: its name, creator, approver, executor and execution id (R12.3 and later).</para>
/// <para type="description">Names the task by its runbook id, or takes tasks from New-NBChangeTask through the pipeline.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBChangeTask")]
[OutputType(typeof(NetBrainChangeTask))]
public sealed class GetNBChangeTaskCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task's runbook id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string RunbookId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Get-NBChangeTask") is not { } r12) return;
        string runbookId = RunbookId;
        _ = TryWrite(ct => r12.ChangeManagement.GetTaskAsync(runbookId, ct), runbookId);
    }
}
