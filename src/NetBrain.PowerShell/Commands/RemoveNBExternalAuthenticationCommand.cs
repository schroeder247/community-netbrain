// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes an external authentication configuration (R12.3 and later).</para>
/// <para type="description">Asks for confirmation unless -Confirm:$false.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBExternalAuthentication", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBExternalAuthenticationCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The configuration's alias.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Alias")]
    public string Name { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Remove-NBExternalAuthentication") is not { } r12) return;
        if (!ShouldProcess(Name, "Delete external authentication")) return;
        string name = Name;
        NetBrainExternalAuthenticationClient client = r12.ExternalAuthentication;
        _ = TryRun(ct => client.DeleteAsync(name, ct), name);
    }
}
