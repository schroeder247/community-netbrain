// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.DeviceSettings;
using Community.NetBrain.NetworkSettings;

namespace Community.NetBrain.Http.Wire;

/// <summary>Add, Update and Delete Network Settings' body: at most one setting of each kind, each named by its alias.</summary>
internal sealed record NetworkSettingsRequest(
    TelnetInfoRequest? TelnetInfo,
    PrivilegeInfoRequest? PrivilegeInfo,
    SnmpInfoRequest? SnmpInfo,
    JumpBoxRequest? JumpBox,
    PrivateKeyRequest? PrivateKey)
{
    public static NetworkSettingsRequest From(NetBrainNetworkSettingsChange c) => new(
        c.TelnetLogin is { } t ? new(t.Alias, t.UserName, t.Password, t.CliMode, t.KeyName) : null,
        c.PrivilegeLogin is { } p ? new(p.Alias, p.UserName, p.Password) : null,
        c.Snmp is { } s ? new(s.Alias, s.Version, s.ReadCommunity, s.V3 is { } v
            ? new(v.AuthMode, v.AuthProtocol, v.EncryptProtocol, v.UserName, v.ContextName, v.AuthPassword, v.EncryptPassword) : null) : null,
        c.JumpBox is { } j ? new(j.Alias, j.IpAddress?.ToString(), j.Mode, j.Port, j.UserName, j.Password, j.KeyName, j.LoginPrompt, j.PasswordPrompt, j.CommandPrompt,
            j.YesNoPrompt, j.TelnetCommand, j.SshCommand, j.SpecialCommand, j.SpecialCommandPasswordPrompt, j.SpecialCommandPassword, j.SpecialCommandModePrompt, j.QuitCommand) : null,
        c.PrivateKey is { } k ? new(k.Alias, k.KeyName, k.Md5KeyContent, k.KeyContent, k.Passphrase) : null);

    /// <summary>Delete's body: the one setting named by alias.</summary>
    public static NetworkSettingsRequest Naming(NetBrainNetworkSettingKind kind, string alias) => kind switch
    {
        NetBrainNetworkSettingKind.TelnetLogin => new(new(alias, null, null, null, null), null, null, null, null),
        NetBrainNetworkSettingKind.PrivilegeLogin => new(null, new(alias, null, null), null, null, null),
        NetBrainNetworkSettingKind.Snmp => new(null, null, new(alias, null, null, null), null, null),
        NetBrainNetworkSettingKind.JumpBox => new(null, null, null, new(alias, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null), null),
        NetBrainNetworkSettingKind.PrivateKey => new(null, null, null, null, new(alias, null, null, null, null)),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Front servers are not network settings Delete Network Settings takes."),
    };
}

internal sealed record TelnetInfoRequest(string Alias, string? UserName, string? Password, NetBrainCliLoginMode? CliMode, string? KeyName);

internal sealed record PrivilegeInfoRequest(string Alias, string? UserName, string? Password);

internal sealed record SnmpInfoRequest(string Alias, int? SnmpVersion, string? RoString, SnmpV3Request? V3);

internal sealed record SnmpV3Request(
    NetBrainSnmpV3AuthMode? AuthMode,
    [property: JsonPropertyName("authPro")] NetBrainSnmpV3AuthProtocol? AuthProtocol,
    [property: JsonPropertyName("encryptPro")] NetBrainSnmpV3EncryptProtocol? EncryptProtocol,
    string? UserName,
    string? ContextName,
    string? AuthPassword,
    string? EncryptPassword);

internal sealed record JumpBoxRequest(
    string Alias,
    [property: JsonPropertyName("ipAddr")] string? IpAddress,
    NetBrainCliAccessMode? Mode,
    int? Port,
    string? UserName,
    string? Password,
    string? KeyName,
    string? LoginPrompt,
    string? PasswordPrompt,
    string? CommandPrompt,
    string? YesNoPrompt,
    string? TelnetCommand,
    [property: JsonPropertyName("SSHCommand")] string? SshCommand,
    [property: JsonPropertyName("cmd2")] string? SpecialCommand,
    [property: JsonPropertyName("cmd2PasswordPrompt")] string? SpecialCommandPasswordPrompt,
    [property: JsonPropertyName("cmd2Password")] string? SpecialCommandPassword,
    [property: JsonPropertyName("cmd2ModePrompt")] string? SpecialCommandModePrompt,
    [property: JsonPropertyName("quitCmd")] string? QuitCommand);

