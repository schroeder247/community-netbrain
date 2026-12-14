// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes a column of a manual ADT, with its values in every row (R12.1 and later).</para>
/// <para type="description">Names the table by -Id (pipe it from Get-NBAdtTable) and the column by its name. Every row loses its value in that column; asks for confirmation first.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBAdtColumn", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBAdtColumnCommand : NetBrainAdtCmdlet
{
    /// <summary><para type="description">The table's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The column's name.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string ColumnName { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string id = Id, column = ColumnName;
        if (Adt("Remove-NBAdtColumn") is not { } adt || !ShouldProcess(id, "Delete column " + column)) return;
        _ = TryRun(ct => adt.DeleteColumnAsync(id, column, ct), id);
    }
}
