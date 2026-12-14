// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes a manual ADT, by id or path (R12.1 and later).</para>
/// <para type="description">Takes a table from Get-NBAdtTable through the pipeline (its Id).</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBAdtTable", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High, DefaultParameterSetName = "ById")]
[OutputType(typeof(void))]
public sealed class RemoveNBAdtTableCommand : NetBrainAdtCmdlet
{
    /// <summary><para type="description">The table's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "ById", ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The table's path.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "ByPath")]
    public string Path { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        bool byPath = ParameterSetName == "ByPath";
        string target = byPath ? Path : Id;
        if (Adt("Remove-NBAdtTable") is not { } adt || !ShouldProcess(target, "Delete the manual ADT")) return;
        _ = byPath ? TryRun(ct => adt.DeleteTableByPathAsync(target, ct), target) : TryRun(ct => adt.DeleteTableAsync(target, ct), target);
    }
}
