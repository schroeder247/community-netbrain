// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Aam;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Adds a path to an AAM application (R12.1 and later).</para>
/// <para type="description">A path of the same name is left as it is unless -Overwrite. -Group makes the path multicast. Import-NBAamPath adds many paths, to many applications, in one call. Writes the path NetBrain answers.</para>
/// </summary>
[Cmdlet(VerbsCommon.Add, "NBAamPath", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainAamPath))]
public sealed class AddNBAamPathCommand : NetBrainAamPathCmdlet
{
    /// <summary><para type="description">The application's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Id")]
    public string ApplicationId { get; set; } = string.Empty;

    /// <summary><para type="description">Updates a path of the same name.</para></summary>
    [Parameter]
    public SwitchParameter Overwrite { get; set; }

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
        string applicationId = ApplicationId;
        if (Aam("Add-NBAamPath") is not { } aam || !ShouldProcess(applicationId, "Add path " + Name)) return;
        bool overwrite = Overwrite;
        _ = TryWriteEach(ct => aam.AddPathsAsync(applicationId, [path], overwrite, ct), target: applicationId);
    }
}
