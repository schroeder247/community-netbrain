// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Net;
using System.Security;
using Community.NetBrain.DeviceSettings;
using Community.NetBrain.NetworkSettings;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// The base of New-NBNetworkSetting and Set-NBNetworkSetting: a setting's kind and alias, and the parameters of each
/// kind. A parameter given for a kind it does not belong to is refused, so nothing is dropped unseen.
/// </summary>
public abstract class NetBrainNetworkSettingCmdlet : NetBrainServerCmdlet
{
    private const NetBrainNetworkSettingKind Telnet = NetBrainNetworkSettingKind.TelnetLogin;
    private const NetBrainNetworkSettingKind Privilege = NetBrainNetworkSettingKind.PrivilegeLogin;
    private const NetBrainNetworkSettingKind Snmp = NetBrainNetworkSettingKind.Snmp;
    private const NetBrainNetworkSettingKind Jump = NetBrainNetworkSettingKind.JumpBox;
    private const NetBrainNetworkSettingKind Key = NetBrainNetworkSettingKind.PrivateKey;

    private static readonly Dictionary<string, NetBrainNetworkSettingKind[]> s_belongs = new(StringComparer.OrdinalIgnoreCase)
    {
        [nameof(Credential)] = [Telnet, Privilege, Jump],
        [nameof(UserName)] = [Telnet, Privilege, Jump],
        [nameof(CliMode)] = [Telnet],
        [nameof(KeyName)] = [Telnet, Jump, Key],
        [nameof(SnmpVersion)] = [Snmp],
        [nameof(ReadCommunity)] = [Snmp],
        [nameof(V3Credential)] = [Snmp],
        [nameof(V3AuthMode)] = [Snmp],
        [nameof(V3AuthProtocol)] = [Snmp],
        [nameof(V3EncryptProtocol)] = [Snmp],
        [nameof(V3EncryptPassword)] = [Snmp],
        [nameof(V3ContextName)] = [Snmp],
        [nameof(IpAddress)] = [Jump],
        [nameof(AccessMode)] = [Jump],
        [nameof(Port)] = [Jump],
        [nameof(Prompt)] = [Jump],
        [nameof(TelnetCommand)] = [Jump],
        [nameof(SshCommand)] = [Jump],
        [nameof(QuitCommand)] = [Jump],
        [nameof(KeyContent)] = [Key],
        [nameof(KeyPath)] = [Key],
        [nameof(Md5KeyContent)] = [Key],
        [nameof(Passphrase)] = [Key],
    };

    private protected NetBrainNetworkSettingCmdlet()
    {
    }

    /// <summary><para type="description">The kind: TelnetLogin, PrivilegeLogin, Snmp, JumpBox or PrivateKey.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public NetBrainNetworkSettingKind Kind { get; set; }

    /// <summary><para type="description">The setting's alias, which names it.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ValueFromPipelineByPropertyName = true)]
    [Alias("Name")]
    public string Alias { get; set; } = string.Empty;

    /// <summary><para type="description">The user name and password (TelnetLogin, PrivilegeLogin, JumpBox).</para></summary>
    [Parameter]
    [Credential]
    public PSCredential? Credential { get; set; }

    /// <summary><para type="description">The user name alone, its password left as it is (TelnetLogin, PrivilegeLogin, JumpBox).</para></summary>
    [Parameter]
    public string? UserName { get; set; }

    /// <summary><para type="description">How a Telnet/SSH login authenticates: Password or PublicKey (TelnetLogin).</para></summary>
    [Parameter]
    public NetBrainCliLoginMode? CliMode { get; set; }

    /// <summary><para type="description">The SSH key's name (TelnetLogin and JumpBox with a public key; PrivateKey's file name).</para></summary>
    [Parameter]
    public string? KeyName { get; set; }

    /// <summary><para type="description">The SNMP version: 1 for v1 and v2c, 3 for v3 (Snmp).</para></summary>
    [Parameter]
    [ValidateSet("1", "3")]
    public string? SnmpVersion { get; set; }

