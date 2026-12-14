// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.DeviceSettings;
using Community.NetBrain.NetworkSettings;
using Community.NetBrain.Services;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class NetworkSettingsTests
{
    private const string Settings = "/V1/CMDB/NetworkSettings";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static int? Index(FakeNetBrain.Recorded call) =>
        call.QueryValues("index") is [string i] ? int.Parse(i, System.Globalization.CultureInfo.InvariantCulture) : null;

    [Fact]
    public async Task Settings_of_several_kinds_are_added_in_one_body_in_NetBrain_s_names_and_their_secrets_never_printed()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Settings, _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainNetworkSettingsChange change = new()
        {
            TelnetLogin = new() { Alias = "core", UserName = "netbrain", Password = "t3lnet", CliMode = NetBrainCliLoginMode.Password },
            Snmp = new()
            {
                Alias = "v3-ro",
                Version = 3,
                V3 = new() { UserName = "peter", AuthMode = NetBrainSnmpV3AuthMode.AuthPriv, AuthProtocol = NetBrainSnmpV3AuthProtocol.Sha, AuthPassword = "auth-s3cret", EncryptProtocol = NetBrainSnmpV3EncryptProtocol.Aes256, EncryptPassword = "priv-s3cret" },
            },
            JumpBox = new() { Alias = "jb1", IpAddress = IPAddress.Parse("10.10.5.141"), Mode = NetBrainCliAccessMode.Ssh, Port = 22, UserName = "pliu", Password = "jb-s3cret", SshCommand = "ssh -l $(USERNAME) $(IP)", QuitCommand = "exit" },
            PrivateKey = new() { Alias = "rsa", KeyName = "RSA2048.ppk", KeyContent = "KEY-CONTENT", Passphrase = "phrase" },
        };

        await (await client.GetServiceAsync(Ct)).NetworkSettings.CreateAsync(change, Ct);

        Assert.Equal(
            "{\"telnetInfo\":{\"alias\":\"core\",\"userName\":\"netbrain\",\"password\":\"t3lnet\",\"cliMode\":0},"
            + "\"snmpInfo\":{\"alias\":\"v3-ro\",\"snmpVersion\":3,\"v3\":{\"authMode\":3,\"authPro\":2,\"encryptPro\":4,\"userName\":\"peter\",\"authPassword\":\"auth-s3cret\",\"encryptPassword\":\"priv-s3cret\"}},"
            + "\"jumpBox\":{\"alias\":\"jb1\",\"ipAddr\":\"10.10.5.141\",\"mode\":1,\"port\":22,\"userName\":\"pliu\",\"password\":\"jb-s3cret\",\"SSHCommand\":\"ssh -l $(USERNAME) $(IP)\",\"quitCmd\":\"exit\"},"
            + "\"privateKey\":{\"alias\":\"rsa\",\"keyName\":\"RSA2048.ppk\",\"keyContent\":\"KEY-CONTENT\",\"passwordPhrase\":\"phrase\"}}",
            fake.Calls("POST", Settings).Single().Body);
        string printed = change.TelnetLogin + " " + change.Snmp + " " + change.JumpBox + " " + change.PrivateKey;
        Assert.All(new[] { "t3lnet", "auth-s3cret", "priv-s3cret", "jb-s3cret", "KEY-CONTENT", "phrase" }, s => Assert.DoesNotContain(s, printed, StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_setting_is_deleted_by_alias_in_a_JSON_body_and_an_empty_or_alias_less_change_is_refused()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", Settings, _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainNetworkSettingsClient settings = (await client.GetServiceAsync(Ct)).NetworkSettings;

        await settings.DeleteAsync(NetBrainNetworkSettingKind.Snmp, "nb", Ct);

        Assert.Equal("{\"snmpInfo\":{\"alias\":\"nb\"}}", fake.Calls("DELETE", Settings).Single().Body);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => settings.DeleteAsync(NetBrainNetworkSettingKind.FrontServer, "fs1", Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => settings.UpdateAsync(new NetBrainNetworkSettingsChange(), Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => settings.UpdateAsync(new() { PrivilegeLogin = new() { Alias = " ", Password = "x" } }, Ct));
    }

    [Fact]
    public async Task Telnet_logins_are_listed_with_the_type_in_the_query_and_read_whatever_the_case_of_their_names()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Settings, _ => FakeNetBrain.Ok("""
            "telnetInfo":[{"alias":"Test1","userName":"netbrain","cliMode":2,"KeyName":"testKey","deviceCount":25},{"alias":"ROOT","username":"root","cliMode":0,"deviceCount":3},
              {"alias":"Later","cliMode":7},{"alias":"None"}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();

        IReadOnlyList<NetBrainNetworkSetting> logins = await (await client.GetServiceAsync<NetBrainR11Service>(Ct)).NetworkSettings.GetTelnetLoginsAsync(userName: "netbrain", cancellationToken: Ct);

        Assert.Equal(("Test1", "netbrain", 25, NetBrainCliLoginMode.PublicKey, "testKey"), (logins[0].Alias, logins[0].UserName, logins[0].DeviceCount, logins[0].CliMode, logins[0].KeyName));
        Assert.Equal(("ROOT", "root", NetBrainNetworkSettingKind.TelnetLogin), (logins[1].Alias, logins[1].UserName, logins[1].Kind));
        Assert.Equal([NetBrainCliLoginMode.PublicKey, NetBrainCliLoginMode.Password, (NetBrainCliLoginMode)7, null], logins.Select(l => l.CliMode));
        FakeNetBrain.Recorded call = fake.Calls("GET", Settings).Single();
        Assert.Equal(["telnetInfo"], call.QueryValues("type"));
        Assert.Equal(["netbrain"], call.QueryValues("userName"));
        Assert.Empty(fake.Calls("GET", Settings + "/telnetInfo"));
    }

    [Fact]
    public async Task The_devices_of_a_login_are_paged_from_the_index_NetBrain_answers_plus_one()
    {
        using FakeNetBrain fake = new();
        string[] all = [.. Enumerable.Range(1, 120).Select(i => "sw" + i)];
        fake.On("GET", Settings + "/Devices", call =>
        {
            int start = Index(call) is { } i ? i - 400 : 0;
            string[] page = [.. all.Skip(start).Take(100)];
            return FakeNetBrain.Ok("\"devices\":[" + string.Join(",", page.Select(h => "\"" + h + "\"")) + "],\"index\":" + (start + page.Length - 1 + 400));
        });
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        List<string> devices = [];
        await foreach (string d in (await client.GetServiceAsync<NetBrainR11Service>(Ct)).NetworkSettings.EnumerateDevicesAsync("nb", Ct)) devices.Add(d);

        Assert.Equal(all, devices);
        Assert.Equal([null, 500], fake.Calls("GET", Settings + "/Devices").Select(Index));
    }

    [Fact]
    public async Task A_login_s_usage_counts_its_devices_and_lists_them()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Settings + "/TelnetInfo/CheckDeviceCount", _ => FakeNetBrain.Ok("""
            "alias":"nb","deviceCount":3,"devices":[{"hostname":"ASA","vendor":"Cisco","model":"3560E","managementIp":"172.25.52.1"},{"hostname":"fw","vendor":"Juniper","model":"SRX","managementIp":"158.8.0.81"},
              {"hostname":"lab","managementIp":""}],"index":12
            """));
        fake.On("GET", Settings + "/TelnetInfo/RefreshDeviceCount", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR11NetworkSettingsClient settings = (await client.GetServiceAsync<NetBrainR11Service>(Ct)).NetworkSettings;

        await settings.RefreshTelnetLoginCountsAsync(Ct);
        NetBrainTelnetLoginUsage usage = await settings.GetTelnetLoginUsageAsync("nb", Ct);

        Assert.Equal(("nb", 3), (usage.Alias, usage.DeviceCount));
        Assert.Equal(("fw", "Juniper", IPAddress.Parse("158.8.0.81")), (usage.Devices[1].Hostname, usage.Devices[1].Vendor, usage.Devices[1].ManagementIp));
        Assert.Equal(("lab", (IPAddress?)null), (usage.Devices[2].Hostname, usage.Devices[2].ManagementIp));
        Assert.Single(fake.Calls("GET", Settings + "/TelnetInfo/RefreshDeviceCount"));
    }

    [Fact]
    public async Task Every_setting_is_listed_by_kind_from_the_settings_object_or_the_top_level()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Settings + "/All", _ => FakeNetBrain.Ok("""
            "settings":{"jumpbox":[{"ID":"Jumpbox","alias":"Jumpbox","ipAddr":"10.10.5.141","port":22,"mode":1,"password":"","refCount":0},{"alias":"Spare","ipAddr":""}],
              "snmpInfo":[{"ID":"nb","alias":"nb","snmpVersion":1,"roString":"","refCount":26}],
              "sshPrivateKey":[{"ID":"nopass","alias":"nopass","keyName":"RSA2048.ppk","refCount":0}],
              "privilegeInfo":[{"ID":"netbrain","alias":"netbrain","enableUserName":"admin","refCount":10}],
              "unknownKind":[{"alias":"x"}]}
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        IReadOnlyList<NetBrainNetworkSetting> all = await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).NetworkSettings.GetAllAsync(Ct);

        Assert.Equal([NetBrainNetworkSettingKind.JumpBox, NetBrainNetworkSettingKind.JumpBox, NetBrainNetworkSettingKind.Snmp, NetBrainNetworkSettingKind.PrivateKey, NetBrainNetworkSettingKind.PrivilegeLogin], all.Select(s => s.Kind));
        Assert.Equal((IPAddress.Parse("10.10.5.141"), 22, 0), (all[0].IpAddress, all[0].Port, all[0].DeviceCount));
        Assert.Null(all[1].IpAddress);
        Assert.Equal((1, 26), (all[2].SnmpVersion, all[2].DeviceCount));
        Assert.Equal("admin", all[4].UserName);
        Assert.True(all[0].AdditionalProperties.ContainsKey("mode"));
        Assert.Equal("JumpBox Jumpbox", all[0].ToString());
    }

    [Fact]
    public async Task A_CLI_login_password_is_changed_with_the_locked_settings_flag()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V3/CMDB/NetworkSettings/CLILoginCredential", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).NetworkSettings.UpdateCliLoginCredentialAsync("admin123", "adminpwd", true, Ct);

        Assert.Equal("{\"username\":\"admin123\",\"password\":\"adminpwd\",\"updateLockedSettings\":true}", fake.Calls("PUT", "/V3/CMDB/NetworkSettings/CLILoginCredential").Single().Body);
    }

    [Fact]
    public async Task Each_family_s_service_answers_its_own_network_settings_client()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient v8 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        await using NetBrainClient r11 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        await using NetBrainClient r13 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        Assert.IsType<NetBrainNetworkSettingsClient>((await v8.GetServiceAsync(Ct)).NetworkSettings);
        Assert.IsType<NetBrainR11NetworkSettingsClient>((await r11.GetServiceAsync(Ct)).NetworkSettings);
        Assert.IsType<NetBrainR12NetworkSettingsClient>((await r13.GetServiceAsync(Ct)).NetworkSettings);
    }

    [Fact]
    public async Task A_login_s_usage_is_paged_with_the_index_the_last_page_answered_unchanged()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Settings + "/TelnetInfo/CheckDeviceCount", call =>
        {
            bool first = Index(call) is null;
            string devices = string.Join(",", Enumerable.Range(first ? 0 : 100, first ? 100 : 1).Select(i => "{\"hostname\":\"r" + i + "\"}"));
            return FakeNetBrain.Ok("\"alias\":\"nb\",\"deviceCount\":101,\"devices\":[" + devices + "],\"index\":" + (first ? 100 : 101));
        });
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR11NetworkSettingsClient settings = (await client.GetServiceAsync<NetBrainR11Service>(Ct)).NetworkSettings;

        NetBrainTelnetLoginUsage usage = await settings.GetTelnetLoginUsageAsync("nb", Ct);

        Assert.Equal(101, usage.Devices.Count);
        Assert.Equal([null, 100], fake.Calls("GET", Settings + "/TelnetInfo/CheckDeviceCount").Select(Index));
    }
}
