// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Security;
using System.Text.Json;
using Community.NetBrain.NetworkSettings;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class NetworkSettingCommandTests
{
    private const string Settings = "/V1/CMDB/NetworkSettings";

    private const string All = """
        "settings":{"telnetInfo":[{"alias":"core","userName":"netbrain","cliMode":0,"refCount":10}],"snmpInfo":[{"alias":"ro-v2","snmpVersion":1,"refCount":26},{"alias":"v3-noc","snmpVersion":3,"refCount":4}]}
        """;

    private static SecureString Secret(string text)
    {
        SecureString secret = new();
        foreach (char c in text) secret.AppendChar(c);
        secret.MakeReadOnly();
        return secret;
    }

    [Fact]
    public async Task An_SNMPv3_credential_is_added_with_its_user_and_passwords_from_a_credential_and_a_SecureString()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        using SmaPowerShell shell = Command("New-NBNetworkSetting", await ConnectAsync(client));
        using SecureString auth = Secret("auth-pw");
        using SecureString priv = Secret("priv-pw");
        shell.AddParameter("Kind", "Snmp").AddParameter("Alias", "v3-noc").AddParameter("SnmpVersion", "3").AddParameter("V3Credential", new PSCredential("noc", auth))
            .AddParameter("V3AuthMode", "AuthPriv").AddParameter("V3AuthProtocol", "Sha").AddParameter("V3EncryptProtocol", "Aes").AddParameter("V3EncryptPassword", priv);

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("{\"snmpInfo\":{\"alias\":\"v3-noc\",\"snmpVersion\":3,\"v3\":{\"authMode\":3,\"authPro\":2,\"encryptPro\":2,\"userName\":\"noc\",\"authPassword\":\"auth-pw\",\"encryptPassword\":\"priv-pw\"}}}",
            server.Body("POST", Settings));
    }

    [Fact]
    public async Task A_parameter_of_another_kind_is_refused_before_anything_is_sent()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("New-NBNetworkSetting", await ConnectAsync(client));
        shell.AddParameter("Kind", "Snmp").AddParameter("Alias", "ro").AddParameter("IpAddress", "10.0.0.1");

        Exception refusal = await Assert.ThrowsAnyAsync<Exception>(async () => await InvokeAsync(shell));

        Assert.Contains("-IpAddress is for JumpBox, not Snmp", refusal.Message, StringComparison.Ordinal);
        Assert.Empty(server.Requests);
    }

    [Fact]
    public async Task A_private_key_is_read_from_its_file_and_its_passphrase_from_a_SecureString()
    {
        string path = Path.Combine(Path.GetTempPath(), "nb-key-" + Guid.NewGuid().ToString("N") + ".ppk");
        await File.WriteAllTextAsync(path, "PuTTY-User-Key-File-2: ssh-rsa", TestContext.Current.CancellationToken);
        try
        {
            using ModuleServer server = new();
            await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
            using SmaPowerShell shell = Command("Set-NBNetworkSetting", await ConnectAsync(client));
            using SecureString phrase = Secret("phrase");
            shell.AddParameter("Kind", "PrivateKey").AddParameter("Alias", "rsa").AddParameter("KeyPath", path).AddParameter("Passphrase", phrase);

            await InvokeAsync(shell);

            Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
            JsonElement key = JsonElement.Parse(server.Body("PUT", Settings)).GetProperty("privateKey");
            Assert.Equal(("rsa", "PuTTY-User-Key-File-2: ssh-rsa", "phrase"), (key.GetProperty("alias").GetString(), key.GetProperty("keyContent").GetString(), key.GetProperty("passwordPhrase").GetString()));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task From_R12_every_kind_is_listed_and_filtered_and_piped_settings_are_deleted_by_kind_and_alias()
    {
        using ModuleServer server = new();
        server.Answer("GET", Settings + "/All", All);
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell get = Command("Get-NBNetworkSetting", connection);
        get.AddParameter("Kind", "Snmp");
        using SmaPowerShell remove = Command("Remove-NBNetworkSetting", connection);
        remove.AddParameter("Confirm", false);

        PSObject[] snmp = await InvokeAsync(get);
        await InvokeAsync(remove, [.. snmp.Select(o => o.BaseObject)]);

        Assert.Equal(["ro-v2", "v3-noc"], snmp.Select(o => ((NetBrainNetworkSetting)o.BaseObject).Alias));
        Assert.False(remove.HadErrors, string.Join("; ", remove.Streams.Error));
        Assert.Equal(["{\"snmpInfo\":{\"alias\":\"ro-v2\"}}", "{\"snmpInfo\":{\"alias\":\"v3-noc\"}}"], server.Calls("DELETE", Settings).Select(c => c.Body));
    }

    [Fact]
    public async Task Before_R12_only_Telnet_logins_are_listed_and_another_kind_is_one_version_error()
    {
        using ModuleServer server = new();
        server.Answer("GET", Settings, "\"telnetInfo\":[{\"alias\":\"core\",\"userName\":\"netbrain\",\"deviceCount\":5}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R11);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell logins = Command("Get-NBNetworkSetting", connection);
        using SmaPowerShell snmp = Command("Get-NBNetworkSetting", connection);
        snmp.AddParameter("Kind", "Snmp");

        PSObject[] output = await InvokeAsync(logins);
        await InvokeAsync(snmp);

        Assert.Equal(("core", 5), (((NetBrainNetworkSetting)Assert.Single(output).BaseObject).Alias, ((NetBrainNetworkSetting)output[0].BaseObject).DeviceCount));
        Assert.Equal(NetBrainApiErrorKind.NotSupported, Assert.IsType<NetBrainApiException>(Assert.Single(snmp.Streams.Error).Exception).Kind);
        Assert.Single(server.Calls("GET", Settings));
    }

    [Fact]
    public async Task A_CLI_login_password_is_changed_everywhere_from_R12_locked_devices_included_when_asked()
    {
        using ModuleServer server = new();
        await using NetBrainClient r12 = Client(server, NetBrainServiceVersion.R12);
        await using NetBrainClient r11 = Client(server, NetBrainServiceVersion.R11);
        using SecureString password = Secret("n3w-pw");
        using SmaPowerShell change = Command("Set-NBCliLoginCredential", await ConnectAsync(r12));
        change.AddParameter("Credential", new PSCredential("admin123", password)).AddParameter("IncludeLocked").AddParameter("Confirm", false);
        using SmaPowerShell tooOld = Command("Set-NBCliLoginCredential", await ConnectAsync(r11));
        tooOld.AddParameter("Credential", new PSCredential("admin123", password)).AddParameter("Confirm", false);

        await InvokeAsync(change);
        await InvokeAsync(tooOld);

        Assert.Equal("{\"username\":\"admin123\",\"password\":\"n3w-pw\",\"updateLockedSettings\":true}", server.Body("PUT", "/V3/CMDB/NetworkSettings/CLILoginCredential"));
        Assert.Equal(NetBrainApiErrorKind.NotSupported, Assert.IsType<NetBrainApiException>(Assert.Single(tooOld.Streams.Error).Exception).Kind);
    }

    [Fact]
    public async Task The_devices_of_a_login_are_written_by_hostname()
    {
        using ModuleServer server = new();
        server.Answer("GET", Settings + "/Devices", "\"devices\":[\"US-BOS-R1\",\"US-BOS-R2\"],\"index\":2");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Get-NBNetworkSettingDevice", await ConnectAsync(client));
        shell.AddParameter("Alias", "core");

        PSObject[] output = await InvokeAsync(shell);

        Assert.Equal(["US-BOS-R1", "US-BOS-R2"], output.Select(o => (string)o.BaseObject));
    }

    [Fact]
    public async Task Get_NBNetworkSettingUsage_recounts_once_for_the_whole_pipeline_and_writes_each_login_s_devices()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/NetworkSettings/TelnetInfo/CheckDeviceCount", "\"deviceCount\":1,\"devices\":[{\"hostname\":\"core1\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell usage = Command("Get-NBNetworkSettingUsage", connection);
        usage.AddParameter("Refresh");

        PSObject[] logins = await InvokeAsync(usage, new PSObject(new { Alias = "ops" }), new PSObject(new { Alias = "lab" }));

        Assert.Equal(["ops", "lab"], logins.Select(l => ((NetBrainTelnetLoginUsage)l.BaseObject).Alias));
        Assert.Equal("core1", Assert.Single(((NetBrainTelnetLoginUsage)logins[0].BaseObject).Devices).Hostname);
        Assert.Single(server.Calls("GET", "/V1/CMDB/NetworkSettings/TelnetInfo/RefreshDeviceCount"));
        Assert.Equal(2, server.Calls("GET", "/V1/CMDB/NetworkSettings/TelnetInfo/CheckDeviceCount").Count);
    }
}
