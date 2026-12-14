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
/// <para type="synopsis">Changes an external authentication configuration (R12.3 and later).</para>
/// <para type="description">The configuration is read from the server, what is given replaces what it has, and the whole is saved back. Credentials are taken as PSCredential and never written out.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBExternalAuthentication", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBExternalAuthenticationCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The configuration's alias.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Alias")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The server's address.</para></summary>
    [Parameter]
    public string? Address { get; set; }

    /// <summary><para type="description">The account NetBrain connects as and its password.</para></summary>
    [Parameter]
    public PSCredential? Credential { get; set; }

    /// <summary><para type="description">The server's port.</para></summary>
    [Parameter]
    public int? Port { get; set; }

    /// <summary><para type="description">Regular or Ssl.</para></summary>
    [Parameter]
    public NetBrainExternalConnectType? ConnectType { get; set; }

    /// <summary><para type="description">The organizational unit the user groups are in.</para></summary>
    [Parameter]
    public string? GroupRoot { get; set; }

    /// <summary><para type="description">The organizational unit the user accounts are in.</para></summary>
    [Parameter]
    public string? UserRoot { get; set; }

    /// <summary><para type="description">The description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">Whether the configuration is in use: -Enabled or -Enabled:$false.</para></summary>
    [Parameter]
    public SwitchParameter Enabled { get; set; }

    /// <summary><para type="description">The server's user groups NetBrain admits from now on, as for New-NBExternalAuthentication.</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainExternalGroup))]
    public NetBrainExternalGroup[]? Group { get; set; }

    /// <summary><para type="description">Which server attribute fills each account field from now on.</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainExternalAttributeMapping))]
    public NetBrainExternalAttributeMapping[]? AttributeMapping { get; set; }

    /// <summary><para type="description">An account of the server for NetBrain to test the configuration with.</para></summary>
    [Parameter]
    public PSCredential? TestCredential { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("Set-NBExternalAuthentication") is not { } r12) return;
        if (!ShouldProcess(Name, "Update external authentication")) return;
        string name = Name;
        string? address = Address, groupRoot = GroupRoot, userRoot = UserRoot, description = Description;
        string? connectName = Credential?.UserName, connectPassword = Credential?.GetNetworkCredential().Password;
        string? testUser = TestCredential?.UserName, testPassword = TestCredential?.GetNetworkCredential().Password;
        int? port = Port;
        NetBrainExternalConnectType? connectType = ConnectType;
        bool? enabled = MyInvocation.BoundParameters.ContainsKey(nameof(Enabled)) ? Enabled.IsPresent : null;
        NetBrainExternalGroup[]? groups = Group;
        NetBrainExternalAttributeMapping[]? mappings = AttributeMapping;
        NetBrainExternalAuthenticationClient client = r12.ExternalAuthentication;
        _ = TryRun(async ct =>
        {
            NetBrainExternalAuthentication current = await client.GetAsync(name, ct).ConfigureAwait(false);
            NetBrainExternalServer server = current.Server with
            {
                Address = address ?? current.Server.Address,
                Port = port ?? current.Server.Port,
                ConnectType = connectType ?? current.Server.ConnectType,
                ConnectName = connectName ?? current.Server.ConnectName,
                ConnectPassword = connectPassword,
                GroupRoot = groupRoot ?? current.Server.GroupRoot,
                UserRoot = userRoot ?? current.Server.UserRoot,
                Groups = groups ?? current.Server.Groups,
                AttributeMappings = mappings ?? current.Server.AttributeMappings,
            };
            NetBrainExternalAuthentication changed = current with
            {
                Description = description ?? current.Description,
                Enabled = enabled ?? current.Enabled,
                Server = server,
            };
            await client.SetAsync(changed, testUser, testPassword, ct).ConfigureAwait(false);
        }, name);
    }
}
