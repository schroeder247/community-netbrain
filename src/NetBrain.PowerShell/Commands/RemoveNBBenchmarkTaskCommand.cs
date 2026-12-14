// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes a benchmark task.</para>
/// <para type="description">A run in progress goes on; asks for confirmation unless -Confirm:$false.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBBenchmarkTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBBenchmarkTaskCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Task", "TaskName")]
    public string Name { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Delete benchmark task")) return;
        _ = TryRun(ct => Service.Benchmark.DeleteAsync(Name, ct), Name);
    }
}
