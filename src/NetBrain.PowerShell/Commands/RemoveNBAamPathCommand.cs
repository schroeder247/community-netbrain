// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Aam;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes AAM application paths: one by id, or an application's paths by name (R12.1 and later).</para>
/// <para type="description">With -Application, deletes the paths named by -PathName, or every path of the application when -PathName is left out, and writes what NetBrain deleted.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBAamPath", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High, DefaultParameterSetName = "ById")]
[OutputType(typeof(NetBrainAamPathSelection))]
public sealed class RemoveNBAamPathCommand : NetBrainAamCmdlet
{
    /// <summary><para type="description">The path's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "ById", ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The application's name.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "ByApplication")]
    public string Application { get; set; } = string.Empty;

    /// <summary><para type="description">The paths' names; every path of the application when left out.</para></summary>
    [Parameter(ParameterSetName = "ByApplication")]
    public string[]? PathName { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Aam("Remove-NBAamPath") is not { } aam) return;
        if (ParameterSetName == "ByApplication")
        {
            string application = Application;
            string[] paths = PathName ?? [];
            if (!ShouldProcess(application, paths.Length == 0 ? "Delete every path of the application" : "Delete paths " + string.Join(", ", paths))) return;
            _ = TryWriteEach(ct => aam.DeletePathsInBatchAsync([new NetBrainAamPathSelection { Application = application, Paths = paths }], ct), target: application);
            return;
        }
        string id = Id;
        if (!ShouldProcess(id, "Delete the path")) return;
        _ = TryRun(ct => aam.DeletePathAsync(id, ct), id);
    }
}
