// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes a Network Definition (R12.3 and later).</para>
/// <para type="description">Takes definitions from Get-NBNetworkDefinition through the pipeline (their Id); asks for confirmation first.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBNetworkDefinition", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBNetworkDefinitionCommand : NetBrainR12Cmdlet
{
    /// <summary><para type="description">The definition's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R12("Remove-NBNetworkDefinition") is not { } r12) return;
        string id = Id;
        if (!ShouldProcess(id, "Delete the Network Definition")) return;
        _ = TryRun(ct => r12.NetworkDefinitions.DeleteAsync(id, ct), id);
    }
}
