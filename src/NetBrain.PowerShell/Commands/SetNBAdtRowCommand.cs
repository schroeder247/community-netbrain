// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using Community.NetBrain.Adt;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Updates the rows of a manual ADT that match a condition (R12.1 and later).</para>
/// <para type="description">-Condition and -Value are hashtables of column names and values: rows with every value of -Condition get the values of -Value. -InsertIfNotMatched inserts a row when none matches. Writes what NetBrain did (Updated, NotMatched, Inserted) and to how many rows.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBAdtRow", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainAdtRowUpdate))]
public sealed class SetNBAdtRowCommand : NetBrainAdtCmdlet
{
    /// <summary><para type="description">The table's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The column values a row must have.</para></summary>
    [Parameter(Mandatory = true)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "A cmdlet parameter is set by PowerShell.")]
    public IDictionary Condition { get; set; } = null!;

    /// <summary><para type="description">The column values to set.</para></summary>
    [Parameter(Mandatory = true)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "A cmdlet parameter is set by PowerShell.")]
    public IDictionary Value { get; set; } = null!;

    /// <summary><para type="description">Inserts a row when none matches.</para></summary>
    [Parameter]
    public SwitchParameter InsertIfNotMatched { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string id = Id;
        if (Adt("Set-NBAdtRow") is not { } adt || !ShouldProcess(id, "Update matching rows")) return;
        Dictionary<string, object?> condition = ReadRow(Condition), values = ReadRow(Value);
        bool insert = InsertIfNotMatched;
        _ = TryWrite(ct => adt.UpdateRowsAsync(id, condition, values, insert, ct), id);
    }
}
