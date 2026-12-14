// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes a map.</para>
/// <para type="description">Asks for confirmation unless -Confirm:$false. Pipe a map from Invoke-NBTrigger: its MapUrl is taken as relative to the server.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBMap", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBMapCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The map's address, such as https://netbrain.example.com/map.html?t=…&amp;d=…&amp;id=….</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("MapUrl")]
    public Uri Url { get; set; } = null!;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Url.ToString(), "Delete map")) return;
        _ = TryRun(ct => Service.Maps.DeleteAsync(Url, ct), Url);
    }
}