/// <summary>The passphrase is sent as <c>passwordPhrase</c>, as the examples and Get All write it; the tables say <c>passphrase</c>.</summary>
internal sealed record PrivateKeyRequest(
    string Alias,
    string? KeyName,
    string? Md5KeyContent,
    string? KeyContent,
    [property: JsonPropertyName("passwordPhrase")] string? Passphrase);

internal sealed record CliLoginCredentialRequest(
    [property: JsonPropertyName("username")] string UserName,
    string Password,
    bool? UpdateLockedSettings);

internal sealed class TelnetLoginsEnvelope : NetBrainEnvelope
{
    public List<JsonElement>? TelnetInfo { get; set; }
}

internal sealed class NetworkSettingsEnvelope : NetBrainEnvelope
{
    public JsonElement? Settings { get; set; }
}

internal sealed class NetworkSettingDevicesEnvelope : NetBrainEnvelope
{
    public List<JsonElement>? Devices { get; set; }

    public int? Index { get; set; }
}

internal sealed class TelnetLoginUsageEnvelope : NetBrainEnvelope
{
    public string? Alias { get; set; }

    public int? DeviceCount { get; set; }

    public List<NetBrainNetworkSettingDevice>? Devices { get; set; }

    public int? Index { get; set; }
}

/// <summary>Reads network settings from the shapes NetBrain lists them in, whatever the case of their names.</summary>
internal static class NetworkSettingReader
{
    /// <summary>The kinds Get All Network Settings lists, by the names it lists them under.</summary>
    public static readonly IReadOnlyDictionary<string, NetBrainNetworkSettingKind> Lists = new Dictionary<string, NetBrainNetworkSettingKind>(StringComparer.OrdinalIgnoreCase)
    {
        ["telnetInfo"] = NetBrainNetworkSettingKind.TelnetLogin,
        ["privilegeInfo"] = NetBrainNetworkSettingKind.PrivilegeLogin,
        ["snmpInfo"] = NetBrainNetworkSettingKind.Snmp,
        ["jumpbox"] = NetBrainNetworkSettingKind.JumpBox,
        ["sshPrivateKey"] = NetBrainNetworkSettingKind.PrivateKey,
        ["frontServer"] = NetBrainNetworkSettingKind.FrontServer,
    };

    private static readonly string[] s_named = ["alias", "ID", "userName", "username", "enableUserName", "deviceCount", "refCount", "cliMode", "snmpVersion", "keyName", "ipAddr", "port", "snmpPort"];

    // Read by hand, not by a contract: one record serves every kind of setting, and the kinds name the same field
    // differently (alias or name, userName or enableUserName, deviceCount or refCount, port or snmpPort).
    public static NetBrainNetworkSetting Read(NetBrainNetworkSettingKind kind, JsonElement item)
    {
        Dictionary<string, JsonElement> fields = new(StringComparer.OrdinalIgnoreCase);
        if (item.ValueKind == JsonValueKind.Object)
        {
            foreach (JsonProperty p in item.EnumerateObject()) fields[p.Name] = p.Value.Clone();
        }
        Dictionary<string, JsonElement> rest = new(fields, StringComparer.OrdinalIgnoreCase);
        foreach (string name in s_named) rest.Remove(name);
        return new NetBrainNetworkSetting
        {
            Kind = kind,
            Alias = Text(fields, "alias") ?? Text(fields, "name") ?? string.Empty,
            Id = Text(fields, "ID"),
            UserName = Text(fields, "userName") ?? Text(fields, "enableUserName"),
            DeviceCount = Number(fields, "deviceCount") ?? Number(fields, "refCount"),
            CliMode = (NetBrainCliLoginMode?)Number(fields, "cliMode"),
            SnmpVersion = Number(fields, "snmpVersion"),
            KeyName = Text(fields, "keyName"),
            IpAddress = NetBrainValues.Address(Text(fields, "ipAddr")),
            Port = Number(fields, "port") ?? Number(fields, "snmpPort"),
            AdditionalProperties = new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(rest),
        };
    }

    private static string? Text(Dictionary<string, JsonElement> fields, string name) =>
        fields.TryGetValue(name, out JsonElement v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static int? Number(Dictionary<string, JsonElement> fields, string name) =>
        fields.TryGetValue(name, out JsonElement v) && (v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int n)
            || v.ValueKind == JsonValueKind.String && int.TryParse(v.GetString(), System.Globalization.CultureInfo.InvariantCulture, out n)) ? n : null;
}
