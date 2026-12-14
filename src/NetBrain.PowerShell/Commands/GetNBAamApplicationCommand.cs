// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Aam;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets an AAM application with the devices it runs on, by id or name (R12.1 and later).</para>
/// <para type="description">By -Id, from the pipeline or as the first argument, or by -Name. Writes the application with its devices and their weights.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBAamApplication", DefaultParameterSetName = "ById")]
[OutputType(typeof(NetBrainAamApplication))]
public sealed class GetNBAamApplicationCommand : NetBrainAamCmdlet
{
    /// <summary><para type="description">The application's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ParameterSetName = "ById", ValueFromPipelineByPropertyName = true)]
    [Alias("ApplicationId")]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The application's name.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "ByName")]
    public string Name { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Aam("Get-NBAamApplication") is not { } aam) return;
        string id = Id, name = Name;
        _ = ParameterSetName == "ByName" ? TryWrite(ct => aam.GetApplicationByNameAsync(name, ct), name) : TryWrite(ct => aam.GetApplicationAsync(id, ct), id);
    }
}
