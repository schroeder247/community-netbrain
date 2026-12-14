// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes an AAM application (R12.1 and later).</para>
/// <para type="description">Takes applications from Get-NBAamApplication through the pipeline (their Id); asks for confirmation first. Remove-NBAamPath deletes paths alone.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBAamApplication", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBAamApplicationCommand : NetBrainAamCmdlet
{
    /// <summary><para type="description">The application's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string id = Id;
        if (Aam("Remove-NBAamApplication") is not { } aam || !ShouldProcess(id, "Delete the AAM application")) return;
        _ = TryRun(ct => aam.DeleteApplicationAsync(id, ct), id);
    }
}
