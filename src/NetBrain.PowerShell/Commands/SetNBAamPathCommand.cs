// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Aam;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Updates an AAM application path (R12.1 and later).</para>
/// <para type="description">Sends the whole path: -Name, -Source and -Destination, and the ports, protocol, group and options to keep.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBAamPath", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainAamPath))]
public sealed class SetNBAamPathCommand : NetBrainAamPathCmdlet
{
    /// <summary><para type="description">The path's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainAamPathDefinition path;
        try
        {
            path = Definition;
        }
        catch (PSArgumentException e)
        {
            WriteError(new ErrorRecord(e, "BadOption", ErrorCategory.InvalidArgument, Option));
            return;
        }
        string id = Id;
        if (Aam("Set-NBAamPath") is not { } aam || !ShouldProcess(id, "Update the path")) return;
        _ = TryWrite(ct => aam.UpdatePathAsync(id, path, ct), id);
    }
}
