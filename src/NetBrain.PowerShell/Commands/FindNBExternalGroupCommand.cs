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
/// <para type="synopsis">Finds the user groups of an AD or LDAP server, through NetBrain (R12.3 and later).</para>
/// <para type="description">The server need not be configured in NetBrain yet. Groups stream as NetBrain pages them. -Credential is taken as a PSCredential and never written out.</para>
/// </summary>
[Cmdlet(VerbsCommon.Find, "NBExternalGroup")]
[OutputType(typeof(NetBrainExternalGroupMatch))]
public sealed class FindNBExternalGroupCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">Only groups matching this; all when left out.</para></summary>
    [Parameter(Position = 0)]
    public string? Keyword { get; set; }

    /// <summary><para type="description">ActiveDirectory or Ldap.</para></summary>
    [Parameter(Mandatory = true)]
    [ValidateSet(nameof(NetBrainAuthenticationType.ActiveDirectory), nameof(NetBrainAuthenticationType.Ldap))]
    public NetBrainAuthenticationType Type { get; set; }

    /// <summary><para type="description">The server's address, such as ldap.example.com/dc=example,dc=com.</para></summary>
    [Parameter(Mandatory = true)]
    public string Address { get; set; } = string.Empty;

    /// <summary><para type="description">The account NetBrain connects as and its password.</para></summary>
    [Parameter(Mandatory = true)]
    public PSCredential Credential { get; set; } = PSCredential.Empty;

    /// <summary><para type="description">The server's port; 389, or 636 with -ConnectType Ssl, when left out.</para></summary>
    [Parameter]
    public int? Port { get; set; }

    /// <summary><para type="description">Regular or Ssl.</para></summary>
    [Parameter]
    public NetBrainExternalConnectType ConnectType { get; set; } = NetBrainExternalConnectType.Regular;

    /// <summary><para type="description">The organizational unit the user groups are in.</para></summary>
    [Parameter]
    public string? GroupRoot { get; set; }

    /// <summary><para type="description">The organizational unit the user accounts are in.</para></summary>
    [Parameter]
    public string? UserRoot { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Find-NBExternalGroup") is not { } r12) return;
        NetBrainExternalServer server = new()
        {
            Address = Address,
            Port = Port ?? (ConnectType == NetBrainExternalConnectType.Ssl ? 636 : 389),
            ConnectType = ConnectType,
            ConnectName = Credential.UserName,
            ConnectPassword = Credential.GetNetworkCredential().Password,
            GroupRoot = GroupRoot,
            UserRoot = UserRoot,
        };
        NetBrainAuthenticationType type = Type;
        string? keyword = Keyword;
        NetBrainExternalAuthenticationClient client = r12.ExternalAuthentication;
        _ = TryStream(ct => client.EnumerateGroupsAsync(type, server, keyword, ct), Address);
    }
}