    /// <summary><para type="description">The read community string, v1 and v2c (Snmp).</para></summary>
    [Parameter]
    public SecureString? ReadCommunity { get; set; }

    /// <summary><para type="description">The SNMPv3 user name and authentication password (Snmp).</para></summary>
    [Parameter]
    [Credential]
    public PSCredential? V3Credential { get; set; }

    /// <summary><para type="description">The SNMPv3 security level: NoAuthNoPriv, AuthNoPriv or AuthPriv (Snmp).</para></summary>
    [Parameter]
    public NetBrainSnmpV3AuthMode? V3AuthMode { get; set; }

    /// <summary><para type="description">The SNMPv3 authentication protocol: Md5 or Sha (Snmp).</para></summary>
    [Parameter]
    public NetBrainSnmpV3AuthProtocol? V3AuthProtocol { get; set; }

    /// <summary><para type="description">The SNMPv3 privacy protocol: Des, Aes, Aes192 or Aes256 (Snmp).</para></summary>
    [Parameter]
    public NetBrainSnmpV3EncryptProtocol? V3EncryptProtocol { get; set; }

    /// <summary><para type="description">The SNMPv3 privacy password (Snmp).</para></summary>
    [Parameter]
    public SecureString? V3EncryptPassword { get; set; }

    /// <summary><para type="description">The SNMPv3 context name (Snmp).</para></summary>
    [Parameter]
    public string? V3ContextName { get; set; }

    /// <summary><para type="description">The jump box's IP address (JumpBox).</para></summary>
    [Parameter]
    public IPAddress? IpAddress { get; set; }

    /// <summary><para type="description">The protocol from the front server to the jump box: Telnet, Ssh or SshPublicKey (JumpBox).</para></summary>
    [Parameter]
    public NetBrainCliAccessMode? AccessMode { get; set; }

    /// <summary><para type="description">The jump box's port (JumpBox).</para></summary>
    [Parameter]
    [ValidateRange(1, 65535)]
    public int? Port { get; set; }

    /// <summary><para type="description">The jump box's prompts by name: Login, Password, Command and YesNo (JumpBox).</para></summary>
    [Parameter]
    public IDictionary? Prompt { get; set; }

    /// <summary><para type="description">The command that reaches a device by Telnet, such as 'telnet $(IP) $(PORT)' (JumpBox).</para></summary>
    [Parameter]
    public string? TelnetCommand { get; set; }

    /// <summary><para type="description">The command that reaches a device by SSH, such as 'ssh -l $(USERNAME) -p $(PORT) $(IP)' (JumpBox).</para></summary>
    [Parameter]
    public string? SshCommand { get; set; }

    /// <summary><para type="description">The command that leaves the jump box (JumpBox).</para></summary>
    [Parameter]
    public string? QuitCommand { get; set; }

    /// <summary><para type="description">The key's content (PrivateKey); or -KeyPath.</para></summary>
    [Parameter]
    public SecureString? KeyContent { get; set; }

    /// <summary><para type="description">A file to read the key's content from (PrivateKey).</para></summary>
    [Parameter]
    public string? KeyPath { get; set; }

    /// <summary><para type="description">The MD5 digest of the key's content (PrivateKey).</para></summary>
    [Parameter]
    public string? Md5KeyContent { get; set; }

    /// <summary><para type="description">The key's passphrase (PrivateKey).</para></summary>
    [Parameter]
    public SecureString? Passphrase { get; set; }

