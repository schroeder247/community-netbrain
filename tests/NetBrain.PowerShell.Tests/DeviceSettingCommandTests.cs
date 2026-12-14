// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Security;
using System.Text.Json;
using Community.NetBrain.DeviceSettings;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class DeviceSettingCommandTests
{
    private const string Settings = "/V1/CMDB/SharedDeviceSettings";

    private static SecureString Secret(string text)
    {
        SecureString secret = new();
        foreach (char c in text) secret.AppendChar(c);
        secret.MakeReadOnly();
        return secret;
    }

    [Fact]
    public async Task Piped_hostnames_are_asked_for_in_one_call_and_the_settings_written()
    {
        using ModuleServer server = new();
        server.Answer("GET", Settings + "/SNMPSetting", "\"shareDeviceSettings\":[{\"HostName\":\"r1\",\"SNMP_setting\":{\"snmpVersion\":2}},{\"HostName\":\"r2\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Get-NBDeviceSetting", await ConnectAsync(client));
        shell.AddParameter("Section", "Snmp");

        PSObject[] output = await InvokeAsync(shell, "r1", "r2");

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal(["r1", "r2"], output.Select(o => ((NetBrainDeviceSettings)o.BaseObject).Hostname));
        ModuleCall call = Assert.Single(server.Calls("GET", Settings + "/SNMPSetting"));
        Assert.Contains("hostname=r1&hostname=r2", call.Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CLI_credentials_and_prompts_are_sent_and_a_switch_given_false_turns_the_check_off()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        using SmaPowerShell shell = Command("Set-NBDeviceCliSetting", await ConnectAsync(client));
        using SecureString password = Secret("s3cret");
        shell.AddParameter("Hostname", "R1").AddParameter("AccessMode", "Ssh").AddParameter("Credential", new PSCredential("netbrain", password))
            .AddParameter("Prompt", new Hashtable { ["privilege"] = "R1#" }).AddParameter("CheckSshFingerprint", new SwitchParameter(false));

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        JsonElement cli = JsonElement.Parse(server.Body("PUT", Settings + "/CLISetting")).GetProperty("CLI_setting");
        Assert.Equal((1, "netbrain", "s3cret"), (cli.GetProperty("access_mode").GetInt32(), cli.GetProperty("CLI_credential_username").GetString(), cli.GetProperty("CLI_credential_password").GetString()));
        Assert.Equal("R1#", cli.GetProperty("prompt_settings").GetProperty("privilege_prompt").GetString());
        Assert.False(cli.GetProperty("advenced_setting").GetProperty("SSH_key_setting").GetProperty("checkSSHFingerprint").GetBoolean());
        Assert.False(cli.TryGetProperty("mode", out _));
    }

    [Fact]
    public async Task An_unknown_prompt_name_is_refused_before_anything_is_sent()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Set-NBDeviceCliSetting", await ConnectAsync(client));
        shell.AddParameter("Hostname", "R1").AddParameter("Prompt", new Hashtable { ["Enable"] = "R1#" });

        await Assert.ThrowsAnyAsync<Exception>(async () => await InvokeAsync(shell));

        Assert.Empty(server.Calls("PUT", Settings + "/CLISetting"));
    }

    [Fact]
    public async Task SNMP_community_strings_are_taken_as_SecureStrings_and_the_device_by_management_IP()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        using SmaPowerShell shell = Command("Set-NBDeviceSnmpSetting", await ConnectAsync(client));
        using SecureString community = Secret("pub1ic");
        shell.AddParameter("ManagementIp", "10.8.1.51").AddParameter("Version", 2).AddParameter("ReadCommunity", community).AddParameter("UseCustomizedManagementIp");

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("{\"ManageIp\":\"10.8.1.51\",\"SNMP_setting\":{\"roString\":\"pub1ic\",\"snmpVersion\":2,\"UseCustomizedManagementIp\":true}}", server.Body("PUT", Settings + "/SNMPSetting"));
    }

    [Fact]
    public async Task An_API_server_needs_a_server_or_Clear_and_Clear_sends_a_null_server()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell neither = Command("Set-NBDeviceApiServer", connection);
        neither.AddParameter("Hostname", "aws-vpc1").AddParameter("Plugin", "AWS API");
        using SmaPowerShell clear = Command("Set-NBDeviceApiServer", connection);
        clear.AddParameter("Hostname", "aws-vpc1").AddParameter("Plugin", "AWS API").AddParameter("Clear");

        await Assert.ThrowsAnyAsync<Exception>(async () => await InvokeAsync(neither));
        await InvokeAsync(clear);

        Assert.Equal("{\"HostName\":\"aws-vpc1\",\"API_setting\":[{\"API_plugin\":\"AWS API\",\"API_server\":{\"name\":null}}]}", server.Body("PUT", Settings + "/APIServerSetting"));
    }

    [Fact]
    public async Task WhatIf_changes_no_basic_setting()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Set-NBDeviceBasicSetting", await ConnectAsync(client));
        shell.AddParameter("Hostname", "R1").AddParameter("FrontServer", "fs2").AddParameter("WhatIf");

        await InvokeAsync(shell);

        Assert.Empty(server.Requests);
    }
}
