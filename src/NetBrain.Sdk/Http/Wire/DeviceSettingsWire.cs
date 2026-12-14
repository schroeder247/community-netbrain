// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.DeviceSettings;

namespace Community.NetBrain.Http.Wire;

/// <summary>The shared device settings reads' reply: the devices found, and the names NetBrain found none for.</summary>
internal sealed class DeviceSettingsEnvelope : NetBrainEnvelope
{
    public List<DeviceSettingsWire>? ShareDeviceSettings { get; set; }

    public JsonElement? DeviceNotFound { get; set; }
}

internal sealed class DeviceSettingsWire
{
    public string? HostName { get; set; }

    [JsonPropertyName("ManageIp")]
    public string? ManageIp { get; set; }

    public string? ApplianceId { get; set; }

    public JsonElement? Locked { get; set; }

    [JsonPropertyName("Locked_manageIp")]
    public JsonElement? LockedManageIp { get; set; }

    [JsonPropertyName("Locked_applianceId")]
    public JsonElement? LockedApplianceId { get; set; }

    /// <summary>The third lock as every example names it.</summary>
    [JsonPropertyName("Locked_cli_snmp_api")]
    public JsonElement? LockedCliSnmpApi { get; set; }

    /// <summary>The third lock as the read tables name it.</summary>
    [JsonPropertyName("Locked_liveAccess")]
    public JsonElement? LockedLiveAccess { get; set; }

    public int? LiveStatus { get; set; }

    [JsonPropertyName("CLI_setting")]
    public CliSettingWire? Cli { get; set; }

    [JsonPropertyName("SNMP_setting")]
    public NetBrainSnmpSettings? Snmp { get; set; }

    [JsonPropertyName("API_setting")]
    public List<ApiSettingWire>? Api { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Rest { get; set; }

    public NetBrainDeviceSettings ToSettings() => new()
    {
        Hostname = HostName ?? string.Empty,
        ManagementIp = NetBrainValues.Address(ManageIp),
        FrontServer = ApplianceId,
        Locked = Flag(Locked),
        ManagementIpLocked = Flag(LockedManageIp),
        FrontServerLocked = Flag(LockedApplianceId),
        LiveAccessLocked = Flag(LockedCliSnmpApi) ?? Flag(LockedLiveAccess),
        LiveStatus = LiveStatus,
        Cli = Cli?.ToSettings(),
        Snmp = Snmp,
        ApiServers = Api is null ? null : [.. Api.Select(static a => new NetBrainApiServerAssignment { Plugin = a.Plugin ?? string.Empty, Server = a.Server?.Name, FrontServer = a.Server?.FrontServer })],
        AdditionalProperties = Rest is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Rest),
    };

    /// <summary>A lock as a Boolean, whether NetBrain wrote it as one or as the string "true" or "false".</summary>
    private static bool? Flag(JsonElement? value) => value?.ValueKind switch
    {
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.String when bool.TryParse(value.Value.GetString(), out bool parsed) => parsed,
        _ => null,
    };
}

internal sealed class CliSettingWire
{
    public JsonElement? Mode { get; set; }

    [JsonPropertyName("access_mode")]
    public JsonElement? AccessMode { get; set; }

    [JsonPropertyName("access_mode_port")]
    public int? Port { get; set; }

    [JsonPropertyName("CLI_credential_username")]
    public string? Username { get; set; }

    [JsonPropertyName("privilege_username")]
    public string? PrivilegeUsername { get; set; }

    [JsonPropertyName("Telnet_Proxy_Id")]
    public string? TelnetProxyId { get; set; }

    [JsonPropertyName("Telnet_Proxy_Id_For_Smart_CLI")]
    public string? SmartCliTelnetProxyId { get; set; }

    [JsonPropertyName("prompt_settings")]
    public PromptSettingsWire? Prompts { get; set; }

    /// <summary>NetBrain's spelling (<c>advenced</c>).</summary>
    [JsonPropertyName("advenced_setting")]
    public AdvancedSettingWire? Advanced { get; set; }

