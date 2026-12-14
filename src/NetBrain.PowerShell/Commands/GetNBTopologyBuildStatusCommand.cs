// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Topology;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a topology build task's state.</para>
/// <para type="description">Pipe the id Start-NBTopologyBuild writes. NetBrain answers NotFound for a build that has not started yet.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBTopologyBuildStatus")]
[OutputType(typeof(NetBrainTopologyBuildStatus))]
public sealed class GetNBTopologyBuildStatusCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The build task's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    [Alias("Id")]
    public string TaskId { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWrite(ct => Service.Topology.GetBuildStatusAsync(TaskId, ct), TaskId);
}
