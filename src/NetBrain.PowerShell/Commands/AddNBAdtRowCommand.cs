// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Adds rows to a manual ADT (R12.1 and later).</para>
/// <para type="description">Each row is a hashtable of column names and values; piped rows go together, in one call. Writes how many rows NetBrain added.</para>
/// </summary>
[Cmdlet(VerbsCommon.Add, "NBAdtRow", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(int))]
public sealed class AddNBAdtRowCommand : NetBrainAdtCmdlet
{
    private readonly List<Dictionary<string, object?>> _rows = [];

    /// <summary><para type="description">The table's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The rows: hashtables of column names and values.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ValueFromPipeline = true)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "A cmdlet parameter is set by PowerShell.")]
    public IDictionary[] Row { get; set; } = [];

    /// <inheritdoc/>
    protected override void ProcessRecord() => _rows.AddRange(Row.Select(ReadRow));

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        string id = Id;
        if (_rows.Count > 0 && Adt("Add-NBAdtRow") is { } adt && ShouldProcess(id, "Add " + _rows.Count + " rows"))
        {
            List<IReadOnlyDictionary<string, object?>> rows = [.. _rows];
            _ = TryWrite(ct => adt.AddRowsAsync(id, rows, ct), id);
        }
        base.EndProcessing();
    }
}