    public NetBrainCliSettings ToSettings() => new()
    {
        Mode = Text(Mode),
        AccessMode = Text(AccessMode),
        Port = Port,
        Username = Username,
        PrivilegeUsername = PrivilegeUsername,
        TelnetProxyId = TelnetProxyId,
        SmartCliTelnetProxyId = SmartCliTelnetProxyId,
        NonPrivilegePrompt = Prompts?.NonPrivilegePrompt,
        PrivilegePrompt = Prompts?.PrivilegePrompt,
        LoginPromptUsername = Prompts?.LoginPromptUsername,
        LoginPromptPassword = Prompts?.LoginPromptPassword,
        PrivilegeLoginPrompt = Prompts?.PrivilegeLoginPrompt ?? Prompts?.PrivilegeLoginPromptUsername,
        PrivilegePasswordPrompt = Prompts?.PrivilegePasswordPrompt,
        ForceTimeout = Advanced?.ForceTimeout,
        CheckSshFingerprint = Advanced?.SshKey?.CheckSshFingerprint,
        SshFingerprintKey = Advanced?.SshKey?.SshFingerprintKey,
    };

    /// <summary>The mode or protocol as NetBrain words it; a number as its digits.</summary>
    private static string? Text(JsonElement? value) => value?.ValueKind switch
    {
        JsonValueKind.String => value.Value.GetString(),
        JsonValueKind.Number => value.Value.GetRawText(),
        _ => null,
    };
}

internal sealed class PromptSettingsWire
{
    [JsonPropertyName("non_privilege_prompt")]
    public string? NonPrivilegePrompt { get; set; }

    [JsonPropertyName("privilege_prompt")]
    public string? PrivilegePrompt { get; set; }

    [JsonPropertyName("login_prompt_username")]
    public string? LoginPromptUsername { get; set; }

    [JsonPropertyName("login_prompt_password")]
    public string? LoginPromptPassword { get; set; }

    [JsonPropertyName("privilege_login_prompt")]
    public string? PrivilegeLoginPrompt { get; set; }

    /// <summary>The read tables' name for <see cref="PrivilegeLoginPrompt"/>.</summary>
    [JsonPropertyName("privilege_login_prompt_username")]
    public string? PrivilegeLoginPromptUsername { get; set; }

    [JsonPropertyName("privilege_password_prompt")]
    public string? PrivilegePasswordPrompt { get; set; }
}

internal sealed class AdvancedSettingWire
{
    public int? ForceTimeout { get; set; }

    [JsonPropertyName("SSH_key_setting")]
    public SshKeySettingWire? SshKey { get; set; }
}

internal sealed class SshKeySettingWire
{
    [JsonPropertyName("checkSSHFingerprint")]
    public bool? CheckSshFingerprint { get; set; }

    [JsonPropertyName("SSHFingerprintKey")]
    public string? SshFingerprintKey { get; set; }
}

internal sealed class ApiSettingWire
{
    [JsonPropertyName("API_plugin")]
    public string? Plugin { get; set; }

    [JsonPropertyName("API_server")]
    public ApiServerWire? Server { get; set; }
}

internal sealed class ApiServerWire
{
    public string? Name { get; set; }

    [JsonPropertyName("front_server")]
    public string? FrontServer { get; set; }
}

internal sealed record BasicSettingsRequest(
    [property: JsonPropertyName("HostName")] string? HostName,
    [property: JsonPropertyName("ManageIp")] string? ManageIp,
    [property: JsonPropertyName("ApplianceId")] string? ApplianceId,
    [property: JsonPropertyName("Locked")] bool? Locked,
    [property: JsonPropertyName("Locked_manageIp")] bool? LockedManageIp,
    [property: JsonPropertyName("Locked_applianceId")] bool? LockedApplianceId,
    [property: JsonPropertyName("Locked_cli_snmp_api")] bool? LockedCliSnmpApi,
    [property: JsonPropertyName("LiveStatus")] int? LiveStatus);

internal sealed record CliSettingsRequest(
    [property: JsonPropertyName("HostName")] string? HostName,
    [property: JsonPropertyName("ManageIp")] string? ManageIp,
    [property: JsonPropertyName("CLI_setting")] CliSettingRequest Cli);

