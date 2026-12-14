// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Changes a CLI account's password in every Telnet/SSH login that uses it (R12 and later).</para>
/// <para type="description">-Credential gives the account's user name and new password. Devices whose CLI and SNMP settings are locked keep the old password unless -IncludeLocked.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBCliLoginCredential", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class SetNBCliLoginCredentialCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The account's user name and new password.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Credential]
    public PSCredential Credential { get; set; } = PSCredential.Empty;

    /// <summary><para type="description">Changes devices whose CLI and SNMP settings are locked too.</para></summary>
    [Parameter]
    public SwitchParameter IncludeLocked { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string user = Credential.UserName;
        if (!ShouldProcess(user, "Change the CLI login password everywhere it is used" + (IncludeLocked ? ", locked devices included" : string.Empty))) return;
        if (Require<NetBrainR12Service>("Set-NBCliLoginCredential") is not { } r12) return;
        string password = new NetworkCredential(string.Empty, Credential.Password).Password;
        bool? locked = MyInvocation.BoundParameters.ContainsKey(nameof(IncludeLocked)) ? IncludeLocked.IsPresent : null;
        _ = TryRun(ct => r12.NetworkSettings.UpdateCliLoginCredentialAsync(user, password, locked, ct), user);
    }
}
