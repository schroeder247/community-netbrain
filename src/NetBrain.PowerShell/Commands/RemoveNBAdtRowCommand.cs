// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes the rows of a manual ADT that match a condition (R12.1 and later).</para>
/// <para type="description">-Condition is a hashtable of column names and values; rows with every one of them are deleted. Writes how many rows NetBrain deleted.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBAdtRow", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(int))]
public sealed class RemoveNBAdtRowCommand : NetBrainAdtCmdlet
{
    /// <summary><para type="description">The table's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The column values a row must have.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "A cmdlet parameter is set by PowerShell.")]
    public IDictionary Condition { get; set; } = null!;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string id = Id;
        if (Adt("Remove-NBAdtRow") is not { } adt || !ShouldProcess(id, "Delete matching rows")) return;
        Dictionary<string, object?> condition = ReadRow(Condition);
        _ = TryWrite(ct => adt.DeleteRowsAsync(id, condition, ct), id);
    }
}