internal sealed record CliSettingRequest(
    [property: JsonPropertyName("mode")] NetBrainCliMode? Mode,
    [property: JsonPropertyName("access_mode")] NetBrainCliAccessMode? AccessMode,
    [property: JsonPropertyName("access_mode_port")] int? Port,
    [property: JsonPropertyName("CLI_credential_username")] string? Username,
    [property: JsonPropertyName("CLI_credential_password")] string? Password,
    [property: JsonPropertyName("privilege_username")] string? PrivilegeUsername,
    [property: JsonPropertyName("privilege_password")] string? PrivilegePassword,
    [property: JsonPropertyName("Telnet_Proxy_Id")] string? TelnetProxyId,
    [property: JsonPropertyName("Telnet_Proxy_Id_For_Smart_CLI")] string? SmartCliTelnetProxyId,
    [property: JsonPropertyName("prompt_settings")] PromptSettingsRequest? Prompts,
    [property: JsonPropertyName("advenced_setting")] AdvancedSettingRequest? Advanced)
{
    public static CliSettingRequest From(NetBrainCliSettingsChange c)
    {
        PromptSettingsRequest? prompts = c.NonPrivilegePrompt is null && c.PrivilegePrompt is null && c.LoginPromptUsername is null
            && c.LoginPromptPassword is null && c.PrivilegeLoginPrompt is null && c.PrivilegePasswordPrompt is null ? null
            : new(c.NonPrivilegePrompt, c.PrivilegePrompt, c.LoginPromptUsername, c.LoginPromptPassword, c.PrivilegeLoginPrompt, c.PrivilegePasswordPrompt);
        AdvancedSettingRequest? advanced = c.ForceTimeout is null && c.CheckSshFingerprint is null && c.SshFingerprintKey is null ? null
            : new(c.ForceTimeout, c.CheckSshFingerprint is null && c.SshFingerprintKey is null ? null : new(c.CheckSshFingerprint, c.SshFingerprintKey));
        return new(c.Mode, c.AccessMode, c.Port, c.Username, c.Password, c.PrivilegeUsername, c.PrivilegePassword, c.TelnetProxyId, c.SmartCliTelnetProxyId, prompts, advanced);
    }
}

internal sealed record PromptSettingsRequest(
    [property: JsonPropertyName("non_privilege_prompt")] string? NonPrivilegePrompt,
    [property: JsonPropertyName("privilege_prompt")] string? PrivilegePrompt,
    [property: JsonPropertyName("login_prompt_username")] string? LoginPromptUsername,
    [property: JsonPropertyName("login_prompt_password")] string? LoginPromptPassword,
    [property: JsonPropertyName("privilege_login_prompt")] string? PrivilegeLoginPrompt,
    [property: JsonPropertyName("privilege_password_prompt")] string? PrivilegePasswordPrompt);

internal sealed record AdvancedSettingRequest(
    [property: JsonPropertyName("ForceTimeout")] int? ForceTimeout,
    [property: JsonPropertyName("SSH_key_setting")] SshKeySettingRequest? SshKey);

internal sealed record SshKeySettingRequest(
    [property: JsonPropertyName("checkSSHFingerprint")] bool? CheckSshFingerprint,
    [property: JsonPropertyName("SSHFingerprintKey")] string? SshFingerprintKey);

internal sealed record SnmpSettingsRequest(
    [property: JsonPropertyName("HostName")] string? HostName,
    [property: JsonPropertyName("ManageIp")] string? ManageIp,
    [property: JsonPropertyName("SNMP_setting")] NetBrainSnmpSettings Snmp);

internal sealed record ApiServerSettingsRequest(
    [property: JsonPropertyName("HostName")] string? HostName,
    [property: JsonPropertyName("ManageIp")] string? ManageIp,
    [property: JsonPropertyName("API_setting")] IReadOnlyList<ApiSettingRequest> Api);

internal sealed record ApiSettingRequest(
    [property: JsonPropertyName("API_plugin")] string Plugin,
    [property: JsonPropertyName("API_server")] ApiServerNameRequest Server);

internal sealed record ApiServerNameRequest
{
    /// <summary>Written even when null: NetBrain's example sends <c>"name": null</c> to take a plugin's server away.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
