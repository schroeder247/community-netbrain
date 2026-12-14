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
/// <para type="synopsis">Gets a Change Management execution's state, node by node: whether its changes and rollbacks succeeded (R12.3 and later).</para>
/// <para type="description">Names the execution by the id Start-NBChangeTask wrote, or takes it through the pipeline (a task from Get-NBChangeTask carries its TaskId).</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBChangeTaskExecution")]
[OutputType(typeof(NetBrainChangeExecution))]
public sealed class GetNBChangeTaskExecutionCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The execution's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string TaskId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Get-NBChangeTaskExecution") is not { } r12) return;
        string taskId = TaskId;
        _ = TryWrite(ct => r12.ChangeManagement.GetExecutionAsync(taskId, ct), taskId);
    }
}
