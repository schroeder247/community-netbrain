// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.DeviceSettings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class DeviceSettingsTests
{
    private const string Settings = "/V1/CMDB/SharedDeviceSettings";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string Device(string hostname) => "{\"HostName\":\"" + hostname + "\",\"ManageIp\":\"10.0.0.1\",\"ApplianceId\":\"fs1\",\"LiveStatus\":1}";

    private static (HttpStatusCode, string) Devices(IEnumerable<string> hostnames, string? notFound = null) =>
        FakeNetBrain.Ok("\"shareDeviceSettings\":[" + string.Join(",", hostnames.Select(Device)) + "]" + (notFound is null ? string.Empty : ",\"deviceNotFound\":[\"" + notFound + "\"]"));

    private static int Skip(FakeNetBrain.Recorded call) => int.Parse(Assert.Single(call.QueryValues("skip")), System.Globalization.CultureInfo.InvariantCulture);

    [Fact]
    public async Task Every_device_s_settings_are_read_with_CLI_labels_SNMP_communities_API_servers_and_either_lock_spelling()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Settings, _ => FakeNetBrain.Ok("""
            "shareDeviceSettings":[{"HostName":"US-BOS-R1","ManageIp":"10.8.1.51","ApplianceId":"netbrainfs","Locked":"false","Locked_manageIp":true,
              "Locked_applianceId":false,"Locked_cli_snmp_api":true,"LiveStatus":1,
              "CLI_setting":{"mode":"Direct Access","access_mode":"SSH","access_mode_port":22,"CLI_credential_username":"netbrain","privilege_username":"",
                "prompt_settings":{"privilege_prompt":"US-BOS-R1#","privilege_login_prompt_username":"User:"},
                "advenced_setting":{"ForceTimeout":600,"SSH_key_setting":{"checkSSHFingerprint":false,"SSHFingerprintKey":""}}},
              "SNMP_setting":{"roString":"public","rwString":"private","snmpPort":161,"snmpVersion":2,"retrieve_CPU":"1.3.6.1","UseCustomizedManagementIp":false,"v3":""},
              "API_setting":[{"API_plugin":"ServiceNow API Adapter","API_server":{"name":"ServiceNow1750","front_server":"fs2"}}]},
              {"HostName":"US-BOS-R2","ManageIp":"","Locked_liveAccess":false,
              "SNMP_setting":{"UseCustomizedManagementIp":true,"CustomizedManagementIp":{"ManageIp":"10.8.2.53","LiveStatus":1}}},
              {"HostName":"US-BOS-R3","SNMP_setting":{"CustomizedManagementIp":{"ManageIp":"n/a"}}}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        List<NetBrainDeviceSettings> all = [];
        await foreach (NetBrainDeviceSettings s in (await client.GetServiceAsync(Ct)).SharedDeviceSettings.EnumerateAsync(cancellationToken: Ct)) all.Add(s);

        NetBrainDeviceSettings r1 = all[0];
        Assert.Equal(("US-BOS-R1", IPAddress.Parse("10.8.1.51"), "netbrainfs", 1), (r1.Hostname, r1.ManagementIp, r1.FrontServer, r1.LiveStatus));
        Assert.Equal((false, true, false, true), (r1.Locked, r1.ManagementIpLocked, r1.FrontServerLocked, r1.LiveAccessLocked));
        Assert.Equal(("Direct Access", "SSH", 22, "netbrain"), (r1.Cli!.Mode, r1.Cli.AccessMode, r1.Cli.Port, r1.Cli.Username));
        Assert.Equal(("US-BOS-R1#", "User:", 600, false), (r1.Cli.PrivilegePrompt, r1.Cli.PrivilegeLoginPrompt, r1.Cli.ForceTimeout, r1.Cli.CheckSshFingerprint));
        Assert.Equal(("public", "private", 161, 2, "1.3.6.1"), (r1.Snmp!.ReadCommunity, r1.Snmp.WriteCommunity, r1.Snmp.Port, r1.Snmp.Version, r1.Snmp.RetrieveCpuOid));
        Assert.DoesNotContain("public", r1.Snmp.ToString(), StringComparison.Ordinal);
        NetBrainApiServerAssignment api = Assert.Single(r1.ApiServers!);
        Assert.Equal(("ServiceNow API Adapter", "ServiceNow1750", "fs2"), (api.Plugin, api.Server, api.FrontServer));
        Assert.Equal(false, all[1].LiveAccessLocked);
        Assert.Equal(((IPAddress?)null, IPAddress.Parse("10.8.2.53")), (all[1].ManagementIp, all[1].Snmp!.CustomizedManagementIp!.ManagementIp));
        Assert.Null(all[2].Snmp!.CustomizedManagementIp!.ManagementIp);
        FakeNetBrain.Recorded call = Assert.Single(fake.Calls("GET", Settings));
        Assert.Equal((0, "100"), (Skip(call), call.QueryValues("limit")[0]));
    }

    [Fact]
    public async Task Without_names_the_domain_s_devices_are_paged_until_a_short_page()
    {
        using FakeNetBrain fake = new();
        string[] domain = [.. Enumerable.Range(1, 130).Select(i => "dev" + i)];
        fake.On("GET", Settings + "/SNMPSetting", call => Devices(domain.Skip(Skip(call)).Take(100)));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        int count = 0;
        await foreach (NetBrainDeviceSettings _ in (await client.GetServiceAsync(Ct)).SharedDeviceSettings.EnumerateAsync(new() { Section = NetBrainDeviceSettingsSection.Snmp }, Ct)) count++;

        Assert.Equal(130, count);
        Assert.Equal([0, 100], fake.Calls("GET", Settings + "/SNMPSetting").Select(Skip));
    }

    [Fact]
    public async Task Named_devices_are_asked_for_by_hostname_then_by_IP_and_unknown_names_are_logged_and_end_the_paging()
    {
        FakeLogCollector collector = new();
        using ILoggerFactory logging = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(new FakeLoggerProvider(collector)));
        using FakeNetBrain fake = new();
        fake.On("GET", Settings + "/CLISetting", call => call.QueryValues("hostname") is { Count: > 0 }
            ? Devices(["core1", "core2"], notFound: "nosuch")
            : Devices(["edge9"]));
        await using NetBrainClient client = fake.Builder(logging).WithServiceVersion(NetBrainServiceVersion.R12).Build();

        List<string> names = [];
        await foreach (NetBrainDeviceSettings s in (await client.GetServiceAsync(Ct)).SharedDeviceSettings.EnumerateAsync(
            new() { Section = NetBrainDeviceSettingsSection.Cli, Hostnames = ["core1", "core2", "nosuch"], ManagementIps = [IPAddress.Parse("10.9.9.9")] }, Ct)) names.Add(s.Hostname);

        Assert.Equal(["core1", "core2", "edge9"], names);
        IReadOnlyList<FakeNetBrain.Recorded> calls = fake.Calls("GET", Settings + "/CLISetting");
        Assert.Equal(2, calls.Count);
        Assert.Equal(["core1", "core2", "nosuch"], calls[0].QueryValues("hostname"));
        Assert.Equal(["10.9.9.9"], calls[1].QueryValues("ip"));
        Assert.Contains(collector.GetSnapshot(), r => r.Id.Id == 1600 && r.Message.Contains("nosuch", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_CLI_change_is_sent_flat_with_its_numbers_and_password_and_never_printed()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", Settings + "/CLISetting", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainCliSettingsChange change = new()
        {
            Mode = NetBrainCliMode.DirectAccess,
            AccessMode = NetBrainCliAccessMode.Ssh,
            Port = 22,
            Username = "netbrain",
            Password = "s3cret",
            PrivilegePrompt = "R1#",
            ForceTimeout = 600,
        };

        await (await client.GetServiceAsync(Ct)).SharedDeviceSettings.UpdateCliAsync(NetBrainDeviceKey.ByHostname("CP-SW1"), change, Ct);

        Assert.Equal("{\"HostName\":\"CP-SW1\",\"CLI_setting\":{\"mode\":0,\"access_mode\":1,\"access_mode_port\":22,\"CLI_credential_username\":\"netbrain\","
            + "\"CLI_credential_password\":\"s3cret\",\"prompt_settings\":{\"privilege_prompt\":\"R1#\"},\"advenced_setting\":{\"ForceTimeout\":600}}}",
            fake.Calls("PUT", Settings + "/CLISetting").Single().Body);
        Assert.DoesNotContain("s3cret", change.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_SNMP_change_sends_only_what_is_set_in_NetBrain_s_names_without_the_engine_id()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", Settings + "/SNMPSetting", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainSnmpSettings change = new()
        {
            ReadCommunity = "public",
            SnmpId = "engine-1",
            UseCustomizedManagementIp = true,
            CustomizedManagementIp = new() { ManagementIp = IPAddress.Parse("10.1.1.1"), ReadCommunity = "ro-2", LiveStatus = 1 },
        };

        await (await client.GetServiceAsync(Ct)).SharedDeviceSettings.UpdateSnmpAsync(new NetBrainDeviceKey { Hostname = "US-BOS-R1", ManagementIp = IPAddress.Parse("10.8.1.51") }, change, Ct);

        Assert.Equal("{\"HostName\":\"US-BOS-R1\",\"ManageIp\":\"10.8.1.51\",\"SNMP_setting\":{\"roString\":\"public\",\"UseCustomizedManagementIp\":true,"
            + "\"CustomizedManagementIp\":{\"ManageIp\":\"10.1.1.1\",\"LiveStatus\":1,\"ro\":\"ro-2\"}}}",
            fake.Calls("PUT", Settings + "/SNMPSetting").Single().Body);
        Assert.DoesNotContain("ro-2", change.CustomizedManagementIp.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Basic_settings_send_the_three_locks_and_API_servers_send_a_null_server_to_take_one_away()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", Settings + "/BasicSetting", _ => FakeNetBrain.Ok());
        fake.On("PUT", Settings + "/APIServerSetting", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainSharedDeviceSettingsClient settings = (await client.GetServiceAsync(Ct)).SharedDeviceSettings;

        await settings.UpdateBasicAsync(NetBrainDeviceKey.ByManagementIp(IPAddress.Parse("10.8.1.51")), new() { FrontServer = "fs2", ManagementIpLocked = true, LiveAccessLocked = false }, Ct);
        await settings.UpdateApiServersAsync(NetBrainDeviceKey.ByHostname("aws-vpc1"), [new() { Plugin = "AWS API", Server = "aws-prod" }, new() { Plugin = "Azure API", Server = null }], Ct);

        Assert.Equal("{\"ManageIp\":\"10.8.1.51\",\"ApplianceId\":\"fs2\",\"Locked_manageIp\":true,\"Locked_cli_snmp_api\":false}",
            fake.Calls("PUT", Settings + "/BasicSetting").Single().Body);
        Assert.Equal("{\"HostName\":\"aws-vpc1\",\"API_setting\":[{\"API_plugin\":\"AWS API\",\"API_server\":{\"name\":\"aws-prod\"}},{\"API_plugin\":\"Azure API\",\"API_server\":{\"name\":null}}]}",
            fake.Calls("PUT", Settings + "/APIServerSetting").Single().Body);
        await Assert.ThrowsAsync<ArgumentException>(() => settings.UpdateBasicAsync(new NetBrainDeviceKey { Hostname = " " }, new(), Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => settings.UpdateApiServersAsync(NetBrainDeviceKey.ByHostname("x"), [], Ct));
    }
}
