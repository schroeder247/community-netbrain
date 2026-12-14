// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Adt;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a manual ADT (Automation Data Table) with static columns (R12.1 and later).</para>
/// <para type="description">-Column takes names (String columns shown under the same name) or hashtables with ColumnName, DisplayName, DataType (String when left out), Description and CandidateValue. Intent columns and other dynamic types cannot be made this way. Writes the new table, with its id.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBAdtTable", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainAdtTable))]
public sealed class NewNBAdtTableCommand : NetBrainAdtCmdlet
{
    /// <summary><para type="description">The table's name.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The folder, such as '/Shared Tables'.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    public string Location { get; set; } = string.Empty;

    /// <summary><para type="description">The columns: names or hashtables.</para></summary>
    [Parameter(Mandatory = true)]
    public object[] Column { get; set; } = [];

    /// <summary><para type="description">The table's description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainAdtTableDefinition table;
        try
        {
            table = new() { Name = Name, Location = Location, Description = Description, Columns = [.. Column.Select(ReadColumn)] };
        }
        catch (PSArgumentException e)
        {
            WriteError(new ErrorRecord(e, "BadColumn", ErrorCategory.InvalidArgument, Column));
            return;
        }
        if (Adt("New-NBAdtTable") is not { } adt || !ShouldProcess(Location + "/" + Name, "Create a manual ADT")) return;
        _ = TryWrite(ct => adt.CreateTableAsync(table, ct), Name);
    }
}
