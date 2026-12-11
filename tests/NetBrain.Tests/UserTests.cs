// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.Services;
using Community.NetBrain.Users;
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
              "creationTime":"2022-03-22T19:52:53.605Z","lastUpdateTime":"","badge":"x",
              "TenantAndRole":[{"tenantId":"t1","tenantName":"Initial Tenant","isAdmin":false,"canAddDomain":true,
                "domains":[{"id":"d1","name":"Production","roles":["Domain User","Portal Temp User"]}]}]}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainUser user = Assert.Single(await (await client.GetServiceAsync(Ct)).Users.ListAsync(Ct));

        Assert.Equal(("netops", false, true), (user.UserName, user.IsSystemAdmin, user.IsUserManager));
        Assert.Equal((NetBrainUserStatus.Deactivated, NetBrainAuthenticationType.Ldap), (user.Status, user.AuthenticationType));
        Assert.Equal(new DateTimeOffset(2022, 3, 22, 19, 52, 53, 605, TimeSpan.Zero), user.CreationTime);
        Assert.Null(user.LastUpdateTime);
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

        NetBrainUser? found = await users.GetAsync("netops", "AD", Ct);
        NetBrainUser? missing = await users.GetAsync("ghost", cancellationToken: Ct);

        Assert.Equal("NetOps", found?.UserName);
        Assert.Null(missing);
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
        NetBrainUserDefinition user = new("jdoe", "jdoe@example.com", "Jane", "Doe")
        {
            Password = "Pa55word!",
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
        Assert.DoesNotContain("Pa55word!", user.ToString(), StringComparison.Ordinal);
        Assert.Contains("jdoe", user.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_change_sends_only_what_was_given_so_NetBrain_leaves_the_rest()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V1/CMDB/Users", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        await (await client.GetServiceAsync(Ct)).Users.UpdateAsync(new NetBrainUserDefinition("jdoe", "jdoe@example.com", "Jane", "Doe") { Department = "NOC", ExternalUserIdentity = "ignored" }, Ct);

        JsonElement body = Json(fake.Calls("PUT", "/V1/CMDB/Users").Single().Body);
        Assert.Equal("NOC", body.GetProperty("department").GetString());
        Assert.False(body.TryGetProperty("password", out _));
        Assert.False(body.TryGetProperty("isSystemAdmin", out _));
        Assert.False(body.TryGetProperty("allowChangePassword", out _));
        Assert.False(body.TryGetProperty("externalUserIdentity", out _));
    }

    [Theory]
    [InlineData(NetBrainServiceVersion.V8)]
    [InlineData(NetBrainServiceVersion.R13)]
    public async Task A_user_is_deleted_by_name_and_server_in_the_path_as_NetBrain_s_examples_do(NetBrainServiceVersion version)
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/Users/j doe/AD Corp", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/Users/jdoe", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(version).Build();
        NetBrainUsersClient users = (await client.GetServiceAsync(Ct)).Users;

        await users.DeleteAsync("j doe", "AD Corp", Ct);
        await users.DeleteAsync("jdoe", cancellationToken: Ct);

        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Users/j doe/AD Corp"));
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Users/jdoe"));
        Assert.Empty(fake.Calls("DELETE", "/V1/CMDB/Users"));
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

        Assert.Equal((51L, 2L, "99h 57m 37s"), (usage.Logins, usage.SeatLicenseFailures, usage.TotalOnlineTime));
        Assert.Equal(("192.0.2.7", "2h 50m 25s"), (session.IpAddress, session.Duration));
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
}
