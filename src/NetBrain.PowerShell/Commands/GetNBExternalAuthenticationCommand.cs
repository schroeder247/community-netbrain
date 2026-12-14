// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Services;
using Community.NetBrain.Users;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets an external authentication configuration: an AD or LDAP server, its groups and mappings (R12.3 and later).</para>
/// <para type="description">NetBrain answers one configuration by its alias and has no call that lists them. Its documented path is misspelled (ExternalAuthtication); the command sends that path and, if the server does not serve it, the corrected one.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBExternalAuthentication")]
[OutputType(typeof(NetBrainExternalAuthentication))]
public sealed class GetNBExternalAuthenticationCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The configuration's alias.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Alias")]
    public string Name { get; set; } = string.Empty;

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Get-NBExternalAuthentication") is not { } r12) return;
        string name = Name;
        NetBrainExternalAuthenticationClient client = r12.ExternalAuthentication;
        _ = TryWrite(async ct => await client.GetAsync(name, ct).ConfigureAwait(false)
            ?? throw new NetBrainApiException(NetBrainApiErrorKind.NotFound, "NetBrain has no external authentication named '" + name + "'."), name);
    }
}
