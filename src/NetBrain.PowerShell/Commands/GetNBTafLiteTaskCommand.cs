// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.TafLite;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a TAF Lite task's state and the Network Intents it ran, with their result ids once it is finished (R12 and later).</para>
/// <para type="description">Names the task by the id Start-NBTafLiteTask wrote, or takes it through the pipeline, with the ADT view's endpoint.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBTafLiteTask")]
[OutputType(typeof(NetBrainTafLiteStatus))]
public sealed class GetNBTafLiteTaskCommand : NetBrainTafLiteCmdlet
{
    /// <summary><para type="description">The ADT view's endpoint.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Endpoint { get; set; } = string.Empty;

    /// <summary><para type="description">The task's id.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string TaskId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Lite("Get-NBTafLiteTask") is not { } lite) return;
        string endpoint = Endpoint, taskId = TaskId;
        _ = TryWrite(ct => lite.GetStatusAsync(endpoint, taskId, ct), taskId);
    }
}