    /// <summary>
    /// Answers the change the parameters make, or stops the command, writing why, when a parameter does not belong to
    /// the kind or two parameters say the same thing.
    /// </summary>
    private protected NetBrainNetworkSettingsChange BuildChange()
    {
        if (Kind == NetBrainNetworkSettingKind.FrontServer) Refuse("Front servers are not network settings this command adds or changes.");
        foreach (string name in MyInvocation.BoundParameters.Keys)
        {
            if (s_belongs.TryGetValue(name, out NetBrainNetworkSettingKind[]? kinds) && !kinds.Contains(Kind))
                Refuse("-" + name + " is for " + string.Join(", ", kinds) + ", not " + Kind + ".");
        }
        if (Credential is not null && UserName is not null) Refuse("Give -Credential or -UserName, not both.");
        if (KeyContent is not null && KeyPath is not null) Refuse("Give -KeyContent or -KeyPath, not both.");
        string? user = Credential?.UserName ?? UserName;
        string? password = Plain(Credential?.Password);
        return Kind switch
        {
            NetBrainNetworkSettingKind.TelnetLogin => new() { TelnetLogin = new() { Alias = Alias, UserName = user, Password = password, CliMode = CliMode, KeyName = KeyName } },
            NetBrainNetworkSettingKind.PrivilegeLogin => new() { PrivilegeLogin = new() { Alias = Alias, UserName = user, Password = password } },
            NetBrainNetworkSettingKind.Snmp => new()
            {
                Snmp = new()
                {
                    Alias = Alias,
                    Version = SnmpVersion is null ? null : int.Parse(SnmpVersion, System.Globalization.CultureInfo.InvariantCulture),
                    ReadCommunity = Plain(ReadCommunity),
                    V3 = V3Credential is null && V3AuthMode is null && V3AuthProtocol is null && V3EncryptProtocol is null && V3EncryptPassword is null && V3ContextName is null ? null : new()
                    {
                        UserName = V3Credential?.UserName,
                        AuthPassword = Plain(V3Credential?.Password),
                        AuthMode = V3AuthMode,
                        AuthProtocol = V3AuthProtocol,
                        EncryptProtocol = V3EncryptProtocol,
                        EncryptPassword = Plain(V3EncryptPassword),
                        ContextName = V3ContextName,
                    },
                },
            },
            NetBrainNetworkSettingKind.JumpBox => new() { JumpBox = JumpBox(user, password) },
            _ => new()
            {
                PrivateKey = new()
                {
                    Alias = Alias,
                    KeyName = KeyName,
                    KeyContent = KeyPath is null ? Plain(KeyContent) : File.ReadAllText(SessionState.Path.GetUnresolvedProviderPathFromPSPath(KeyPath)),
                    Md5KeyContent = Md5KeyContent,
                    Passphrase = Plain(Passphrase),
                },
            },
        };
    }

    private NetBrainJumpBox JumpBox(string? user, string? password)
    {
        Dictionary<string, string?> prompts = new(StringComparer.OrdinalIgnoreCase);
        foreach (DictionaryEntry entry in Prompt ?? new Hashtable())
        {
            string key = LanguagePrimitives.ConvertTo<string>(entry.Key);
            if (key is not { } k || !new[] { "Login", "Password", "Command", "YesNo" }.Contains(k, StringComparer.OrdinalIgnoreCase))
                Refuse("-Prompt takes Login, Password, Command and YesNo, not '" + key + "'.");
            prompts[key] = LanguagePrimitives.ConvertTo<string>(entry.Value);
        }
        return new()
        {
            Alias = Alias,
            IpAddress = IpAddress,
            Mode = AccessMode,
            Port = Port,
            UserName = user,
            Password = password,
            KeyName = KeyName,
            LoginPrompt = prompts.GetValueOrDefault("Login"),
            PasswordPrompt = prompts.GetValueOrDefault("Password"),
            CommandPrompt = prompts.GetValueOrDefault("Command"),
            YesNoPrompt = prompts.GetValueOrDefault("YesNo"),
            TelnetCommand = TelnetCommand,
            SshCommand = SshCommand,
            QuitCommand = QuitCommand,
        };
    }

    private void Refuse(string message) =>
        ThrowTerminatingError(new ErrorRecord(new PSArgumentException(message), "NetworkSettingParameter", ErrorCategory.InvalidArgument, Alias));

    private static string? Plain(SecureString? secret) => secret is null ? null : new NetworkCredential(string.Empty, secret).Password;
}
