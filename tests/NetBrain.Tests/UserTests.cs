// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using Community.NetBrain.Services;
using Community.NetBrain.Users;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class UserTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static JsonElement Json(string text)
    {
        using JsonDocument document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }

    [Fact]
    public async Task Users_are_read_from_UserData_with_their_tenants_codes_and_times()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Users", _ => FakeNetBrain.Ok("""
            "UserData":[{"username":"netops","email":"n@example.com","isSystemAdmin":false,"isUserManager":true,"status":4,"authenticationType":2,
              "creationTime":"2022-03-22T19:52:53.605Z","lastUpdateTime":"","deactivatedTime":"","badge":"x",
              "TenantAndRole":[{"tenantId":"t1","tenantName":"Initial Tenant","isAdmin":false,"canAddDomain":true,
                "domains":[{"id":"d1","name":"Production","roles":["Domain User","Portal Temp User"]}]}]}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainUser user = Assert.Single(await (await client.GetServiceAsync(Ct)).Users.GetAllAsync(Ct));

        Assert.Equal(("netops", false, true), (user.UserName, user.IsSystemAdmin, user.IsUserManager));
        Assert.Equal((NetBrainUserStatus.Deactivated, NetBrainAuthenticationType.Ldap), (user.Status, user.AuthenticationType));
        Assert.Equal(new DateTimeOffset(2022, 3, 22, 19, 52, 53, 605, TimeSpan.Zero), user.CreationTime);
        Assert.Null(user.LastUpdateTime);
        Assert.Null(user.DeactivatedTime);
        NetBrainUserTenant tenant = Assert.Single(user.Tenants);
        Assert.Equal(("Initial Tenant", true), (tenant.TenantName, tenant.CanAddDomain));
        Assert.Equal(["Domain User", "Portal Temp User"], Assert.Single(tenant.Domains).Roles);
        Assert.Equal("x", user.AdditionalProperties["badge"].GetString());
        Assert.Empty(fake.Calls("GET", "/V1/CMDB/Users").Single().Query);
    }

    [Fact]
    public async Task A_user_is_asked_for_by_name_and_server_and_one_NetBrain_says_does_not_exist_is_null()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Users", r => r.QueryValues("username").Single() == "ghost"
            ? FakeNetBrain.Refuse(791006, "user ghost does not exist.")
            : FakeNetBrain.Ok("\"UserData\":[{\"username\":\"NetOps\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainUsersClient users = (await client.GetServiceAsync(Ct)).Users;

        NetBrainUser? found = await users.FindAsync("netops", "AD", Ct);
        NetBrainUser? missing = await users.FindAsync("ghost", cancellationToken: Ct);

        Assert.Equal("NetOps", found?.UserName);
        Assert.Null(missing);
        NetBrainNotFoundException thrown = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => users.GetAsync("ghost", cancellationToken: Ct));
        Assert.Contains("ghost", thrown.Message, StringComparison.Ordinal);
        Assert.Equal("NetOps", (await users.GetAsync("netops", cancellationToken: Ct)).UserName);
        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/Users")[0];
        Assert.Equal(["netops"], call.QueryValues("username"));
        Assert.Equal(["AD"], call.QueryValues("authenticationServer"));
    }

    [Fact]
    public async Task A_new_user_is_sent_with_NetBrain_s_names_and_required_flags_and_its_password_is_never_printed()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Users", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainUserDefinition user = new()
        {
            UserName = "jdoe",
            Email = "jdoe@example.com",
            FirstName = "Jane",
            LastName = "Doe",
            Password = "Pa55word!",
            DeactivatedTime = new DateTimeOffset(2027, 1, 1, 9, 0, 0, TimeSpan.FromHours(1)),
            Tenants = [new NetBrainUserTenantAccess { TenantName = "Initial Tenant", Domains = [new NetBrainUserDomainAccess { DomainName = "Production", DomainRoles = ["domainAdmin"] }] }],
        };

        await (await client.GetServiceAsync(Ct)).Users.CreateAsync(user, Ct);

        JsonElement body = Json(fake.Calls("POST", "/V1/CMDB/Users").Single().Body);
        Assert.Equal(("jdoe", "Pa55word!", "Jane"), (body.GetProperty("username").GetString(), body.GetProperty("password").GetString(), body.GetProperty("firstName").GetString()));
        Assert.False(body.GetProperty("isSystemAdmin").GetBoolean());
        Assert.False(body.GetProperty("allowChangePassword").GetBoolean());
        JsonElement tenant = body.GetProperty("tenants")[0];
        Assert.Equal(("Initial Tenant", false), (tenant.GetProperty("tenantName").GetString(), tenant.GetProperty("isTenantAdmin").GetBoolean()));
        Assert.Equal("domainAdmin", tenant.GetProperty("domains")[0].GetProperty("domainRoles")[0].GetString());
        Assert.False(body.TryGetProperty("department", out _));
        Assert.Equal("2027-01-01T08:00:00Z", body.GetProperty("deactivatedTime").GetString());
        Assert.DoesNotContain("Pa55word!", user.ToString(), StringComparison.Ordinal);
        Assert.Contains("jdoe", user.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_change_sends_only_what_was_given_so_NetBrain_leaves_the_rest()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V1/CMDB/Users", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        await (await client.GetServiceAsync(Ct)).Users.UpdateAsync(new NetBrainUserDefinition { UserName = "jdoe", Email = "jdoe@example.com", FirstName = "Jane", LastName = "Doe", Department = "NOC", ExternalUserIdentity = "ignored" }, Ct);

        JsonElement body = Json(fake.Calls("PUT", "/V1/CMDB/Users").Single().Body);
        Assert.Equal("NOC", body.GetProperty("department").GetString());
        Assert.False(body.TryGetProperty("password", out _));
        Assert.False(body.TryGetProperty("isSystemAdmin", out _));
        Assert.False(body.TryGetProperty("allowChangePassword", out _));
        Assert.False(body.TryGetProperty("externalUserIdentity", out _));
        Assert.False(body.TryGetProperty("deactivatedTime", out _));
    }

    [Theory]
    [InlineData(NetBrainServiceVersion.V8)]
    [InlineData(NetBrainServiceVersion.R13)]
    public async Task A_user_is_deleted_by_name_and_server_in_the_path_as_NetBrain_s_examples_do(NetBrainServiceVersion version)
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/Users/j doe/AD Corp", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(version).Build();

        await (await client.GetServiceAsync(Ct)).Users.DeleteAsync("j doe", "AD Corp", Ct);

        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Users/j doe/AD Corp"));
        Assert.Empty(fake.Calls("GET", "/V1/CMDB/Users"));
    }

    [Fact]
    public async Task Without_a_server_a_local_account_is_looked_up_and_deleted_as_NetBrain_s_and_an_external_one_by_name_alone()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Users", call => FakeNetBrain.Ok("\"UserData\":[{\"username\":\"" + call.QueryValues("username")[0] + "\",\"authenticationType\":"
            + (call.QueryValues("username")[0] == "jdoe" ? "0" : "2") + "}]"));
        fake.On("DELETE", "/V1/CMDB/Users/jdoe/NetBrain", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/Users/ldapuser", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainUsersClient users = (await client.GetServiceAsync(Ct)).Users;

        await users.DeleteAsync("jdoe", cancellationToken: Ct);
        await users.DeleteAsync("ldapuser", cancellationToken: Ct);

        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Users/jdoe/NetBrain"));
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Users/ldapuser"));
        Assert.Empty(fake.Calls("DELETE", "/V1/CMDB/Users/jdoe"));
    }

    [Fact]
    public async Task Without_a_server_an_unknown_name_is_refused_and_a_shared_one_answers_NetBrain_s_refusal()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Users", call => call.QueryValues("username")[0] == "user1"
            ? FakeNetBrain.Refuse(792032, "There are users with the same name 'user1' in the system. You need to specify the authentication server.")
            : FakeNetBrain.Refuse(791006, "username nobody does not exist."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainUsersClient users = (await client.GetServiceAsync(Ct)).Users;

        await Assert.ThrowsAsync<NetBrainNotFoundException>(() => users.DeleteAsync("nobody", cancellationToken: Ct));
        NetBrainApiException shared = await Assert.ThrowsAsync<NetBrainApiException>(() => users.DeleteAsync("user1", cancellationToken: Ct));

        Assert.Equal(792032, shared.StatusCode);
        Assert.DoesNotContain(fake.Requests, r => r.Method == "DELETE");
    }

    [Fact]
    public async Task A_404_on_the_two_segment_path_sends_the_name_alone_as_7_1a1_and_8_0_document_it()
    {
        FakeLogCollector collector = new();
        using ILoggerFactory logging = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(new FakeLoggerProvider(collector)));
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/Users/jdoe/NetBrain", _ => (System.Net.HttpStatusCode.NotFound, "<html>Not Found</html>"));
        fake.On("DELETE", "/V1/CMDB/Users/jdoe", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder(logging).WithServiceVersion(NetBrainServiceVersion.V8).Build();

        await (await client.GetServiceAsync(Ct)).Users.DeleteAsync("jdoe", "NetBrain", Ct);

        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Users/jdoe"));
        Assert.Contains(collector.GetSnapshot(), r => r.Id.Id == 1301);
    }

    [Fact]
    public async Task The_summary_and_the_detail_report_use_their_own_paths_and_UTC_dates()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Users/UsageReport", _ => FakeNetBrain.Ok("""
            "usageReport":[{"username":"jdoe","ofLogins":51,"firstLoginTime":"1/15/2019 6:31:40 PM","totalOnlineTime":"99h 57m 37s","ofLoginFailureDueToSeatLicense":2}]
            """));
        fake.On("GET", "/V1/CMDB/Users/DetailUsageReport", _ => FakeNetBrain.Ok("""
            "usageDetails":[{"tenantName":"Initial Tenant","domainName":"Production","IPAddress":"192.0.2.7","duration":"2h 50m 25s","ofLoginFailureDueToSeatLicense":0}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainUsersClient users = (await client.GetServiceAsync(Ct)).Users;
        DateTimeOffset since = new(2026, 12, 1, 9, 30, 0, TimeSpan.FromHours(2));

        NetBrainUserUsage usage = Assert.Single(await users.GetUsageReportAsync(tenantId: "t1", since: since, cancellationToken: Ct));
        NetBrainUserSession session = Assert.Single(await users.GetUsageDetailsAsync("jdoe", "NetBrain", cancellationToken: Ct));

        Assert.Equal((51L, 2L, new TimeSpan(99, 57, 37)), (usage.Logins, usage.SeatLicenseFailures, usage.TotalOnlineTime));
        Assert.Equal(new DateTimeOffset(2019, 1, 15, 18, 31, 40, TimeSpan.Zero), usage.FirstLoginTime);
        Assert.Null(usage.LastLogoutTime);
        Assert.Equal((IPAddress.Parse("192.0.2.7"), new TimeSpan(2, 50, 25)), (session.IpAddress, session.Duration));
        FakeNetBrain.Recorded summary = fake.Calls("GET", "/V1/CMDB/Users/UsageReport").Single();
        Assert.Equal(["t1"], summary.QueryValues("tenantId"));
        Assert.Equal(["2026-12-01T07:30:00Z"], summary.QueryValues("fromDate"));
        Assert.Empty(summary.QueryValues("toDate"));
        FakeNetBrain.Recorded detail = fake.Calls("GET", "/V1/CMDB/Users/DetailUsageReport").Single();
        Assert.Equal(["jdoe"], detail.QueryValues("username"));
        Assert.Equal(["NetBrain"], detail.QueryValues("authenticationServer"));
    }

    [Fact]
    public async Task External_users_are_synchronized_from_R11_on_with_both_kinds_of_server_by_default()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Users/SyncExternalUsers", _ => FakeNetBrain.Ok());
        await using NetBrainClient v8 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        await using NetBrainClient r13 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainService old = await v8.GetServiceAsync(Ct);
        NetBrainR11Service modern = await r13.GetServiceAsync<NetBrainR11Service>(Ct);
        await modern.Users.SyncExternalUsersAsync(cancellationToken: Ct);
        await modern.Users.SyncExternalUsersAsync([NetBrainAuthenticationType.ActiveDirectory], Ct);

        Assert.IsNotType<NetBrainR11UsersClient>(old.Users);
        Assert.IsType<NetBrainR11UsersClient>(modern.Users);
        Assert.Equal(["{\"externalServerType\":[1,2]}", "{\"externalServerType\":[1]}"], fake.Calls("POST", "/V1/CMDB/Users/SyncExternalUsers").Select(r => r.Body));
        Assert.Empty(fake.Calls("POST", "/V1/CMDB/Users"));
    }

    [Fact]
    public async Task Usage_times_and_durations_are_read_in_the_pages_forms_and_empty_ones_are_none()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Users/UsageReport", _ => FakeNetBrain.Ok("""
            "usageReport":[{"username":"jdoe","firstLoginTime":"1/15/2019 6:31:40 PM","lastLogoutTime":"2/1/2019 1:38:42 AM","totalOnlineTime":"99h 57m 37s"},
              {"username":"idle","firstLoginTime":"","lastLogoutTime":null,"totalOnlineTime":""}]
            """));
        fake.On("GET", "/V1/CMDB/Users/DetailUsageReport", _ => FakeNetBrain.Ok("""
            "usageDetails":[{"IPAddress":"192.168.4.157","loginTime":"1/30/2019 12:28:05 PM","logoutTime":"1/30/2019 10:08:39 PM","duration":"9h 40m 34s"},
              {"IPAddress":"2001:db8::7","loginTime":"1/28/2019 1:51:50 PM","duration":"31m 2s"},
              {"IPAddress":"","loginTime":"","logoutTime":"","duration":""}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainUserClient jdoe = (await client.GetServiceAsync(Ct)).Users["jdoe"];

        IReadOnlyList<NetBrainUserUsage> usage = await (await client.GetServiceAsync(Ct)).Users.GetUsageReportAsync(cancellationToken: Ct);
        IReadOnlyList<NetBrainUserSession> sessions = await jdoe.GetUsageDetailsAsync(cancellationToken: Ct);

        Assert.Equal(new DateTimeOffset(2019, 2, 1, 1, 38, 42, TimeSpan.Zero), usage[0].LastLogoutTime);
        Assert.Equal(new TimeSpan(99, 57, 37), usage[0].TotalOnlineTime);
        Assert.Equal((null, null, null), (usage[1].FirstLoginTime, usage[1].LastLogoutTime, usage[1].TotalOnlineTime));
        Assert.Equal(IPAddress.Parse("192.168.4.157"), sessions[0].IpAddress);
        Assert.Equal(new DateTimeOffset(2019, 1, 30, 12, 28, 5, TimeSpan.Zero), sessions[0].LoginTime);
        Assert.Equal(new DateTimeOffset(2019, 1, 30, 22, 8, 39, TimeSpan.Zero), sessions[0].LogoutTime);
        Assert.Equal(new TimeSpan(9, 40, 34), sessions[0].Duration);
        Assert.Equal((IPAddress.Parse("2001:db8::7"), TimeSpan.FromSeconds(31 * 60 + 2)), (sessions[1].IpAddress, sessions[1].Duration));
        Assert.Null(sessions[1].LogoutTime);
        Assert.Equal((null, null, null, null), (sessions[2].IpAddress, sessions[2].LoginTime, sessions[2].LogoutTime, sessions[2].Duration));
        Assert.Equal(["jdoe"], fake.Calls("GET", "/V1/CMDB/Users/DetailUsageReport").Single().QueryValues("username"));
    }

    [Fact]
    public async Task An_account_s_expiry_is_read_as_a_moment_in_any_documented_form()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Users", _ => FakeNetBrain.Ok("""
            "UserData":[{"username":"a","deactivatedTime":"2027-01-01T00:00:00Z"},{"username":"b","deactivatedTime":"1/2/3000,12:00:00 AM"},{"username":"c","deactivatedTime":"string"}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        IReadOnlyList<NetBrainUser> users = await (await client.GetServiceAsync(Ct)).Users.GetAllAsync(Ct);

        Assert.Equal(new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero), users[0].DeactivatedTime);
        Assert.Equal(new DateTimeOffset(3000, 1, 2, 0, 0, 0, TimeSpan.Zero), users[1].DeactivatedTime);
        Assert.Null(users[2].DeactivatedTime);
    }

    [Fact]
    public async Task A_user_handle_makes_no_call_until_asked_and_then_sends_its_name()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Users", r => r.QueryValues("username") is ["ghost"]
            ? FakeNetBrain.Refuse(791006, "user ghost does not exist.")
            : FakeNetBrain.Ok("\"UserData\":[{\"username\":\"jdoe\",\"authenticationType\":0}]"));
        fake.On("DELETE", "/V1/CMDB/Users/jdoe/AD", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainUsersClient users = (await client.GetServiceAsync(Ct)).Users;
        int before = fake.Requests.Count;

        NetBrainUserClient jdoe = users["jdoe"];
        NetBrainUserClient ghost = users["ghost"];

        Assert.Equal(before, fake.Requests.Count);
        Assert.Equal(("jdoe", "jdoe"), (jdoe.UserName, jdoe.ToString()));
        Assert.Throws<ArgumentException>(() => users[" "]);
        Assert.Equal("jdoe", (await jdoe.GetAsync("NetBrain", Ct)).UserName);
        Assert.Equal("jdoe", (await jdoe.FindAsync(cancellationToken: Ct))?.UserName);
        Assert.Null(await ghost.FindAsync(cancellationToken: Ct));
        await Assert.ThrowsAsync<NetBrainNotFoundException>(() => ghost.GetAsync(cancellationToken: Ct));
        await jdoe.DeleteAsync("AD", Ct);
        Assert.Equal(["NetBrain"], fake.Calls("GET", "/V1/CMDB/Users")[0].QueryValues("authenticationServer"));
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Users/jdoe/AD"));
    }
}
