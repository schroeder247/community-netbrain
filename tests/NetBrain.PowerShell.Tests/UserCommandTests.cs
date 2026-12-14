// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Security;
using Community.NetBrain.Users;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class UserCommandTests
{
    [Fact]
    public async Task A_policy_s_site_paths_are_typed_as_text_and_sent_as_NetBrain_writes_them()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("New-NBDeviceAccessPolicy", await ConnectAsync(client));
        shell.AddParameter("Name", "Boston").AddParameter("Privilege", "ViewData").AddParameter("SitePath", new[] { "My Network/Boston/", "My Network/Denver" }).AddParameter("Confirm", false);

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("{\"name\":\"Boston\",\"privileges\":[1],\"scope\":{\"type\":1,\"items\":[{\"sitePath\":\"My Network/Boston\"},{\"sitePath\":\"My Network/Denver\"}]}}",
            server.Body("POST", "/V1/CMDB/DeviceAccessPolicy"));
    }

    [Fact]
    public async Task A_user_or_role_NetBrain_has_not_is_an_error_naming_it()
    {
        using ModuleServer server = new();
        server.Refuse("GET", "/V1/CMDB/Users", _ => true);
        server.Refuse("GET", "/V1/CMDB/Roles", _ => true);
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell user = Command("Get-NBUser", connection);
        user.AddParameter("Name", "ghost");
        using SmaPowerShell role = Command("Get-NBRole", connection);
        role.AddParameter("Name", "Superman");

        PSObject[] users = await InvokeAsync(user);
        PSObject[] roles = await InvokeAsync(role);

        Assert.Empty(users);
        Assert.Empty(roles);
        Assert.Contains("ghost", Assert.Single(user.Streams.Error).Exception.Message, StringComparison.Ordinal);
        Assert.Contains("Superman", Assert.Single(role.Streams.Error).Exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_new_account_s_expiry_is_sent_in_UTC()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("New-NBUser", await ConnectAsync(client));
        using SecureString password = new();
        foreach (char c in "Pa55word!") password.AppendChar(c);
        DateTime expires = new(2027, 1, 1, 8, 0, 0, DateTimeKind.Utc);
        shell.AddParameter("Name", "jdoe").AddParameter("Email", "jdoe@example.com").AddParameter("FirstName", "Jane").AddParameter("LastName", "Doe")
            .AddParameter("Password", password).AddParameter("SystemAdmin").AddParameter("DeactivatedTime", expires).AddParameter("Confirm", false);

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Contains("\"deactivatedTime\":\"2027-01-01T08:00:00Z\"", server.Body("POST", "/V1/CMDB/Users"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_session_s_address_time_and_duration_reach_the_pipeline_typed()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Users/DetailUsageReport", """
            "usageDetails":[{"IPAddress":"192.168.4.157","loginTime":"1/30/2019 12:28:05 PM","duration":"9h 40m 34s"}]
            """);
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        using SmaPowerShell shell = Command("Get-NBUserUsageReport", await ConnectAsync(client));
        shell.AddParameter("UserName", "jdoe");

        PSObject[] output = await InvokeAsync(shell);

        NetBrainUserSession session = Assert.IsType<NetBrainUserSession>(Assert.Single(output).BaseObject);
        Assert.Equal(System.Net.IPAddress.Parse("192.168.4.157"), session.IpAddress);
        Assert.Equal(new DateTimeOffset(2019, 1, 30, 12, 28, 5, TimeSpan.Zero), session.LoginTime);
        Assert.Equal(new TimeSpan(9, 40, 34), session.Duration);
    }
}
