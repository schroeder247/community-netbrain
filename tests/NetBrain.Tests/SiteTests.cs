// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Threading.Channels;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;
using Community.NetBrain.Sites;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class SiteTests
{
    private const string Transactions = "/V1/CMDB/Sites/Transactions";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static FakeNetBrain WithTransactions(FakeNetBrain fake) => fake
        .On("POST", Transactions, _ => FakeNetBrain.Ok())
        .On("PUT", Transactions, _ => FakeNetBrain.Ok())
        .On("DELETE", Transactions, _ => FakeNetBrain.Ok())
        .On("POST", Transactions + "/Heartbeat", _ => FakeNetBrain.Ok());

    private static async Task<NetBrainService> ServiceAsync(NetBrainClient client) => await client.GetServiceAsync(Ct);

    private static JsonElement Body(FakeNetBrain fake, string method, string path) =>
        JsonElement.Parse(fake.Calls(method, path).Single().Body);

    private static string[] SiteCalls(FakeNetBrain fake) =>
        [.. fake.Requests.Where(r => r.Path.StartsWith("/V1/CMDB/Sites", StringComparison.OrdinalIgnoreCase)).Select(r => r.Method + " " + r.Path)];

    [Fact]
    public async Task A_site_is_asked_for_by_path_and_read_with_NetBrain_s_field_names()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Sites/SiteInfo", _ => FakeNetBrain.Ok(
            "\"siteInfo\":{\"siteId\":\"root-1\",\"sitePath\":\"My Network\",\"isContainer\":true,\"children\":[\"c-1\",\"c-2\"],\"siteType\":0,\"owner\":\"noc\"}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        NetBrainSite site = await (await ServiceAsync(client)).Sites.GetAsync(NetBrainSiteSelector.ByPath("My Network"), Ct);

        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/Sites/SiteInfo").Single();
        Assert.Equal(["My Network"], call.QueryValues("sitePath"));
        Assert.Empty(call.QueryValues("siteId"));
        Assert.Equal(("root-1", "My Network", "My Network", NetBrainSiteType.Root, true), (site.Id, site.Path.ToString(), site.Name, site.Type, site.IsContainer));
        Assert.Equal(["c-1", "c-2"], site.ChildIds!);
        Assert.Equal("noc", site.AdditionalProperties["owner"].GetString());
    }

    [Fact]
    public async Task A_site_written_as_a_list_of_one_as_in_NetBrain_s_first_sample_is_read_as_that_site()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Sites/SiteInfo", _ => FakeNetBrain.Ok(
            "\"siteInfo\":[{\"siteId\":\"s-9\",\"sitePath\":\"My Network/NA/US/\",\"isContainer\":false,\"siteType\":2}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainSite site = await (await ServiceAsync(client)).Sites.GetAsync(NetBrainSiteSelector.ById("s-9"), Ct);

        Assert.Equal(["s-9"], fake.Calls("GET", "/V1/CMDB/Sites/SiteInfo").Single().QueryValues("siteId"));
        Assert.Equal(("s-9", "US", NetBrainSiteType.Leaf, false), (site.Id, site.Name, site.Type, site.IsContainer));
        Assert.Null(site.ChildIds);
    }

    [Fact]
    public async Task Child_sites_are_asked_for_by_id_and_list_every_descendant_with_its_children()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Sites/ChildSites", _ => FakeNetBrain.Ok("\"sites\":["
            + "{\"siteId\":\"l-4\",\"sitePath\":\"My Network/C0/L4\",\"isContainer\":false,\"siteType\":2},"
            + "{\"siteId\":\"c-0\",\"sitePath\":\"My Network/C0\",\"isContainer\":true,\"children\":[\"l-4\"],\"siteType\":1}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        IReadOnlyList<NetBrainSite> sites = await (await ServiceAsync(client)).Sites.GetChildSitesAsync(NetBrainSiteSelector.ById("root-1"), Ct);

        Assert.Equal(["root-1"], fake.Calls("GET", "/V1/CMDB/Sites/ChildSites").Single().QueryValues("siteId"));
        Assert.Equal(["My Network/C0/L4", "My Network/C0"], sites.Select(s => s.Path.ToString()));
        Assert.Equal([NetBrainSiteType.Leaf, NetBrainSiteType.Container], sites.Select(s => s.Type!.Value));
        Assert.Equal(["l-4"], sites[1].ChildIds!);
    }

    [Fact]
    public async Task A_site_s_devices_are_read_as_devices_from_the_Devices_address()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Sites/Devices", _ => FakeNetBrain.Ok(
            "\"devices\":[{\"id\":\"d-1\",\"mgmtIP\":\"10.1.1.1\",\"hostname\":\"ber-core1\",\"deviceTypeName\":\"Cisco Router\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        IReadOnlyList<NetBrainDevice> devices = await (await ServiceAsync(client)).Sites.GetDevicesAsync(NetBrainSiteSelector.ByPath("My Network/EMEA/Berlin"), Ct);

        Assert.Equal(["My Network/EMEA/Berlin"], fake.Calls("GET", "/V1/CMDB/Sites/Devices").Single().QueryValues("sitePath"));
        NetBrainDevice device = Assert.Single(devices);
        Assert.Equal(("d-1", "ber-core1", "10.1.1.1", "Cisco Router"), (device.Id, device.Hostname, device.ManagementIp?.ToString(), device.DeviceType));
    }

    [Fact]
    public async Task Changes_are_made_between_beginning_and_committing_and_the_commit_releases_the_lock()
    {
        using FakeNetBrain fake = WithTransactions(new FakeNetBrain());
        fake.On("POST", "/V1/CMDB/Sites/Leaf", _ => FakeNetBrain.Ok());
        fake.On("POST", "/V1/CMDB/Sites/Devices", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainSitesClient sites = (await ServiceAsync(client)).Sites;

        bool committed;
        await using (NetBrainSiteTransaction transaction = await sites.BeginTransactionAsync(cancellationToken: Ct))
        {
            await sites["My Network/EMEA/Berlin"].CreateLeafAsync(Ct);
            await sites.AddDevicesAsync(NetBrainSiteSelector.ByPath("My Network/EMEA/Berlin"), ["ber-core1"], Ct);
            await transaction.CommitAsync(rebuildSite: true, Ct);
            committed = transaction.IsCommitted && !transaction.IsOpen;
        }

        Assert.True(committed);
        Assert.Equal(["POST " + Transactions, "POST /V1/CMDB/Sites/Leaf", "POST /V1/CMDB/Sites/Devices", "PUT " + Transactions, "DELETE " + Transactions], SiteCalls(fake));
        Assert.True(Body(fake, "PUT", Transactions).GetProperty("rebuildSite").GetBoolean());
        Assert.Equal("My Network/EMEA/Berlin", Body(fake, "POST", "/V1/CMDB/Sites/Leaf").GetProperty("sitePath").GetString());
    }

    [Fact]
    public async Task A_failed_change_is_never_committed_and_disposing_discards_the_transaction()
    {
        using FakeNetBrain fake = WithTransactions(new FakeNetBrain());
        fake.On("POST", "/V1/CMDB/Sites/Devices", _ => FakeNetBrain.Refuse(791006, "site with path My Network/Nowhere does not exist."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainSitesClient sites = (await ServiceAsync(client)).Sites;

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () =>
        {
            await using NetBrainSiteTransaction transaction = await sites.BeginTransactionAsync(cancellationToken: Ct);
            await sites.AddDevicesAsync(NetBrainSiteSelector.ByPath("My Network/Nowhere"), ["r1"], Ct);
            await transaction.CommitAsync(cancellationToken: Ct);
        });

        Assert.Equal(NetBrainApiErrorKind.NotFound, refusal.Kind);
        Assert.Empty(fake.Calls("PUT", Transactions));
        Assert.Single(fake.Calls("DELETE", Transactions));
    }

    [Fact]
    public async Task A_refused_commit_leaves_the_transaction_open_until_disposing_discards_it()
    {
        using FakeNetBrain fake = WithTransactions(new FakeNetBrain());
        fake.On("PUT", Transactions, _ => FakeNetBrain.Refuse(792100, "No transaction for site modification opertaion"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainSitesClient sites = (await ServiceAsync(client)).Sites;
        NetBrainSiteTransaction transaction = await sites.BeginTransactionAsync(cancellationToken: Ct);

        await Assert.ThrowsAsync<NetBrainApiException>(() => transaction.CommitAsync(cancellationToken: Ct));
        bool openAfterRefusal = transaction.IsOpen;
        int deletesBeforeDispose = fake.Calls("DELETE", Transactions).Count;
        await transaction.DisposeAsync();

        Assert.True(openAfterRefusal);
        Assert.Equal(0, deletesBeforeDispose);
        Assert.False(transaction.IsCommitted);
        Assert.Single(fake.Calls("DELETE", Transactions));
    }

    [Fact]
    public async Task A_change_without_an_open_transaction_is_refused_before_it_is_sent()
    {
        using FakeNetBrain fake = WithTransactions(new FakeNetBrain());
        fake.On("POST", "/V1/CMDB/Sites/Leaf", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainSitesClient sites = (await ServiceAsync(client)).Sites;

        await Assert.ThrowsAsync<InvalidOperationException>(() => sites["My Network/A"].CreateLeafAsync(Ct));
        await using (NetBrainSiteTransaction transaction = await sites.BeginTransactionAsync(cancellationToken: Ct))
        {
            await transaction.CommitAsync(cancellationToken: Ct);
        }
        await Assert.ThrowsAsync<InvalidOperationException>(() => sites.DeleteAsync(NetBrainSiteSelector.ByPath("My Network/A"), Ct));

        Assert.Empty(fake.Calls("POST", "/V1/CMDB/Sites/Leaf"));
        Assert.Empty(fake.Calls("DELETE", "/V1/CMDB/Sites"));
    }

    [Fact]
    public async Task A_client_opens_one_transaction_at_a_time_as_NetBrain_keeps_one_per_session()
    {
        using FakeNetBrain fake = WithTransactions(new FakeNetBrain());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainSitesClient sites = (await ServiceAsync(client)).Sites;
        NetBrainSiteTransaction first = await sites.BeginTransactionAsync(cancellationToken: Ct);

        await Assert.ThrowsAsync<InvalidOperationException>(() => sites.BeginTransactionAsync(cancellationToken: Ct));
        await first.RollbackAsync(Ct);
        await using NetBrainSiteTransaction second = await sites.BeginTransactionAsync(cancellationToken: Ct);

        Assert.Equal(["POST " + Transactions, "DELETE " + Transactions, "POST " + Transactions], SiteCalls(fake));
        Assert.True(second.IsOpen);
        await Assert.ThrowsAsync<InvalidOperationException>(() => first.CommitAsync(cancellationToken: Ct));
    }

    [Fact]
    public async Task An_open_transaction_sends_a_heartbeat_every_interval_and_none_once_it_has_ended()
    {
        FakeTimeProvider time = new();
        Channel<bool> beats = Channel.CreateUnbounded<bool>();
        using FakeNetBrain fake = WithTransactions(new FakeNetBrain());
        fake.On("POST", Transactions + "/Heartbeat", _ =>
        {
            beats.Writer.TryWrite(true);
            return FakeNetBrain.Ok();
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainSitesClient sites = (await ServiceAsync(client)).Sites;

        int beforeTheInterval;
        await using (await sites.BeginTransactionAsync(TimeSpan.FromSeconds(10), Ct))
        {
            time.Advance(TimeSpan.FromSeconds(9));
            beforeTheInterval = fake.Calls("POST", Transactions + "/Heartbeat").Count;
            // Each heartbeat's handler is the signal that the next pause is already running; moving the clock ends it.
            time.Advance(TimeSpan.FromSeconds(1));
            await beats.Reader.ReadAsync(Ct);
            time.Advance(TimeSpan.FromSeconds(10));
            await beats.Reader.ReadAsync(Ct);
        }
        time.Advance(TimeSpan.FromMinutes(1));

        Assert.Equal(0, beforeTheInterval);
        Assert.Equal(2, fake.Calls("POST", Transactions + "/Heartbeat").Count);
        Assert.Single(fake.Calls("DELETE", Transactions));
        Assert.False(beats.Reader.TryRead(out _));
    }

    [Fact]
    public async Task A_heartbeat_interval_NetBrain_would_outlast_is_refused()
    {
        using FakeNetBrain fake = WithTransactions(new FakeNetBrain());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainSitesClient sites = (await ServiceAsync(client)).Sites;

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => sites.BeginTransactionAsync(TimeSpan.FromSeconds(30), Ct));

        Assert.Empty(fake.Calls("POST", Transactions));
    }

    [Fact]
    public async Task A_transaction_NetBrain_cannot_end_is_logged_on_dispose_not_thrown()
    {
        FakeLogCollector collector = new();
        using ILoggerFactory logging = LoggerFactory.Create(b => b.AddProvider(new FakeLoggerProvider(collector)));
        using FakeNetBrain fake = WithTransactions(new FakeNetBrain());
        fake.On("DELETE", Transactions, _ => FakeNetBrain.Refuse(793001, "Inner exception."));
        await using NetBrainClient client = fake.Builder(logging).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainSitesClient sites = (await ServiceAsync(client)).Sites;

        NetBrainSiteTransaction transaction = await sites.BeginTransactionAsync(cancellationToken: Ct);
        await transaction.DisposeAsync();

        Assert.Single(fake.Calls("DELETE", Transactions));
        Assert.Contains(collector.GetSnapshot(), r => r.Id.Id == 1105);
        Assert.False(transaction.IsOpen);
    }

    [Fact]
    public async Task Sites_are_created_with_isContainer_as_a_Boolean_and_a_site_is_deleted_by_a_path_query()
    {
        using FakeNetBrain fake = WithTransactions(new FakeNetBrain());
        fake.On("POST", "/V1/CMDB/Sites", _ => FakeNetBrain.Ok());
        fake.On("POST", "/V1/CMDB/Sites/Parent", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/Sites", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainSitesClient sites = (await ServiceAsync(client)).Sites;

        await using (NetBrainSiteTransaction transaction = await sites.BeginTransactionAsync(cancellationToken: Ct))
        {
            await sites.CreateAsync([new() { Path = new("My Network/EU"), IsContainer = true }, new() { Path = new("My Network/EU/Paris"), IsContainer = false }], Ct);
            await sites.CreateContainerAsync(new NetBrainSitePath("My Network/APAC"), Ct);
            await sites.DeleteAsync(NetBrainSiteSelector.ByPath("My Network/Old"), Ct);
            await transaction.CommitAsync(cancellationToken: Ct);
        }

        JsonElement created = Body(fake, "POST", "/V1/CMDB/Sites").GetProperty("sites");
        Assert.Equal(["My Network/EU", "My Network/EU/Paris"], created.EnumerateArray().Select(s => s.GetProperty("sitePath").GetString()));
        Assert.Equal([JsonValueKind.True, JsonValueKind.False], created.EnumerateArray().Select(s => s.GetProperty("isContainer").ValueKind));
        Assert.Equal("My Network/APAC", Body(fake, "POST", "/V1/CMDB/Sites/Parent").GetProperty("sitePath").GetString());
        FakeNetBrain.Recorded deleted = fake.Calls("DELETE", "/V1/CMDB/Sites").Single();
        Assert.Equal(["My Network/Old"], deleted.QueryValues("sitePath"));
        Assert.Equal(string.Empty, deleted.Body);
    }

    [Fact]
    public async Task Site_devices_are_added_replaced_and_removed_with_a_JSON_body_as_NetBrain_s_examples_send_them()
    {
        using FakeNetBrain fake = WithTransactions(new FakeNetBrain());
        fake.On("POST", "/V1/CMDB/Sites/Devices", _ => FakeNetBrain.Ok());
        fake.On("PUT", "/V1/CMDB/Sites/Devices", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/Sites/Devices", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainSitesClient sites = (await ServiceAsync(client)).Sites;

        await using (NetBrainSiteTransaction transaction = await sites.BeginTransactionAsync(cancellationToken: Ct))
        {
            await sites.AddDevicesAsync(NetBrainSiteSelector.ById("s-1"), ["r1", "r2"], Ct);
            await sites.ReplaceDevicesAsync(NetBrainSiteSelector.ByPath("My Network/B"), [], Ct);
            await sites.RemoveDevicesAsync(NetBrainSiteSelector.ByPath("My Network/C"), ["r3"], Ct);
            await transaction.CommitAsync(cancellationToken: Ct);
        }

        JsonElement added = Body(fake, "POST", "/V1/CMDB/Sites/Devices");
        Assert.Equal("s-1", added.GetProperty("siteId").GetString());
        Assert.False(added.TryGetProperty("sitePath", out _));
        Assert.False(added.TryGetProperty("sitesId", out _));
        Assert.Equal(["r1", "r2"], added.GetProperty("devices").EnumerateArray().Select(d => d.GetString()));
        Assert.Equal(0, Body(fake, "PUT", "/V1/CMDB/Sites/Devices").GetProperty("devices").GetArrayLength());
        FakeNetBrain.Recorded removed = fake.Calls("DELETE", "/V1/CMDB/Sites/Devices").Single();
        Assert.Equal("My Network/C", JsonElement.Parse(removed.Body).GetProperty("sitePath").GetString());
        Assert.Equal(["r3"], JsonElement.Parse(removed.Body).GetProperty("devices").EnumerateArray().Select(d => d.GetString()));
        Assert.Empty(removed.QueryValues("sitePath"));
    }

    [Theory]
    [InlineData(NetBrainServiceVersion.V8, false)]
    [InlineData(NetBrainServiceVersion.R11, true)]
    [InlineData(NetBrainServiceVersion.R12, true)]
    [InlineData(NetBrainServiceVersion.R13, true)]
    public async Task Site_properties_and_dynamic_search_are_offered_from_the_R11_family_on(NetBrainServiceVersion family, bool offered)
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(family).Build();

        NetBrainService service = await ServiceAsync(client);

        Assert.Equal(offered, service.Sites is NetBrainR11SitesClient);
        Assert.Equal(offered, service is NetBrainR11Service r11 && ReferenceEquals(r11.Sites, service.Sites));
    }

    [Fact]
    public async Task Site_properties_are_asked_for_with_property_true_and_carry_their_site()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Sites/SiteInfo", _ => FakeNetBrain.Ok("\"siteInfo\":{\"properties\":{\"name\":\"Berlin\",\"region\":\"EMEA\",\"locAdr\":\"Alexanderplatz 1\","
            + "\"employeeNum\":\"40\",\"deviceNum\":8,\"contactName\":null,\"siteType\":\"Regional Office\",\"customizedInfo\":{\"tags\":\"core\"}},"
            + "\"siteId\":\"s-7\",\"sitePath\":\"My Network/EMEA/Berlin\",\"isContainer\":false,\"children\":null,\"siteType\":2}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR11Service r11 = await client.GetServiceAsync<NetBrainR11Service>(Ct);

        NetBrainSiteProperties properties = await r11.Sites.GetPropertiesAsync(NetBrainSiteSelector.ByPath("My Network/EMEA/Berlin"), Ct);

        Assert.Equal(["true"], fake.Calls("GET", "/V1/CMDB/Sites/SiteInfo").Single().QueryValues("property"));
        Assert.Equal(("My Network/EMEA/Berlin", "s-7", "Berlin", "EMEA", "Alexanderplatz 1"), (properties.SitePath.ToString(), properties.SiteId, properties.Name, properties.Region, properties.Location));
        Assert.Equal((40, 8, "Regional Office"), (properties.EmployeeCount!.Value, properties.DeviceCount!.Value, properties.SiteType));
        Assert.Null(properties.ContactName);
        Assert.Equal("core", properties.CustomizedInfo!["tags"].GetString());
    }

    [Fact]
    public async Task Setting_properties_sends_the_writable_ones_under_NetBrain_s_names_and_never_the_name_or_device_count()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V1/CMDB/Sites/SiteInfo", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainR11Service r11 = await client.GetServiceAsync<NetBrainR11Service>(Ct);
        NetBrainSiteProperties read = new() { SitePath = new("My Network/Elsewhere"), Name = "Berlin", DeviceCount = 8, Region = "EMEA", Location = "Alexanderplatz 1", EmployeeCount = 40 };

        await r11.Sites.SetPropertiesAsync(NetBrainSiteSelector.ByPath("My Network/EMEA/Berlin"), read with { Region = "Europe" }, NetBrainSiteType.Leaf, Ct);

        JsonElement body = Body(fake, "PUT", "/V1/CMDB/Sites/SiteInfo");
        Assert.Equal("My Network/EMEA/Berlin", body.GetProperty("sitePath").GetString());
        Assert.Equal(2, body.GetProperty("siteCategory").GetInt32());
        JsonElement properties = body.GetProperty("properties");
        Assert.Equal(("Europe", "Alexanderplatz 1", 40), (properties.GetProperty("region").GetString(), properties.GetProperty("locAdr").GetString(), properties.GetProperty("employeeNum").GetInt32()));
        Assert.Equal(["region", "locAdr", "employeeNum"], properties.EnumerateObject().Select(p => p.Name));
    }

    [Fact]
    public async Task A_dynamic_search_is_sent_in_a_transaction_as_an_object_with_numeric_codes()
    {
        using FakeNetBrain fake = WithTransactions(new FakeNetBrain());
        fake.On("PUT", "/V1/CMDB/Sites/Leaf/DynamicSearch", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainR11Service r11 = await client.GetServiceAsync<NetBrainR11Service>(Ct);
        NetBrainSiteDynamicSearch search = new()
        {
            Expression = "A and B",
            Conditions =
            [
                new() { Schema = "subType", Operator = NetBrainSiteSearchOperator.Matches, Expression = "rootType" },
                new() { Schema = "hasEIGRPConfig", Operator = NetBrainSiteSearchOperator.Matches, Expression = "False", FieldType = NetBrainSiteSearchFieldType.TrueOrFalse },
            ],
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => r11.Sites.SetDynamicSearchAsync(NetBrainSiteSelector.ById("s-7"), search, Ct));
        await using (NetBrainSiteTransaction transaction = await r11.Sites.BeginTransactionAsync(cancellationToken: Ct))
        {
            await r11.Sites.SetDynamicSearchAsync(NetBrainSiteSelector.ById("s-7"), search, Ct);
            await transaction.CommitAsync(rebuildSite: true, Ct);
        }

        JsonElement body = Body(fake, "PUT", "/V1/CMDB/Sites/Leaf/DynamicSearch");
        Assert.Equal("s-7", body.GetProperty("siteId").GetString());
        JsonElement filter = body.GetProperty("filter");
        Assert.Equal(JsonValueKind.Object, filter.ValueKind);
        Assert.Equal("A and B", filter.GetProperty("expression").GetString());
        JsonElement[] conditions = [.. filter.GetProperty("conditions").EnumerateArray()];
        Assert.Equal(("subType", 0, "rootType"), (conditions[0].GetProperty("schema").GetString(), conditions[0].GetProperty("operator").GetInt32(), conditions[0].GetProperty("expression").GetString()));
        Assert.False(conditions[0].TryGetProperty("fieldType", out _));
        Assert.Equal(2, conditions[1].GetProperty("fieldType").GetInt32());
    }

    [Fact]
    public void A_site_is_named_by_a_path_or_an_id_never_by_neither()
    {
        Assert.Throws<ArgumentException>(() => NetBrainSiteSelector.ByPath(" "));
        Assert.Throws<ArgumentNullException>(() => NetBrainSiteSelector.ById(null!));
        Assert.Equal((null, "s-1"), (NetBrainSiteSelector.ById("s-1").Path, NetBrainSiteSelector.ById("s-1").Id));
        Assert.Equal(NetBrainSiteSelector.ByPath("My Network/A"), NetBrainSiteSelector.ByPath("My Network/A"));
    }
}
