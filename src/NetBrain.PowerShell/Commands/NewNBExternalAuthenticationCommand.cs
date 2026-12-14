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
/// <para type="synopsis">Creates an external authentication configuration: an AD or LDAP server NetBrain signs users in against (R12.3 and later).</para>
/// <para type="description">Find the server's groups first with Find-NBExternalGroup. -Credential is the account NetBrain connects as, -TestCredential an account it tests the configuration with; both are taken as PSCredential and never written out.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBExternalAuthentication", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class NewNBExternalAuthenticationCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The configuration's alias.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [Alias("Alias")]
    public string Name { get; set; } = string.Empty;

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

    /// <summary><para type="description">The description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">Whether the configuration is in use; -Enabled:$false saves it unused.</para></summary>
    [Parameter]
    public SwitchParameter Enabled { get; set; }

    /// <summary><para type="description">The server's user groups NetBrain admits, with what their members get: groups from Find-NBExternalGroup, or hashtables such as @{ Name = 'NetOps'; Path = 'cn=NetOps,ou=Groups,dc=example,dc=com'; SystemRoles = 'systemAdmin'; IsSystemAdmin = $true; Tenants = @{ Id = '...'; Roles = 'tenantAdmin' } }.</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainExternalGroup))]
    public NetBrainExternalGroup[]? Group { get; set; }

    /// <summary><para type="description">Which server attribute fills each account field.</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainExternalAttributeMapping))]
    public NetBrainExternalAttributeMapping[]? AttributeMapping { get; set; }

    /// <summary><para type="description">An account of the server for NetBrain to test the configuration with.</para></summary>
    [Parameter]
    public PSCredential? TestCredential { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Require<NetBrainR12Service>("New-NBExternalAuthentication") is not { } r12) return;
        if (!ShouldProcess(Name, "Create external authentication on " + Address)) return;
        NetBrainExternalAuthentication configuration = new()
        {
            Alias = Name,
            Description = Description,
            Type = Type,
            Enabled = !MyInvocation.BoundParameters.ContainsKey(nameof(Enabled)) || Enabled.IsPresent,
            Server = new NetBrainExternalServer
            {
                Address = Address,
                Port = Port ?? (ConnectType == NetBrainExternalConnectType.Ssl ? 636 : 389),
                ConnectType = ConnectType,
                ConnectName = Credential.UserName,
                ConnectPassword = Credential.GetNetworkCredential().Password,
                GroupRoot = GroupRoot,
                UserRoot = UserRoot,
                Groups = Group,
                AttributeMappings = AttributeMapping,
            },
        };
        string? testUser = TestCredential?.UserName, testPassword = TestCredential?.GetNetworkCredential().Password;
        NetBrainExternalAuthenticationClient client = r12.ExternalAuthentication;
        _ = TryRun(ct => client.SetAsync(configuration, testUser, testPassword, ct), Name);
    }
}
