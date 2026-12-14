// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Net;
using Community.NetBrain.DeviceSettings;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Changes how NetBrain reaches a device's CLI: mode, protocol, port, credentials, jump boxes, prompts and time-out.</para>
/// <para type="description">Names the device by hostname (or takes devices from Get-NBDevice through the pipeline) or by management IP. Only what is given is sent. Credentials are PSCredentials (Get-Credential). -Prompt takes the prompts by name: @{ NonPrivilege = 'R1>'; Privilege = 'R1#'; LoginUsername = 'Username:'; LoginPassword = 'Password:'; PrivilegeLogin = 'User:'; PrivilegePassword = 'Password:' }.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBDeviceCliSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBDeviceCliSettingCommand : NetBrainDeviceSettingCmdlet
{
    /// <summary><para type="description">How NetBrain reaches the CLI: DirectAccess or ViaOtherDevice.</para></summary>
    [Parameter]
    public NetBrainCliMode? Mode { get; set; }

    /// <summary><para type="description">The protocol: Telnet, Ssh or SshPublicKey.</para></summary>
    [Parameter]
    public NetBrainCliAccessMode? AccessMode { get; set; }

    /// <summary><para type="description">The port.</para></summary>
    [Parameter]
    [ValidateRange(1, 65535)]
    public int? Port { get; set; }

    /// <summary><para type="description">The CLI user name and password.</para></summary>
    [Parameter]
    [Credential]
    public PSCredential? Credential { get; set; }

    /// <summary><para type="description">The privileged (enable) user name and password.</para></summary>
    [Parameter]
    [Credential]
    public PSCredential? PrivilegeCredential { get; set; }

    /// <summary><para type="description">The jump box the CLI is reached through.</para></summary>
    [Parameter]
    public string? TelnetProxy { get; set; }

    /// <summary><para type="description">The jump box Smart CLI uses.</para></summary>
    [Parameter]
    public string? SmartCliTelnetProxy { get; set; }

    /// <summary><para type="description">The prompts by name: NonPrivilege, Privilege, LoginUsername, LoginPassword, PrivilegeLogin and PrivilegePassword.</para></summary>
    [Parameter]
    public IDictionary? Prompt { get; set; }

    /// <summary><para type="description">The CLI's forced time-out, in NetBrain's unit (its example sends 600).</para></summary>
    [Parameter]
    public int? ForceTimeout { get; set; }

    /// <summary><para type="description">Checks the SSH key's fingerprint; -CheckSshFingerprint:$false stops checking it.</para></summary>
    [Parameter]
    public SwitchParameter CheckSshFingerprint { get; set; }

    /// <summary><para type="description">The SSH key's fingerprint.</para></summary>
    [Parameter]
    public string? SshFingerprintKey { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainDeviceKey device = Device;
        if (!ShouldProcess(device.ToString(), "Change CLI settings")) return;
        Dictionary<string, string?> prompts = new(StringComparer.OrdinalIgnoreCase);
        foreach (DictionaryEntry entry in Prompt ?? new Hashtable())
        {
            string key = LanguagePrimitives.ConvertTo<string>(entry.Key);
            if (!Known(key))
                throw new PSArgumentException("-Prompt takes NonPrivilege, Privilege, LoginUsername, LoginPassword, PrivilegeLogin and PrivilegePassword, not '" + key + "'.", nameof(Prompt));
            prompts[key] = LanguagePrimitives.ConvertTo<string>(entry.Value);
        }
        NetBrainCliSettingsChange change = new()
        {
            Mode = Mode,
            AccessMode = AccessMode,
            Port = Port,
            Username = Credential?.UserName,
            Password = Credential is null ? null : new NetworkCredential(string.Empty, Credential.Password).Password,
            PrivilegeUsername = PrivilegeCredential?.UserName,
            PrivilegePassword = PrivilegeCredential is null ? null : new NetworkCredential(string.Empty, PrivilegeCredential.Password).Password,
            TelnetProxyId = TelnetProxy,
            SmartCliTelnetProxyId = SmartCliTelnetProxy,
            NonPrivilegePrompt = prompts.GetValueOrDefault("NonPrivilege"),
            PrivilegePrompt = prompts.GetValueOrDefault("Privilege"),
            LoginPromptUsername = prompts.GetValueOrDefault("LoginUsername"),
            LoginPromptPassword = prompts.GetValueOrDefault("LoginPassword"),
            PrivilegeLoginPrompt = prompts.GetValueOrDefault("PrivilegeLogin"),
            PrivilegePasswordPrompt = prompts.GetValueOrDefault("PrivilegePassword"),
            ForceTimeout = ForceTimeout,
            CheckSshFingerprint = Given(nameof(CheckSshFingerprint), CheckSshFingerprint),
            SshFingerprintKey = SshFingerprintKey,
        };
        NetBrainSharedDeviceSettingsClient settings = Service.SharedDeviceSettings;
        _ = TryRun(ct => settings.UpdateCliAsync(device, change, ct), device.ToString());
    }

    private static bool Known(string key) =>
        new[] { "NonPrivilege", "Privilege", "LoginUsername", "LoginPassword", "PrivilegeLogin", "PrivilegePassword" }.Contains(key, StringComparer.OrdinalIgnoreCase);
}
