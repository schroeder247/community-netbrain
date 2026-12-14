// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Aam;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Updates an AAM application: its name, description and devices (R12.1 and later).</para>
/// <para type="description">Sends the whole application: devices left out are taken off it. NetBrain refuses a name another application has.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBAamApplication", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainAamApplication))]
public sealed class SetNBAamApplicationCommand : NetBrainAamCmdlet
{
    /// <summary><para type="description">The application's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The application's name.</para></summary>
    [Parameter(Mandatory = true, ValueFromPipelineByPropertyName = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The application's description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">The devices: names or hashtables with DeviceName and Weight.</para></summary>
    [Parameter]
    public object[]? Device { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainAamApplicationDefinition definition;
        try
        {
            definition = new() { Name = Name, Description = Description, RelatedDevices = [.. (Device ?? []).Select(ReadDevice)] };
        }
        catch (PSArgumentException e)
        {
            WriteError(new ErrorRecord(e, "BadDevice", ErrorCategory.InvalidArgument, Device));
            return;
        }
        string id = Id;
        if (Aam("Set-NBAamApplication") is not { } aam || !ShouldProcess(id, "Update the AAM application")) return;
        _ = TryWrite(ct => aam.UpdateApplicationAsync(id, definition, ct), id);
    }
}
