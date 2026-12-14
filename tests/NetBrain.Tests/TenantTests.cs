// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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
        Modules = [new NetBrainLicenseItem { Name = "Foundation", Amount = 100, MaximumAmount = 500 }, new NetBrainLicenseItem { Name = "Change Management", Amount = 10, Enabled = false }],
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

        string id = await tenants.CreateAsync(new NetBrainTenantDefinition { Name = "Lab", Description = "Test lab", License = License(), DatabaseOptions = new() { TenantData = data } }, Ct);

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
        NetBrainLicenseInfo foundation = new() { Modules = [new NetBrainLicenseItem { Name = "Foundation", Amount = 20 }] };

        await tenants.UpdateAsync("t-9", new NetBrainTenantDefinition { Name = "Lab 2", License = foundation }, Ct);
        string domainId = await tenants.CreateDomainAsync("t-9", new NetBrainDomainDefinition { Name = "Core", License = foundation }, Ct);
        await tenants.UpdateDomainAsync("t-9", domainId, new NetBrainDomainDefinition { Name = "Core network", Description = "WAN", License = foundation }, Ct);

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

        await Assert.ThrowsAsync<ArgumentException>(() => tenants.CreateAsync(new NetBrainTenantDefinition { Name = "Lab", MaximumNodes = 100 }, Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => tenants.UpdateDomainAsync("t-9", "d-3", new NetBrainDomainDefinition { Name = "Core" }, Ct));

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

        string id = await tenants.CreateAsync(new NetBrainTenantDefinition { Name = "Lab", MaximumNodes = 100, Description = "Test lab" }, Ct);
        await tenants.UpdateAsync(id, new NetBrainTenantDefinition { Name = "Lab 2" }, Ct);

        Assert.Equal("t-1", id);
        Assert.Equal("{\"tenantName\":\"Lab\",\"maximumNodes\":100,\"description\":\"Test lab\"}", fake.Calls("POST", "/V1/CMDB/Tenants").Single().Body);
        Assert.Equal("{\"tenantId\":\"t-1\",\"tenantName\":\"Lab 2\"}", fake.Calls("PUT", "/V1/CMDB/Tenants").Single().Body);
        await Assert.ThrowsAsync<ArgumentException>(() => tenants.CreateAsync(new NetBrainTenantDefinition { Name = "Lab", License = License() }, Ct));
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

        string id = await (await client.GetServiceAsync(Ct)).Tenants.CreateDomainAsync("t-1", new NetBrainDomainDefinition { Name = "Core", MaximumNodes = 5 }, Ct);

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
            await (await client.GetServiceAsync(Ct)).Tenants.CreateAsync(new NetBrainTenantDefinition { Name = "Lab", MaximumNodes = 1 }, Ct));

        Assert.Equal((404, "/V1/CMDB/Tenants"), (refusal.HttpStatus, refusal.Path));
    }

    [Fact]
    public async Task The_8x_family_changes_a_domain_named_DomainId_capitalized_without_its_tenant()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V1/CMDB/Domains", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        await (await client.GetServiceAsync(Ct)).Tenants.UpdateDomainAsync("t-1", "d-7", new NetBrainDomainDefinition { Name = "Core", MaximumNodes = 9 }, Ct);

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

        await tenants.AddUsersAsync("t-1", [new NetBrainTenantUserAssignment { UserName = "alice", IsTenantAdmin = true }, new NetBrainTenantUserAssignment { UserName = "bob" }], Ct);
        await tenants.AddDomainUsersAsync(null, [new NetBrainDomainUserAssignment { UserName = "bob", Roles = [NetBrainDomainRole.Engineer, NetBrainDomainRole.NetworkChangeCreator] }], Ct);
        await tenants.RemoveDomainUsersAsync("d-7", ["bob", "carol"], Ct);

        Assert.Equal("{\"tenantId\":\"t-1\",\"users\":[{\"userName\":\"alice\",\"isTenantAdmin\":true},{\"userName\":\"bob\"}]}", fake.Calls("POST", "/V1/CMDB/Tenants/Users").Single().Body);
        Assert.Equal("{\"users\":[{\"userName\":\"bob\",\"roles\":[7,9]}]}", fake.Calls("POST", "/V1/CMDB/Domains/Users").Single().Body);
        Assert.Equal("{\"domainId\":\"d-7\",\"users\":[\"bob\",\"carol\"]}", fake.Calls("PUT", "/V1/CMDB/Domains/Users").Single().Body);
        await Assert.ThrowsAsync<ArgumentException>(() => tenants.RemoveDomainUsersAsync("d-7", [], Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => tenants.AddUsersAsync("t-1", [new NetBrainTenantUserAssignment { UserName = " " }], Ct));
    }

    [Fact]
    public async Task Licence_templates_are_read_whichever_success_code_the_reply_carries()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V3/CMDB/Tenants/LicenseTemplate", _ => FakeNetBrain.Ok("""
            "licenseInfo":{"networkTechs":[{"name":"Cisco ACI","amount":0},{"name":"WAP","amount":0}],"modules":[{"name":"Foundation","amount":0}]}
            """));
        fake.On("GET", "/V3/CMDB/Domains/LicenseTemplate/t-9", _ => (HttpStatusCode.OK, """
            {"licenseInfo":{"modules":[{"name":"Foundation","amount":0}]},"statusCode":0}
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainR11TenantsClient tenants = (await client.GetServiceAsync<NetBrainR11Service>(Ct)).Tenants;

        NetBrainLicenseInfo tenant = await tenants.GetLicenseTemplateAsync(Ct);
        NetBrainLicenseInfo domain = await tenants.GetDomainLicenseTemplateAsync("t-9", Ct);

        Assert.Equal(["Foundation"], tenant.Modules.Select(m => m.Name));
        Assert.Equal(["Cisco ACI", "WAP"], tenant.NetworkTechs!.Select(t => t.Name));
        Assert.Equal(("Foundation", 0), (Assert.Single(domain.Modules).Name, domain.Modules[0].Amount));
    }

    [Fact]
    public async Task The_8x_licence_nodes_are_read_from_V1_with_each_tenant_s_and_domain_s_share()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/nodeinfo", _ => FakeNetBrain.Ok("""
            "totalMaximumNodes":5000,"totalFreeNodes":1000,"totalUsedNodes":4000,
            "tenants":[{"tenantId":"t-1","tenantName":"Lab","description":"Test lab","tenantMaximumNodes":4000,"tenantFreeNodes":3000,"tenantUsedNodes":1000,
                        "domains":[{"domainId":"d-1","domainName":"Core","description":"","domainMaximumNodes":1000,"domainFreeNodes":919,"domainUsedNodes":81,"region":"EU"}]}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        NetBrainLicenseNodes nodes = await (await client.GetServiceAsync<NetBrainV8Service>(Ct)).Tenants.GetSystemLicenseAsync(Ct);

        Assert.Equal((5000, 1000, 4000), (nodes.TotalMaximumNodes, nodes.TotalFreeNodes, nodes.TotalUsedNodes));
        NetBrainTenantLicenseNodes lab = Assert.Single(nodes.Tenants);
        Assert.Equal(("t-1", "Lab", "Test lab", 4000, 3000, 1000), (lab.Id, lab.Name, lab.Description, lab.MaximumNodes, lab.FreeNodes, lab.UsedNodes));
        NetBrainDomainLicenseNodes core = Assert.Single(lab.Domains);
        Assert.Equal(("d-1", "Core", 1000, 919, 81), (core.Id, core.Name, core.MaximumNodes, core.FreeNodes, core.UsedNodes));
        Assert.Equal("EU", core.AdditionalProperties["region"].GetString());
        Assert.Empty(nodes.Modules);
        Assert.Empty(nodes.NetworkTechnologies);
        Assert.Empty(nodes.AdditionalProperties);
        Assert.Empty(fake.Calls("GET", "/V2/System/nodeinfo"));
    }

    [Fact]
    public async Task A_404_on_V1_asks_for_the_8x_licence_nodes_on_V2_and_reads_R10_s_module_and_technology_lists()
    {
        FakeLogCollector collector = new();
        using ILoggerFactory logging = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(new FakeLoggerProvider(collector)));
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/nodeinfo", NotServed);
        fake.On("GET", "/V2/System/nodeinfo", _ => FakeNetBrain.Ok("""
            "module":[{"name":"Foundation","nodes":500,"enabled":true},{"name":"Change Management","nodes":0,"enabled":false}],
            "tech":[{"name":"Cisco ACI","total":200,"used":20}],"edition":"Enterprise"
            """));
        await using NetBrainClient client = fake.Builder(logging).WithServiceVersion(NetBrainServiceVersion.V8).Build();

        NetBrainLicenseNodes nodes = await (await client.GetServiceAsync<NetBrainV8Service>(Ct)).Tenants.GetSystemLicenseAsync(Ct);

        Assert.Equal(["Foundation", "Change Management"], nodes.Modules.Select(m => m.Name));
        Assert.Equal((500, true), (nodes.Modules[0].Nodes, nodes.Modules[0].Enabled));
        Assert.False(nodes.Modules[1].Enabled);
        NetBrainTechnologyLicenseNodes aci = Assert.Single(nodes.NetworkTechnologies);
        Assert.Equal(("Cisco ACI", 200, 20), (aci.Name, aci.Total, aci.Used));
        Assert.Null(nodes.TotalMaximumNodes);
        Assert.Empty(nodes.Tenants);
        Assert.Equal("Enterprise", nodes.AdditionalProperties["edition"].GetString());
        Assert.Contains(collector.GetSnapshot(), r => r.Id.Id == 1500 && r.Message.Contains("/V2/System/nodeinfo", StringComparison.Ordinal));
    }

    [Fact]
    public async Task An_8x_licence_node_refusal_on_V1_is_not_sent_again_on_V2()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/nodeinfo", _ => FakeNetBrain.Refuse(795012, "License is expired."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () =>
            await (await client.GetServiceAsync<NetBrainV8Service>(Ct)).Tenants.GetSystemLicenseAsync(Ct));

        Assert.Equal(795012, refusal.StatusCode);
        Assert.Empty(fake.Calls("GET", "/V2/System/nodeinfo"));
    }

    [Fact]
    public async Task A_lenient_reply_with_any_other_status_code_is_still_a_refusal()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V3/System/nodeinfo", _ => FakeNetBrain.Refuse(795012, "License is expired."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () =>
            await (await client.GetServiceAsync<NetBrainR11Service>(Ct)).Tenants.GetSystemLicenseAsync(Ct));

        Assert.Equal(795012, refusal.StatusCode);
    }

    [Fact]
    public async Task The_system_licence_reads_each_item_s_most_and_remaining_amount_and_status_and_keeps_the_table_s_spelling()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V3/System/nodeinfo", _ => FakeNetBrain.Ok("""
            "licenseInfo":{"networkTechs":[{"name":"WAP","max_amount":200000,"status":"In Use","available_max_amount":180000}],
                           "modules":[{"name":"Foundation","max_amount":200000,"status":"In Use","available_amount":178945}]}
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        NetBrainLicenseInfo licence = await (await client.GetServiceAsync<NetBrainR11Service>(Ct)).Tenants.GetSystemLicenseAsync(Ct);

        NetBrainLicenseItem wap = Assert.Single(licence.NetworkTechs!);
        Assert.Equal((200000, 180000, "In Use"), (wap.MaximumAmount, wap.AvailableAmount, wap.Status));
        NetBrainLicenseItem foundation = Assert.Single(licence.Modules);
        Assert.Null(foundation.AvailableAmount);
        Assert.Equal(178945, foundation.AdditionalProperties["available_amount"].GetInt32());
    }

    [Fact]
    public async Task Automation_resources_are_shared_with_tenants_by_name_and_each_tenant_s_status_is_read()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Tenants/AutomationResources", _ => FakeNetBrain.Ok("""
            "resources":[{"sourcePath":"Shared Parsers in Tenant/system","tenants":{"Lab":"Success","Prod":"Failed"}}]
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainR11TenantsClient tenants = (await client.GetServiceAsync<NetBrainR11Service>(Ct)).Tenants;

        IReadOnlyList<NetBrainSharedAutomationResource> shared = await tenants.ShareAutomationResourcesAsync(
            [new NetBrainAutomationResource { Type = "Parser", SourcePath = "Shared Parsers in Tenant/system", SourceIsFolder = true, Overwrite = false }], ["Lab", "Prod"], Ct);

        NetBrainSharedAutomationResource result = Assert.Single(shared);
        Assert.Equal(("Success", "Failed"), (result.Tenants["Lab"], result.Tenants["Prod"]));
        Assert.Equal("{\"resources\":[{\"type\":\"Parser\",\"sourcePath\":\"Shared Parsers in Tenant/system\",\"sourceIsFolder\":true,\"overwrite\":false}],\"tenants\":[\"Lab\",\"Prod\"]}",
            fake.Calls("POST", "/V1/CMDB/Tenants/AutomationResources").Single().Body);
        await Assert.ThrowsAsync<ArgumentException>(() => tenants.ShareAutomationResourcesAsync([new NetBrainAutomationResource { Type = "Parser", SourcePath = " " }], null, Ct));
    }

    [Fact]
    public async Task Domain_licence_usage_is_asked_for_by_query_and_read_with_nodes_per_device_type_and_seats()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Domains/LicenseUsageSummary", _ => (HttpStatusCode.OK, """
            {"statusCode":0,"statusDescription":"","data":[{"domainId":"d-1","domainName":"Core","tenantId":"t-1","tenantName":"Lab",
              "licenseSummary":{"nodeLicenseUsage":[{"type":"Foundation","amount":1,"details":[{"deviceTypeName":"Router","amount":1}]},{"type":"WAP","amount":1}],
                "seatLicenseUsage":{"current":{"domainUsedSeats":17,"systemUsedSeats":52},"historyOfMaxConcurrent":{"30Days":"68/101","today":"23/61"}}}}]}
            """));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainDomainLicenseUsage usage = Assert.Single(await (await client.GetServiceAsync<NetBrainR12Service>(Ct)).Tenants.GetDomainLicenseUsageAsync(tenantId: "t-1", cancellationToken: Ct));

        Assert.Equal(("d-1", "Core", "Lab"), (usage.DomainId, usage.DomainName, usage.TenantName));
        NetBrainNodeLicenseUsage foundation = usage.LicenseSummary!.NodeLicenseUsage[0];
        Assert.Equal(("Router", 1), (Assert.Single(foundation.Details).DeviceTypeName, foundation.Details[0].Amount));
        Assert.Empty(usage.LicenseSummary.NodeLicenseUsage[1].Details);
        Assert.Equal((17, 52), (usage.LicenseSummary.SeatLicenseUsage!.Current!.DomainUsedSeats, usage.LicenseSummary.SeatLicenseUsage.Current.SystemUsedSeats));
        Assert.Equal("68/101", usage.LicenseSummary.SeatLicenseUsage.HistoryOfMaxConcurrent["30Days"]);
        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/Domains/LicenseUsageSummary").Single();
        Assert.Equal(["t-1"], call.QueryValues("tenantId"));
        Assert.Empty(call.QueryValues("domainId"));
        Assert.Equal(string.Empty, call.Body);
    }

    [Fact]
    public async Task Each_family_s_service_answers_its_own_tenants_client()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient v8 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        await using NetBrainClient r11 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        await using NetBrainClient r13 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        Assert.IsType<NetBrainV8TenantsClient>((await v8.GetServiceAsync(Ct)).Tenants);
        Assert.IsType<NetBrainR11TenantsClient>((await r11.GetServiceAsync(Ct)).Tenants);
        Assert.IsType<NetBrainR12TenantsClient>((await r13.GetServiceAsync(Ct)).Tenants);
    }

    [Fact]
    public async Task A_tenant_handle_makes_no_call_until_asked_and_then_sends_its_id()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenants\":[{\"tenantId\":\"t-9\",\"tenantName\":\"Lab\"}]"));
        fake.On("GET", "/V1/CMDB/Domains", _ => FakeNetBrain.Ok("\"domains\":[{\"domainId\":\"d-1\",\"domainName\":\"Core\",\"tenantId\":\"t-9\"}]"));
        fake.On("PUT", "/V3/CMDB/Tenants", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/Tenants/t-9", _ => FakeNetBrain.Ok());
        fake.On("POST", "/V1/CMDB/Tenants/Users", _ => FakeNetBrain.Ok());
        fake.On("POST", "/V3/CMDB/Domains", _ => FakeNetBrain.Ok("\"domainId\":\"d-2\""));
        fake.On("PUT", "/V3/CMDB/Domains", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainTenantsClient tenants = (await client.GetServiceAsync(Ct)).Tenants;
        NetBrainLicenseInfo foundation = new() { Modules = [new NetBrainLicenseItem { Name = "Foundation", Amount = 20 }] };
        int before = fake.Requests.Count;

        NetBrainTenantClient lab = tenants["t-9"];

        Assert.Equal(before, fake.Requests.Count);
        Assert.Equal(("t-9", "t-9"), (lab.TenantId, lab.ToString()));
        Assert.Throws<ArgumentException>(() => tenants[""]);
        Assert.Equal("Lab", (await lab.GetAsync(Ct)).Name);
        Assert.Equal("d-1", Assert.Single(await lab.GetDomainsAsync(Ct)).Id);
        await lab.UpdateAsync(new NetBrainTenantDefinition { Name = "Lab 2", License = foundation }, Ct);
        await lab.AddUsersAsync([new NetBrainTenantUserAssignment { UserName = "alice" }], Ct);
        Assert.Equal("d-2", await lab.CreateDomainAsync(new NetBrainDomainDefinition { Name = "Edge", License = foundation }, Ct));
        await lab.UpdateDomainAsync("d-2", new NetBrainDomainDefinition { Name = "Edge 2", License = foundation }, Ct);
        await lab.DeleteAsync(Ct);

        Assert.Equal(["t-9"], fake.Calls("GET", "/V1/CMDB/Domains").Single().QueryValues("tenantId"));
        Assert.StartsWith("{\"tenantId\":\"t-9\",", fake.Calls("PUT", "/V3/CMDB/Tenants").Single().Body, StringComparison.Ordinal);
        Assert.Equal("{\"tenantId\":\"t-9\",\"users\":[{\"userName\":\"alice\"}]}", fake.Calls("POST", "/V1/CMDB/Tenants/Users").Single().Body);
        Assert.StartsWith("{\"tenantId\":\"t-9\",\"domainName\":\"Edge\"", fake.Calls("POST", "/V3/CMDB/Domains").Single().Body, StringComparison.Ordinal);
        Assert.StartsWith("{\"tenantId\":\"t-9\",\"domainId\":\"d-2\"", fake.Calls("PUT", "/V3/CMDB/Domains").Single().Body, StringComparison.Ordinal);
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Tenants/t-9"));
    }

    [Fact]
    public async Task A_tenant_the_user_cannot_reach_is_null_to_Find_and_an_error_to_Get()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenants\":[{\"tenantId\":\"T-9\",\"tenantName\":\"Lab\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTenantsClient tenants = (await client.GetServiceAsync(Ct)).Tenants;

        Assert.Equal("Lab", (await tenants.FindAsync("t-9", Ct))?.Name);
        Assert.Null(await tenants.FindAsync("t-0", Ct));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => tenants["t-0"].GetAsync(Ct));
        Assert.Contains("t-0", missing.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Tenants_and_their_domains_are_found_by_name_in_any_case()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok("\"tenants\":[{\"tenantId\":\"t-1\",\"tenantName\":\"Initial Tenant\"},{\"tenantId\":\"t-9\",\"tenantName\":\"Lab\"}]"));
        fake.On("GET", "/V1/CMDB/Domains", _ => FakeNetBrain.Ok("\"domains\":[{\"domainId\":\"d-1\",\"domainName\":\"Production\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTenantsClient tenants = (await client.GetServiceAsync(Ct)).Tenants;

        NetBrainTenant lab = await tenants.GetByNameAsync("LAB", Ct);
        NetBrainDomain production = await tenants[lab.Id].GetDomainByNameAsync("production", Ct);

        Assert.Equal("t-9", lab.Id);
        Assert.Equal("d-1", production.Id);
        Assert.Null(await tenants.FindByNameAsync("t-9", Ct));
        Assert.Null(await tenants.FindDomainByNameAsync("t-9", "Staging", Ct));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => tenants.GetByNameAsync("Edge", Ct));
        Assert.Contains("'Edge'", missing.Message, StringComparison.Ordinal);
        await Assert.ThrowsAsync<NetBrainNotFoundException>(() => tenants.GetDomainByNameAsync("t-9", "Staging", Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => tenants.FindByNameAsync(" ", Ct));
        Assert.All(fake.Calls("GET", "/V1/CMDB/Domains"), c => Assert.Equal(["t-9"], c.QueryValues("tenantId")));
    }

    [Fact]
    public async Task The_8_x_family_s_tenant_handle_sends_the_8_x_bodies()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V1/CMDB/Tenants", _ => FakeNetBrain.Ok());
        fake.On("POST", "/V1/CMDB/Domains", _ => FakeNetBrain.Ok("\"domainId\":\"d-7\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainTenantClient lab = (await client.GetServiceAsync(Ct)).Tenants["t-1"];

        await lab.UpdateAsync(new NetBrainTenantDefinition { Name = "Lab 2" }, Ct);
        string domainId = await lab.CreateDomainAsync(new NetBrainDomainDefinition { Name = "Core", MaximumNodes = 5 }, Ct);

        Assert.Equal("d-7", domainId);
        Assert.Equal("{\"tenantId\":\"t-1\",\"tenantName\":\"Lab 2\"}", fake.Calls("PUT", "/V1/CMDB/Tenants").Single().Body);
        Assert.Equal("{\"tenantId\":\"t-1\",\"domainName\":\"Core\",\"maximumNodes\":5}", fake.Calls("POST", "/V1/CMDB/Domains").Single().Body);
    }
}
