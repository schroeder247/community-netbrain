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

public sealed class ExternalAuthenticationTests
{
    private const string Documented = "/V1/CMDB/ExternalAuthtication";
    private const string Corrected = "/V1/CMDB/ExternalAuthentication";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static (HttpStatusCode, string) NotServed(FakeNetBrain.Recorded _) => (HttpStatusCode.NotFound, "<html>Not Found</html>");

    private static JsonElement Json(string text)
    {
        using JsonDocument document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }

    [Fact]
    public async Task A_configuration_is_read_from_NetBrain_s_misspelled_path_with_its_groups_and_mappings()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Documented, _ => FakeNetBrain.Ok("""
            "externalAuth":{"id":"ea-1","alias":"corp-ldap","desc":"","type":2,"enabled":true,"needUpdated":false,"displayServerName":"ldap1/dc=corp",
              "businessObj":{"address":"ldap1/dc=corp","group_root":"ou=Groups","user_root":"","connectType":1,"port":636,"connectName":"cn=Manager,dc=corp",
                "groups":[{"id":"g_1","groupName":"NetOps","name":"NetOps","path":"cn=NetOps,dc=corp","systemRoles":["systemAdmin"],"portalOnly":false,
                  "tenants":[{"id":"t1","roles":["tenantAdmin"],"domains":[{"guid":"d1","roles":["domainAdmin"],"devicePolicies":[]}]}]}],
                "attributeMappings":[{"enable":true,"name":"Email","mappingAttribute":"mail"}],"advancedSettings":""}}
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainExternalAuthentication found = await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ExternalAuthentication.GetAsync("corp-ldap", Ct);

        Assert.Equal(("ea-1", NetBrainAuthenticationType.Ldap, true), (found.Id, found.Type, found.Enabled));
        Assert.Equal(("ou=Groups", NetBrainExternalConnectType.Ssl, 636), (found.Server.GroupRoot, found.Server.ConnectType, found.Server.Port));
        NetBrainExternalGroup group = Assert.Single(found.Server.Groups!);
        Assert.Equal("d1", Assert.Single(Assert.Single(group.Tenants!).Domains!).Id);
        NetBrainExternalAttributeMapping mapping = Assert.Single(found.Server.AttributeMappings!);
        Assert.Equal(("Email", "mail", true), (mapping.Name, mapping.MappingAttribute, mapping.Enabled));
        Assert.Equal(["corp-ldap"], fake.Calls("GET", Documented).Single().QueryValues("alias"));
        Assert.Empty(fake.Calls("GET", Corrected));
    }

    [Fact]
    public async Task A_404_on_the_misspelled_path_is_sent_once_more_under_the_corrected_spelling_and_logged()
    {
        FakeLogCollector collector = new();
        using ILoggerFactory logging = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(new FakeLoggerProvider(collector)));
        using FakeNetBrain fake = new();
        fake.On("DELETE", Documented, NotServed);
        fake.On("DELETE", Corrected, _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder(logging).WithServiceVersion(NetBrainServiceVersion.R12).Build();

        await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ExternalAuthentication.DeleteAsync("corp-ldap", Ct);

        Assert.Single(fake.Calls("DELETE", Documented));
        Assert.Equal(["corp-ldap"], fake.Calls("DELETE", Corrected).Single().QueryValues("alias"));
        Assert.Contains(collector.GetSnapshot(), r => r.Id.Id == 1300 && r.Message.Contains(Corrected, StringComparison.Ordinal));
    }

    [Fact]
    public async Task When_neither_spelling_is_served_the_documented_path_s_refusal_is_thrown()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Documented, NotServed);
        fake.On("GET", Corrected, NotServed);
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () =>
            await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ExternalAuthentication.GetAsync("corp-ldap", Ct));

        Assert.Equal((404, Documented), (refusal.HttpStatus, refusal.Path));
        Assert.Single(fake.Calls("GET", Corrected));
    }

    [Fact]
    public async Task A_refusal_other_than_404_is_not_sent_again()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", Documented, _ => FakeNetBrain.Refuse(795003, "Insufficient permissions"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () =>
            await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ExternalAuthentication.DeleteAsync("corp-ldap", Ct));

        Assert.Equal(NetBrainApiErrorKind.Permission, refusal.Kind);
        Assert.Empty(fake.Calls("DELETE", Corrected));
    }

    [Fact]
    public async Task Saving_sends_the_example_s_shape_with_the_secrets_which_are_never_printed()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Documented + "/SaveExternalAuth", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainExternalAuthentication configuration = new()
        {
            Alias = "corp-ad",
            Type = NetBrainAuthenticationType.ActiveDirectory,
            Enabled = true,
            Server = new NetBrainExternalServer
            {
                Address = "ad1.corp.example",
                Port = 389,
                ConnectName = "corp/netbrain",
                ConnectPassword = "b1nd-secret",
                GroupRoot = "ou=Groups",
                Groups = [new NetBrainExternalGroup { Name = "NetOps", IsSystemAdmin = true }],
            },
        };

        await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ExternalAuthentication.SetAsync(configuration, "tester", "t3st-secret", Ct);

        JsonElement body = Json(fake.Calls("POST", Documented + "/SaveExternalAuth").Single().Body);
        Assert.False(body.TryGetProperty("id", out _));
        Assert.Equal(("corp-ad", 1, "tester", "t3st-secret"), (body.GetProperty("alias").GetString(), body.GetProperty("type").GetInt32(),
            body.GetProperty("testUserName").GetString(), body.GetProperty("testPassword").GetString()));
        JsonElement server = body.GetProperty("businessObj");
        Assert.Equal(("ou=Groups", "b1nd-secret", 0), (server.GetProperty("group_root").GetString(), server.GetProperty("connectPwd").GetString(), server.GetProperty("connectType").GetInt32()));
        Assert.True(server.GetProperty("groups")[0].GetProperty("isSystemAdmin").GetBoolean());
        Assert.DoesNotContain("b1nd-secret", configuration.ToString(), StringComparison.Ordinal);
        Assert.Contains("ad1.corp.example", configuration.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Group_search_pages_until_NetBrain_needs_no_more_and_sends_the_connect_password()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Documented + "/SearchGroup", r => Json(r.Body).GetProperty("pageIndex").GetInt32() == 1
            ? FakeNetBrain.Ok("\"group\":{\"content\":[{\"name\":\"A\",\"path\":\"cn=A\",\"systemRoles\":[],\"portalOnly\":false}],\"total\":2,\"needMore\":true,\"overLimit\":false}")
            : FakeNetBrain.Ok("\"group\":{\"content\":[{\"name\":\"B\",\"path\":\"cn=B\",\"systemRoles\":[],\"portalOnly\":true}],\"total\":2,\"needMore\":false,\"overLimit\":false}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainExternalServer server = new() { Address = "ldap1/dc=corp", Port = 389, ConnectName = "cn=Manager,dc=corp", ConnectPassword = "b1nd-secret", Groups = [new NetBrainExternalGroup { Name = "unsent" }] };

        List<NetBrainExternalGroupMatch> groups = await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ExternalAuthentication
            .EnumerateGroupsAsync(NetBrainAuthenticationType.Ldap, server, cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal([("A", false), ("B", true)], groups.Select(g => (g.Name, g.PortalOnly)));
        IReadOnlyList<FakeNetBrain.Recorded> calls = fake.Calls("POST", Documented + "/SearchGroup");
        Assert.Equal(2, calls.Count);
        JsonElement first = Json(calls[0].Body);
        Assert.Equal((2, "", "b1nd-secret"), (first.GetProperty("type").GetInt32(), first.GetProperty("keyword").GetString(), first.GetProperty("businessObj").GetProperty("connectPwd").GetString()));
        Assert.False(first.GetProperty("businessObj").TryGetProperty("groups", out _));
    }

    [Fact]
    public async Task A_configuration_NetBrain_sends_none_of_is_null_to_Find_and_an_error_to_Get()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Documented, r => r.QueryValues("alias") switch
        {
            ["corp-ldap"] => FakeNetBrain.Ok("\"externalAuth\":{\"id\":\"ea-1\",\"alias\":\"corp-ldap\",\"type\":2}"),
            ["refused"] => FakeNetBrain.Refuse(791006, "alias refused does not exist."),
            _ => FakeNetBrain.Ok("\"externalAuth\":null"),
        });
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainExternalAuthenticationClient configurations = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ExternalAuthentication;

        Assert.Null(await configurations.FindAsync("nowhere", Ct));
        Assert.Null(await configurations.FindAsync("refused", Ct));
        await Assert.ThrowsAsync<NetBrainNotFoundException>(() => configurations.GetAsync("refused", Ct));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => configurations.GetAsync("nowhere", Ct));
        Assert.Contains("nowhere", missing.Message, StringComparison.Ordinal);
        Assert.Equal("ea-1", (await configurations.FindAsync("corp-ldap", Ct))?.Id);
    }

    [Fact]
    public async Task A_configuration_handle_makes_no_call_until_asked_and_then_sends_its_alias()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Documented, _ => FakeNetBrain.Ok("\"externalAuth\":{\"id\":\"ea-1\",\"alias\":\"corp-ldap\",\"type\":2}"));
        fake.On("DELETE", Documented, _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainExternalAuthenticationClient configurations = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ExternalAuthentication;
        int before = fake.Requests.Count;

        NetBrainExternalAuthenticationConfigurationClient ldap = configurations["corp-ldap"];

        Assert.Equal(before, fake.Requests.Count);
        Assert.Equal(("corp-ldap", "corp-ldap"), (ldap.Name, ldap.ToString()));
        Assert.Throws<ArgumentException>(() => configurations[""]);
        Assert.Equal("ea-1", (await ldap.GetAsync(Ct)).Id);
        Assert.Equal("ea-1", (await ldap.FindAsync(Ct))?.Id);
        await ldap.DeleteAsync(Ct);
        Assert.All(fake.Calls("GET", Documented), r => Assert.Equal(["corp-ldap"], r.QueryValues("alias")));
        Assert.Equal(["corp-ldap"], fake.Calls("DELETE", Documented).Single().QueryValues("alias"));
    }
}
