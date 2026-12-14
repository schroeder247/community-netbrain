// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Aam;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets an AAM application path, by id or by the application's and path's names (R12.1 and later).</para>
/// <para type="description">By -Id, from the pipeline or as the first argument, or by -Application and -Name together. Writes the path with its source, destination, ports and options.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBAamPath", DefaultParameterSetName = "ById")]
[OutputType(typeof(NetBrainAamPath))]
public sealed class GetNBAamPathCommand : NetBrainAamCmdlet
{
    /// <summary><para type="description">The path's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "ById", ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The application's name.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "ByName")]
    public string Application { get; set; } = string.Empty;

    /// <summary><para type="description">The path's name.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "ByName")]
    public string Name { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Aam("Get-NBAamPath") is not { } aam) return;
        string id = Id, application = Application, name = Name;
        _ = ParameterSetName == "ByName" ? TryWrite(ct => aam.GetPathByNameAsync(application, name, ct), name) : TryWrite(ct => aam.GetPathAsync(id, ct), id);
    }
}
