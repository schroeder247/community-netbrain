// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Security;
using Community.NetBrain.Adt;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Locks a manual ADT against changes, with a password or without, or changes its lock (R12.1 and later).</para>
/// <para type="description">With -Password, unlocking takes it (unless the user owns the table or is a domain admin).</para>
/// </summary>
[Cmdlet(VerbsCommon.Lock, "NBAdtTable", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class LockNBAdtTableCommand : NetBrainAdtCmdlet
{
    /// <summary><para type="description">The table's id.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string Id { get; set; } = string.Empty;

    /// <summary><para type="description">The password unlocking takes; locked without one when left out.</para></summary>
    [Parameter]
    public SecureString? Password { get; set; }

    /// <summary><para type="description">The lock's note.</para></summary>
    [Parameter]
    public string? Annotation { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string id = Id;
        if (Adt("Lock-NBAdtTable") is not { } adt || !ShouldProcess(id, Password is null ? "Lock the manual ADT" : "Lock the manual ADT with a password")) return;
        NetBrainAdtLock settings = new() { Password = Password is null ? null : new NetworkCredential(string.Empty, Password).Password, Annotation = Annotation };
        _ = TryRun(ct => adt.LockAsync(id, settings, ct), id);
    }
}
