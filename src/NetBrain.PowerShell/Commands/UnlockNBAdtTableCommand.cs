// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Security;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Unlocks a manual ADT (R12.1 and later).</para>
/// <para type="description">-Password is the lock's; not needed when the table was locked without one, or the user owns it or is a domain admin.</para>
/// </summary>
[Cmdlet(VerbsCommon.Unlock, "NBAdtTable", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class UnlockNBAdtTableCommand : NetBrainAdtCmdlet
{
    /// <summary><para type="description">The table's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The lock's password.</para></summary>
    [Parameter]
    public SecureString? Password { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string id = Id;
        if (Adt("Unlock-NBAdtTable") is not { } adt || !ShouldProcess(id, "Unlock the manual ADT")) return;
        string? password = Password is null ? null : new NetworkCredential(string.Empty, Password).Password;
        _ = TryRun(ct => adt.UnlockAsync(id, password, ct), id);
    }
}
