// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Aam;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates an AAM application with the devices it runs on (R12.1 and later).</para>
/// <para type="description">-Device takes names (NetBrain's default weight, 10) or hashtables with DeviceName and Weight; names NetBrain does not know are ignored. When an application of that name exists, NetBrain answers it as it is, or with -Overwrite updates it, keeping its id.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBAamApplication", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainAamApplication))]
public sealed class NewNBAamApplicationCommand : NetBrainAamCmdlet
{
    /// <summary><para type="description">The application's name, unique in the domain.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The application's description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">The devices: names or hashtables with DeviceName and Weight.</para></summary>
    [Parameter]
    public object[]? Device { get; set; }

    /// <summary><para type="description">Updates an application of that name.</para></summary>
    [Parameter]
    public SwitchParameter Overwrite { get; set; }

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
        if (Aam("New-NBAamApplication") is not { } aam || !ShouldProcess(Name, "Create an AAM application")) return;
        bool overwrite = Overwrite;
        _ = TryWrite(ct => aam.CreateApplicationAsync(definition, overwrite, ct), Name);
    }
}
