// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.Services;
using Community.NetBrain.Tenants;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class TenantTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static (HttpStatusCode, string) NotServed(FakeNetBrain.Recorded _) => (HttpStatusCode.NotFound, "<html>Not Found</html>");

    private static NetBrainLicenseInfo License() => new()
    {
        Modules = [new NetBrainLicenseItem { Name = "Foundation", Amount = 100, MaximumAmount = 500 }, new NetBrainLicenseItem { Name = "Change Management", Amount = 10, Enable = false }],
        NetworkTechs = [new NetBrainLicenseItem { Name = "Cisco ACI", Amount = 5, MinimumAmount = 2 }],
    };

    [Fact]
    public async Task A_tenant_is_created_on_V3_with_its_licence_names_and_amounts_and_its_databases_and_its_id_is_answered()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V3/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenantId\":\"t-9\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTenantsClient tenants = (await client.GetServiceAsync(Ct)).Tenants;
        NetBrainDatabaseConnection data = new() { Servers = ["10.0.0.5:27017"], ReplicaSet = "rs0", User = "nb", Password = "s3cret" };

        string id = await tenants.CreateAsync(new NetBrainTenantDefinition("Lab") { Description = "Test lab", License = License(), DatabaseOptions = new() { TenantData = data } }, Ct);

        Assert.Equal("t-9", id);
        Assert.Equal(
            "{\"tenantName\":\"Lab\",\"description\":\"Test lab\",\"licenseInfo\":{\"modules\":[{\"name\":\"Foundation\",\"amount\":100},{\"name\":\"Change Management\",\"amount\":10,\"enable\":false}],"
            + "\"networkTechs\":[{\"name\":\"Cisco ACI\",\"amount\":5}]},\"advancedOptions\":{\"tenantConnSetting\":{\"servers\":[\"10.0.0.5:27017\"],\"replicaSet\":\"rs0\",\"user\":\"nb\",\"password\":\"s3cret\"}}}",
            fake.Calls("POST", "/V3/CMDB/Tenants").Single().Body);
        Assert.DoesNotContain("s3cret", data.ToString(), StringComparison.Ordinal);
        Assert.Empty(fake.Calls("POST", "/V1/CMDB/Tenants"));
    }

    [Fact]
    public async Task Tenants_and_domains_are_changed_on_V3_with_their_ids_and_domains_are_created_there()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V3/CMDB/Tenants", _ => FakeNetBrain.Ok());
        fake.On("POST", "/V3/CMDB/Domains", _ => FakeNetBrain.Ok("\"domainId\":\"d-3\""));
        fake.On("PUT", "/V3/CMDB/Domains", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainTenantsClient tenants = (await client.GetServiceAsync(Ct)).Tenants;
        NetBrainLicenseInfo foundation = new() { Module = [new NetBrainLicenseItem { Name = "Foundation", Amount = 20 }] };

        await tenants.UpdateAsync("t-9", new NetBrainTenantDefinition("Lab 2") { License = foundation }, Ct);
        string domainId = await tenants.CreateDomainAsync("t-9", new NetBrainDomainDefinition("Core") { License = foundation }, Ct);
        await tenants.UpdateDomainAsync("t-9", domainId, new NetBrainDomainDefinition("Core network") { Description = "WAN", License = foundation }, Ct);

        Assert.Equal("{\"tenantId\":\"t-9\",\"tenantName\":\"Lab 2\",\"licenseInfo\":{\"modules\":[{\"name\":\"Foundation\",\"amount\":20}]}}",
            fake.Calls("PUT", "/V3/CMDB/Tenants").Single().Body);
        Assert.Equal("d-3", domainId);
        Assert.Equal("{\"tenantId\":\"t-9\",\"domainName\":\"Core\",\"licenseInfo\":{\"modules\":[{\"name\":\"Foundation\",\"amount\":20}]}}",
            fake.Calls("POST", "/V3/CMDB/Domains").Single().Body);
        Assert.Equal("{\"tenantId\":\"t-9\",\"domainId\":\"d-3\",\"domainName\":\"Core network\",\"description\":\"WAN\",\"licenseInfo\":{\"modules\":[{\"name\":\"Foundation\",\"amount\":20}]}}",
            fake.Calls("PUT", "/V3/CMDB/Domains").Single().Body);
    }

    [Fact]
    public async Task From_R10_1_a_tenant_or_domain_without_a_licence_is_refused_before_anything_is_sent()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainTenantsClient tenants = (await client.GetServiceAsync(Ct)).Tenants;

        await Assert.ThrowsAsync<ArgumentException>(() => tenants.CreateAsync(new NetBrainTenantDefinition("Lab") { MaximumNodes = 100 }, Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => tenants.UpdateDomainAsync("t-9", "d-3", new NetBrainDomainDefinition("Core"), Ct));

        Assert.DoesNotContain(fake.Requests, r => r.Path.Contains("/CMDB/", StringComparison.Ordinal));
    }

    [Fact]
    public async Task The_8x_family_creates_and_changes_tenants_on_V1_with_their_node_count()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenantId\":\"t-1\""));
        fake.On("PUT", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainV8TenantsClient tenants = (await client.GetServiceAsync<NetBrainV8Service>(Ct)).Tenants;

        string id = await tenants.CreateAsync(new NetBrainTenantDefinition("Lab") { MaximumNodes = 100, Description = "Test lab" }, Ct);
        await tenants.UpdateAsync(id, new NetBrainTenantDefinition("Lab 2"), Ct);

        Assert.Equal("t-1", id);
        Assert.Equal("{\"tenantName\":\"Lab\",\"maximumNodes\":100,\"description\":\"Test lab\"}", fake.Calls("POST", "/V1/CMDB/Tenants").Single().Body);
        Assert.Equal("{\"tenantId\":\"t-1\",\"tenantName\":\"Lab 2\"}", fake.Calls("PUT", "/V1/CMDB/Tenants").Single().Body);
        await Assert.ThrowsAsync<ArgumentException>(() => tenants.CreateAsync(new NetBrainTenantDefinition("Lab") { License = License() }, Ct));
    }

    [Fact]
    public async Task A_404_on_V1_sends_an_8x_creation_once_more_on_V2_and_logs_it()
    {
        FakeLogCollector collector = new();
        using ILoggerFactory logging = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(new FakeLoggerProvider(collector)));
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Domains", NotServed);
        fake.On("POST", "/V2/CMDB/Domains", _ => FakeNetBrain.Ok("\"domainId\":\"d-7\""));
        await using NetBrainClient client = fake.Builder(logging).WithServiceVersion(NetBrainServiceVersion.V8).Build();

        string id = await (await client.GetServiceAsync(Ct)).Tenants.CreateDomainAsync("t-1", new NetBrainDomainDefinition("Core") { MaximumNodes = 5 }, Ct);

        Assert.Equal("d-7", id);
        Assert.Equal(fake.Calls("POST", "/V1/CMDB/Domains").Single().Body, fake.Calls("POST", "/V2/CMDB/Domains").Single().Body);
        Assert.Equal("{\"tenantId\":\"t-1\",\"domainName\":\"Core\",\"maximumNodes\":5}", fake.Calls("POST", "/V2/CMDB/Domains").Single().Body);
        Assert.Contains(collector.GetSnapshot(), r => r.Id.Id == 1500 && r.Message.Contains("/V2/CMDB/Domains", StringComparison.Ordinal));
    }

    [Fact]
    public async Task When_neither_V1_nor_V2_is_served_the_V1_refusal_is_thrown()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Tenants", NotServed);
        fake.On("POST", "/V2/CMDB/Tenants", NotServed);
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () =>
            await (await client.GetServiceAsync(Ct)).Tenants.CreateAsync(new NetBrainTenantDefinition("Lab") { MaximumNodes = 1 }, Ct));

        Assert.Equal((404, "/V1/CMDB/Tenants"), (refusal.HttpStatus, refusal.Path));
    }

    [Fact]
    public async Task The_8x_family_changes_a_domain_named_DomainId_capitalized_without_its_tenant()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V1/CMDB/Domains", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        await (await client.GetServiceAsync(Ct)).Tenants.UpdateDomainAsync("t-1", "d-7", new NetBrainDomainDefinition("Core") { MaximumNodes = 9 }, Ct);

        Assert.Equal("{\"DomainId\":\"d-7\",\"domainName\":\"Core\",\"maximumNodes\":9}", fake.Calls("PUT", "/V1/CMDB/Domains").Single().Body);
        Assert.Empty(fake.Calls("PUT", "/V3/CMDB/Domains"));
    }

    [Fact]
    public async Task Tenants_and_domains_are_deleted_by_id_in_the_path()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/Tenants/t-1", _ => FakeNetBrain.Ok("\"tenantId\":\"t-1\""));
        fake.On("DELETE", "/V1/CMDB/Domains/d-7", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTenantsClient tenants = (await client.GetServiceAsync(Ct)).Tenants;

        await tenants.DeleteDomainAsync("d-7", Ct);
        await tenants.DeleteAsync("t-1", Ct);

        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Domains/d-7"));
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Tenants/t-1"));
    }

    [Fact]
    public async Task Users_are_given_tenants_and_domains_with_roles_by_number_and_taken_off_domains_by_name()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Tenants/Users", _ => FakeNetBrain.Ok());
        fake.On("POST", "/V1/CMDB/Domains/Users", _ => FakeNetBrain.Ok());
        fake.On("PUT", "/V1/CMDB/Domains/Users", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainTenantsClient tenants = (await client.GetServiceAsync(Ct)).Tenants;

        await tenants.AssignUsersAsync("t-1", [new NetBrainTenantUserAssignment("alice") { IsTenantAdmin = true }, new NetBrainTenantUserAssignment("bob")], Ct);
        await tenants.AssignDomainUsersAsync(null, [new NetBrainDomainUserAssignment("bob") { Roles = [NetBrainDomainRole.Engineer, NetBrainDomainRole.NetworkChangeCreator] }], Ct);
        await tenants.RemoveDomainUsersAsync("d-7", ["bob", "carol"], Ct);

        Assert.Equal("{\"tenantId\":\"t-1\",\"users\":[{\"userName\":\"alice\",\"isTenantAdmin\":true},{\"userName\":\"bob\"}]}", fake.Calls("POST", "/V1/CMDB/Tenants/Users").Single().Body);
        Assert.Equal("{\"users\":[{\"userName\":\"bob\",\"roles\":[7,9]}]}", fake.Calls("POST", "/V1/CMDB/Domains/Users").Single().Body);
        Assert.Equal("{\"domainId\":\"d-7\",\"users\":[\"bob\",\"carol\"]}", fake.Calls("PUT", "/V1/CMDB/Domains/Users").Single().Body);
        await Assert.ThrowsAsync<ArgumentException>(() => tenants.RemoveDomainUsersAsync("d-7", [], Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => tenants.AssignUsersAsync("t-1", [new NetBrainTenantUserAssignment(" ")], Ct));
    }
}
