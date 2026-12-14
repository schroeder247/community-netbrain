// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Adt;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the rows of a manual ADT as objects, by the table's id or path (R12.1 and later).</para>
/// <para type="description">Writes each row as NetBrain sends it, an object with a property per column.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBAdtRow", DefaultParameterSetName = "ById")]
[OutputType(typeof(PSObject))]
public sealed class GetNBAdtRowCommand : NetBrainAdtCmdlet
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
        if (Adt("Get-NBAdtRow") is not { } adt) return;
        string id = Id, path = Path;
        bool byPath = ParameterSetName == "ByPath";
        _ = TryWriteEach<object?>(async ct =>
        {
            NetBrainAdtTable table = byPath ? await adt.GetTableByPathAsync(path, ct).ConfigureAwait(false) : await adt.GetTableAsync(id, ct).ConfigureAwait(false);
            return [.. table.Rows.Select(NetBrainPowerShellJson.ToPowerShell)];
        }, target: byPath ? path : id);
    }
}
