// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Adt;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Adds static columns to a manual ADT (R12.1 and later).</para>
/// <para type="description">-Column takes names (String columns) or hashtables with ColumnName, DisplayName, DataType, Description and CandidateValue. Writes how many columns NetBrain added.</para>
/// </summary>
[Cmdlet(VerbsCommon.Add, "NBAdtColumn", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(int))]
public sealed class AddNBAdtColumnCommand : NetBrainAdtCmdlet
{
    /// <summary><para type="description">The table's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The columns: names or hashtables.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public object[] Column { get; set; } = [];

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        List<NetBrainAdtTableColumn> columns;
        try
        {
            columns = [.. Column.Select(ReadColumn)];
        }
        catch (PSArgumentException e)
        {
            WriteError(new ErrorRecord(e, "BadColumn", ErrorCategory.InvalidArgument, Column));
            return;
        }
        string id = Id;
        if (Adt("Add-NBAdtColumn") is not { } adt || !ShouldProcess(id, "Add columns " + string.Join(", ", columns.Select(c => c.ColumnName)))) return;
        _ = TryWrite(ct => adt.AddColumnsAsync(id, columns, ct), id);
    }
}
