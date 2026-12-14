// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Changes the user name and password NetBrain signs in to an API server with (8.02 and later).</para>
/// <para type="description">Names the API server by its name in the current domain, or takes it from Get-NBApiServer through the pipeline (its ServerName).</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBApiServerCredential", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBApiServerCredentialCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The API server's name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string ServerName { get; set; } = string.Empty;

    /// <summary><para type="description">The new user name and password.</para></summary>
    [Parameter(Mandatory = true, Position = 1)]
    [Credential]
    public PSCredential Credential { get; set; } = null!;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string server = ServerName;
        if (!ShouldProcess(server, "Change the API server's credential")) return;
        string username = Credential.UserName, password = Credential.GetNetworkCredential().Password;
        _ = TryRun(ct => Service.ApiServers.UpdateCredentialAsync(server, username, password, ct), server);
    }
}
