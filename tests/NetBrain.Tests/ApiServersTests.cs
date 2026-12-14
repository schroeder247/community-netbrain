// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.ApiServers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class ApiServersTests
{
    private const string Aws = "/V1/CMDB/ApiServers/AWSAccounts";
    private const string Azure = "/V1/CMDB/ApiServers/AzureAccounts";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task API_servers_are_listed_without_the_password_field_and_a_credential_set_without_logging_it()
    {
        FakeLogCollector collector = new();
        using ILoggerFactory logging = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(new FakeLoggerProvider(collector)));
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/APIServers", _ => FakeNetBrain.Ok("\"apiServers\":[{\"id\":\"3cf1\",\"serverName\":\"ServiceNow Lab\",\"desc\":\"lab\",\"apiSourceType\":\"ServiceNow API Adapter\","
            + "\"endpoint\":\"https://dev.service-now.com\",\"username\":\"admin\",\"frontserverAndGroupName\":\"FS1\",\"fsInfo\":\"testFS(192.168.28.123)\",\"deviceCounts\":0,\"password\":null,\"extraParams\":[]}]"));
        fake.On("PUT", "/V1/CMDB/ApiServers", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder(logging).WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainApiServersClient servers = (await client.GetServiceAsync(Ct)).ApiServers;

        NetBrainApiServer server = Assert.Single(await servers.GetAllAsync(Ct));
        await servers.UpdateCredentialAsync("ServiceNow Lab", "svc-netbrain", "Sn0w-s3cret!", Ct);

        Assert.Equal(("ServiceNow Lab", "lab", "FS1", "testFS(192.168.28.123)", 0), (server.ServerName, server.Description, server.FrontServerAndGroupName, server.FrontServerInfo, server.DeviceCount!.Value));
        Assert.False(server.AdditionalProperties.ContainsKey("password"));
        Assert.True(server.AdditionalProperties.ContainsKey("extraParams"));
        Assert.Equal("{\"serverName\":\"ServiceNow Lab\",\"username\":\"svc-netbrain\",\"password\":\"Sn0w-s3cret!\"}", fake.Calls("PUT", "/V1/CMDB/ApiServers").Single().Body);
        Assert.DoesNotContain(collector.GetSnapshot(), r => r.Message.Contains("s3cret", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AWS_accounts_are_added_key_based_or_role_based_with_the_page_s_capitalized_fields_and_the_secret_never_printed()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Aws, _ => FakeNetBrain.Ok("\"id\":\"b928\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainApiServersClient servers = (await client.GetServiceAsync(Ct)).ApiServers;
        NetBrainAwsAccountDefinition keys = new()
        {
            AccountId = "111111111111",
            Name = "AWS API TEST",
            FrontServerAndGroupId = "netbrainfs",
            AccessMethod = NetBrainAwsAccessMethod.KeyBased,
            AccessKeyId = "AKIA1",
            SecretAccessKey = "wJalr-s3cret",
            RoleName = "ignored",
        };
        NetBrainAwsAccountDefinition role = new()
        {
            AccountId = "222222222222",
            Name = "AWS ROLE",
            FrontServerAndGroupId = "netbrainfs",
            AccessMethod = NetBrainAwsAccessMethod.RoleBased,
            RoleName = "Monitor",
            ExternalId = "ext-1",
            SessionName = "NetbrainMonitor",
        };

        string id = await servers.CreateAwsAccountAsync(keys, Ct);
        await servers.CreateAwsAccountAsync(role, Ct);

        Assert.Equal("b928", id);
        Assert.Equal("{\"accountId\":\"111111111111\",\"name\":\"AWS API TEST\",\"AccessMethod\":\"KeyBased\",\"AWS_SERVER_PUBLIC_KEY\":\"AKIA1\",\"AWS_SERVER_SECRET_KEY\":\"wJalr-s3cret\",\"frontServerAndGroupId\":\"netbrainfs\"}",
            fake.Calls("POST", Aws)[0].Body);
        Assert.Equal("{\"accountId\":\"222222222222\",\"name\":\"AWS ROLE\",\"AccessMethod\":\"RoleBased\",\"RoleName\":\"Monitor\",\"ExternalId\":\"ext-1\",\"SessionName\":\"NetbrainMonitor\",\"frontServerAndGroupId\":\"netbrainfs\"}",
            fake.Calls("POST", Aws)[1].Body);
        Assert.DoesNotContain("s3cret", keys.ToString(), StringComparison.Ordinal);
        await Assert.ThrowsAsync<ArgumentException>(() => servers.CreateAwsAccountAsync(role with { ExternalId = null }, Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => servers.CreateAwsAccountAsync(keys with { SecretAccessKey = null }, Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => servers.CreateAwsAccountAsync(keys with { AccessMethod = default }, Ct));
        Assert.Equal(2, fake.Calls("POST", Aws).Count);
    }

    [Fact]
    public async Task AWS_accounts_are_listed_filtered_read_rekeyed_and_deleted()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Aws, _ => FakeNetBrain.Ok("\"accounts\":[{\"id\":\"c21d\",\"accountId\":\"123\",\"name\":\"AWS3\",\"AccessMethod\":\"RoleBased\",\"RoleName\":\"Monitor\",\"frontServerAndGroupId\":\"fs\"}]"));
        fake.On("GET", Aws + "/fdf2", _ => FakeNetBrain.Ok("\"account\":{\"id\":\"fdf2\",\"accountId\":\"111\",\"AccessMethod\":\"KeyBased\",\"AWS_SERVER_PUBLIC_KEY\":\"AKIA1\"}"));
        fake.On("PATCH", Aws, _ => FakeNetBrain.Ok());
        fake.On("DELETE", Aws + "/fdf2", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainApiServersClient servers = (await client.GetServiceAsync(Ct)).ApiServers;

        NetBrainAwsAccount listed = Assert.Single(await servers.GetAwsAccountsAsync(name: "AWS3", cancellationToken: Ct));
        NetBrainAwsAccount one = await servers.GetAwsAccountAsync("fdf2", Ct);
        await servers.UpdateAwsAccountKeysAsync("fdf2", null, "new-s3cret", Ct);
        await servers.DeleteAwsAccountAsync("fdf2", Ct);

        Assert.Equal((NetBrainAwsAccessMethod.RoleBased, "Monitor"), (listed.AccessMethod, listed.RoleName));
        Assert.Equal("AWS3", Assert.Single(fake.Calls("GET", Aws).Single().QueryValues("name")));
        Assert.Equal((NetBrainAwsAccessMethod.KeyBased, "AKIA1"), (one.AccessMethod, one.AccessKeyId));
        Assert.Equal("{\"id\":\"fdf2\",\"AWS_SERVER_SECRET_KEY\":\"new-s3cret\"}", fake.Calls("PATCH", Aws).Single().Body);
        Assert.Single(fake.Calls("DELETE", Aws + "/fdf2"));
        await Assert.ThrowsAsync<ArgumentException>(() => servers.UpdateAwsAccountKeysAsync("fdf2", null, "", Ct));
    }

    [Fact]
    public async Task Azure_accounts_are_listed_and_their_virtual_networks_changed_and_a_tech_instance_s_data_deleted()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Azure, _ => FakeNetBrain.Ok("\"accounts\":[{\"id\":\"az1\",\"accountId\":\"client-1\",\"AZURE_TENANT_ID\":\"tenant-1\",\"EXCLUDED_VIRTUAL_NETWORKS\":\"vnet-dev\"}]"));
        fake.On("PATCH", Azure, _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/TechInstance/AWS/111111111111", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainApiServersClient servers = (await client.GetServiceAsync(Ct)).ApiServers;

        NetBrainAzureAccount account = Assert.Single(await servers.GetAzureAccountsAsync(cancellationToken: Ct));
        await servers.UpdateAzureAccountAsync("az1", "vnet-dev,vnet-test", null, Ct);
        await servers.DeleteTechInstanceAsync("AWS", "111111111111", Ct);

        Assert.Equal(("client-1", "tenant-1", "vnet-dev"), (account.AccountId, account.TenantId, account.ExcludedVirtualNetworks));
        Assert.Equal("{\"id\":\"az1\",\"EXCLUDED_VIRTUAL_NETWORKS\":\"vnet-dev,vnet-test\"}", fake.Calls("PATCH", Azure).Single().Body);
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/TechInstance/AWS/111111111111"));
    }

    [Fact]
    public async Task An_AWS_account_NetBrain_has_not_is_null_to_Find_and_an_error_to_Get()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Aws + "/gone", _ => FakeNetBrain.Refuse(793404, "Not found"));
        fake.On("GET", Aws + "/empty", _ => FakeNetBrain.Ok());
        fake.On("GET", Aws + "/fdf2", _ => FakeNetBrain.Ok("\"account\":{\"id\":\"fdf2\",\"AccessMethod\":\"KeyBased\"}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainApiServersClient servers = (await client.GetServiceAsync(Ct)).ApiServers;

        Assert.Null(await servers.FindAwsAccountAsync("gone", Ct));
        Assert.Null(await servers.FindAwsAccountAsync("empty", Ct));
        Assert.Equal("fdf2", (await servers.FindAwsAccountAsync("fdf2", Ct))?.Id);
        NetBrainApiException refused = await Assert.ThrowsAsync<NetBrainApiException>(() => servers.GetAwsAccountAsync("gone", Ct));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => servers.GetAwsAccountAsync("empty", Ct));
        Assert.Equal(NetBrainApiErrorKind.NotFound, refused.Kind);
        Assert.Contains("empty", missing.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void An_AWS_access_method_is_its_documented_text_and_keeps_any_other()
    {
        NetBrainAwsAccessMethod future = NetBrainAwsAccessMethod.Parse("SsoBased");

        Assert.Equal(("KeyBased", "RoleBased"), (NetBrainAwsAccessMethod.KeyBased.ToString(), NetBrainAwsAccessMethod.RoleBased.ToString()));
        Assert.Equal(NetBrainAwsAccessMethod.KeyBased, NetBrainAwsAccessMethod.Parse("KeyBased"));
        Assert.Equal("SsoBased", future.ToString());
        Assert.True(future != NetBrainAwsAccessMethod.KeyBased && future == new NetBrainAwsAccessMethod("SsoBased"));
        NetBrainAwsAccessMethod lower = NetBrainAwsAccessMethod.Parse("keybased");
        Assert.Equal(NetBrainAwsAccessMethod.KeyBased, lower);
        Assert.Equal((NetBrainAwsAccessMethod.KeyBased.GetHashCode(), "keybased"), (lower.GetHashCode(), lower.ToString()));
        Assert.Equal(string.Empty, default(NetBrainAwsAccessMethod).ToString());
        Assert.False(NetBrainAwsAccessMethod.TryParse(" ", out _));
        Assert.Throws<FormatException>(() => NetBrainAwsAccessMethod.Parse(""));
    }

    [Fact]
    public async Task An_AWS_account_reads_an_unknown_access_method_as_it_came_and_none_as_default()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Aws, _ => FakeNetBrain.Ok("\"accounts\":[{\"id\":\"a\",\"AccessMethod\":\"SsoBased\"},{\"id\":\"b\",\"AccessMethod\":\"\"},{\"id\":\"c\",\"AccessMethod\":null},{\"id\":\"d\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        IReadOnlyList<NetBrainAwsAccount> accounts = await (await client.GetServiceAsync(Ct)).ApiServers.GetAwsAccountsAsync(cancellationToken: Ct);

        Assert.Equal(["SsoBased", "", "", ""], accounts.Select(a => a.AccessMethod.ToString()));
        Assert.Equal(new NetBrainAwsAccessMethod("SsoBased"), accounts[0].AccessMethod);
        Assert.All(accounts.Skip(1), a => Assert.Equal(default, a.AccessMethod));
    }
}
