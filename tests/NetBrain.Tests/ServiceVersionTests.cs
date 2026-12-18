// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Catalog;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;
using Community.NetBrain.Topology;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class ServiceVersionTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("8.01", NetBrainServiceVersion.V8)]
    [InlineData("10.0a", NetBrainServiceVersion.V8)]
    [InlineData("10.1.2", NetBrainServiceVersion.R11)]
    [InlineData("11.1b", NetBrainServiceVersion.R11)]
    [InlineData("12.3a", NetBrainServiceVersion.R12)]
    [InlineData("R13", NetBrainServiceVersion.R13)]
    [InlineData("14.0", NetBrainServiceVersion.R13)]
    public void A_reported_version_maps_to_its_family(string reported, NetBrainServiceVersion expected) =>
        Assert.Equal(expected, NetBrainProductVersion.FamilyOf(reported));

    [Theory]
    [InlineData("8.03", typeof(NetBrainV8Service))]
    [InlineData("11.1", typeof(NetBrainR11Service))]
    [InlineData("12.1", typeof(NetBrainR12Service))]
    [InlineData("13.0", typeof(NetBrainR13Service))]
    public async Task The_server_s_version_picks_its_service(string reported, Type expected)
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/ProductVersion", _ => FakeNetBrain.Ok("\"productVersion\":\"" + reported + "\""));
        await using NetBrainClient client = fake.Builder().Build();

        NetBrainService service = await client.GetServiceAsync(Ct);

        Assert.IsType(expected, service);
    }

    [Fact]
    public async Task A_server_that_does_not_serve_Get_Product_Version_is_taken_for_7_1_to_8_01_and_logged()
    {
        FakeLogCollector collector = new();
        using ILoggerFactory logging = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(new FakeLoggerProvider(collector)));
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/ProductVersion", _ => (System.Net.HttpStatusCode.NotFound, "<html>Not Found</html>"));
        await using NetBrainClient client = fake.Builder(logging).Build();

        NetBrainService service = await client.GetServiceAsync(Ct);

        Assert.IsType<NetBrainV8Service>(service);
        Assert.Single(fake.Calls("GET", "/V1/System/ProductVersion"));
        Assert.Contains(collector.GetSnapshot(), r => r.Id.Id == 1012);
    }

    [Fact]
    public async Task A_refusal_of_Get_Product_Version_other_than_HTTP_404_is_still_thrown()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/ProductVersion", _ => FakeNetBrain.Refuse(793001, "System framework level error"));
        await using NetBrainClient client = fake.Builder().Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(() => client.GetServiceAsync(Ct));

        Assert.Equal(793001, refusal.StatusCode);
    }

    [Fact]
    public async Task A_newer_service_than_the_server_s_is_refused_and_an_older_one_is_answered()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/ProductVersion", _ => FakeNetBrain.Ok("\"productVersion\":\"11.1b\""));
        await using NetBrainClient client = fake.Builder().Build();

        Assert.Equal(NetBrainApiErrorKind.NotSupported, (await Assert.ThrowsAsync<NetBrainApiException>(() => client.GetServiceAsync<NetBrainR12Service>(Ct))).Kind);
        Assert.IsType<NetBrainR11Service>(await client.GetServiceAsync<NetBrainR11Service>(Ct));
    }

    [Fact]
    public async Task A_pinned_family_is_not_asked_of_the_server()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        NetBrainR12Service service = await client.GetServiceAsync<NetBrainR12Service>(Ct);

        Assert.IsType<NetBrainR12TopologyClient>(service.Topology);
        Assert.Empty(fake.Requests);
    }

    [Fact]
    public async Task Group_devices_are_named_by_the_group_s_name_in_the_path_on_8x_and_by_a_path_query_from_R10_1()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices/GroupDevices/Core", _ => FakeNetBrain.Ok("\"devices\":[{\"id\":\"1\",\"hostname\":\"r1\"}]"));
        fake.On("GET", "/V1/CMDB/Devices/GroupDevices", _ => FakeNetBrain.Ok("\"devices\":[{\"id\":\"1\",\"hostname\":\"r1\"}]"));
        await using NetBrainClient v8 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        await using NetBrainClient r11 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();

        NetBrainService old = await v8.GetServiceAsync(Ct);
        NetBrainService modern = await r11.GetServiceAsync(Ct);
        IReadOnlyList<NetBrainDevice> a = await old.Devices.ListGroupDevicesAsync("Shared Device Groups/Core", Ct);
        IReadOnlyList<NetBrainDevice> b = await modern.Devices.ListGroupDevicesAsync("Shared Device Groups/Core", Ct);

        Assert.IsType<NetBrainV8DevicesClient>(old.Devices);
        Assert.Equal("r1", a.Single().Hostname);
        Assert.Equal("r1", b.Single().Hostname);
        Assert.Equal(["Shared Device Groups/Core"], fake.Calls("GET", "/V1/CMDB/Devices/GroupDevices").Single().QueryValues("path"));
    }

    [Fact]
    public async Task A_raw_call_to_an_endpoint_the_family_does_not_document_is_refused_before_sending()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);
        string r13Only = NetBrainClient.Catalog.Endpoints.First(e => e.ServiceVersions.SequenceEqual([NetBrainServiceVersion.R13]) && !e.Path.Contains('{', StringComparison.Ordinal)).Path;
        string method = NetBrainClient.Catalog.Endpoints.First(e => e.Path == r13Only).Method;

        Assert.Equal(NetBrainApiErrorKind.NotSupported, (await Assert.ThrowsAsync<NetBrainApiException>(() => service.SendAsync(new HttpMethod(method), r13Only, cancellationToken: Ct))).Kind);
        Assert.Empty(fake.Requests);
    }

    [Fact]
    public async Task The_8x_device_group_list_is_catalogued_for_every_family_as_its_examples_call_it()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/DeviceGroups", _ => FakeNetBrain.Ok("\"deviceGroups\":[{\"id\":\"g1\",\"name\":\"#BGP 64512\",\"type\":2}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        System.Text.Json.JsonElement reply = await (await client.GetServiceAsync(Ct)).SendAsync(HttpMethod.Get, "/V1/CMDB/DeviceGroups", cancellationToken: Ct);

        Assert.Equal("g1", reply.GetProperty("deviceGroups")[0].GetProperty("id").GetString());
        Assert.Equal([NetBrainServiceVersion.V8, NetBrainServiceVersion.R11, NetBrainServiceVersion.R12, NetBrainServiceVersion.R13],
            NetBrainClient.Catalog.Endpoints.Single(e => e.Method == "GET" && e.Path == "/V1/CMDB/DeviceGroups").ServiceVersions);
        Assert.DoesNotContain(NetBrainClient.Catalog.Endpoints, e => e.Path.StartsWith("/V1/CMDB/DeviceGroups/{groupname}", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task A_raw_call_answers_the_reply_s_json_after_its_status_is_checked()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Sites/ChildSites", _ => FakeNetBrain.Ok("\"sites\":[{\"sitePath\":\"My Network/HQ\"}]"));
        fake.On("GET", "/V1/CMDB/Sites/SiteInfo", _ => FakeNetBrain.Refuse(791006, "Site does not exist."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        System.Text.Json.JsonElement reply = await service.SendAsync(HttpMethod.Get, "/V1/CMDB/Sites/ChildSites?sitePath=My%20Network", cancellationToken: Ct);
        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(() => service.SendAsync(HttpMethod.Get, "/V1/CMDB/Sites/SiteInfo", cancellationToken: Ct));

        Assert.Equal("My Network/HQ", reply.GetProperty("sites")[0].GetProperty("sitePath").GetString());
        Assert.Equal(["My Network"], fake.Calls("GET", "/V1/CMDB/Sites/ChildSites").Single().QueryValues("sitePath"));
        Assert.Equal(NetBrainApiErrorKind.NotFound, refusal.Kind);
    }

    [Fact]
    public void The_catalog_lists_every_documented_endpoint_by_family()
    {
        Assert.Equal(258, NetBrainClient.Catalog.Endpoints.Count);
        Assert.Equal(245, NetBrainClient.Catalog.For(NetBrainServiceVersion.R13).Count());
        Assert.Equal("/V1/CMDB/Discovery/Tasks/{taskId}/Run", NetBrainClient.Catalog.Find(HttpMethod.Post, "/V1/CMDB/Discovery/Tasks/core-scan/Run")?.Path);
    }

    [Theory]
    [InlineData("GET", "/V2/System/nodeinfo", NetBrainServiceVersion.V8)]
    [InlineData("POST", "/V2/CMDB/Tenants", NetBrainServiceVersion.V8)]
    [InlineData("GET", "/V3/AAM/Applications", NetBrainServiceVersion.R12)]
    [InlineData("PUT", "/V1/CMDB/NetworkSettings/TelnetInfo/EnableAccount", NetBrainServiceVersion.R11)]
    public void An_endpoint_one_release_of_a_family_documents_is_available_in_that_family(string method, string path, NetBrainServiceVersion family)
    {
        NetBrainEndpoint endpoint = NetBrainClient.Catalog.Find(new HttpMethod(method), path) ?? throw new InvalidOperationException(path + " is not in the catalog.");

        Assert.True(endpoint.IsAvailableIn(family));
        Assert.False(endpoint.IsAvailableIn(NetBrainServiceVersion.R13));
    }

    [Theory]
    [InlineData("8.01", "8.0.1")]
    [InlineData("V8.03", "8.0.3")]
    [InlineData("R12.3a", "12.3")]
    [InlineData("R12.1", "12.1.4")]
    [InlineData("R10.0a", "10.0")]
    public void A_documentation_release_and_the_version_a_server_reports_for_it_are_one_release(string release, string reported) =>
        Assert.Equal(NetBrainProductVersion.ReleaseKey(release), NetBrainProductVersion.ReleaseKey(reported));

    [Theory]
    [InlineData("12.0.2", "R12")]
    [InlineData("12.2", "R12.1")]
    [InlineData("12.3", "R12.3a")]
    [InlineData("8.0.2", "V8.02")]
    [InlineData("13.0", "R13")]
    [InlineData("6.2", null)]
    public void A_server_s_version_falls_in_the_latest_release_not_newer_than_it(string reported, string? release) =>
        Assert.Equal(release, new NetBrainProductVersion { ProductVersion = reported }.Release);

    [Fact]
    public async Task A_call_its_release_added_after_the_server_s_is_refused_with_nothing_sent()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/ProductVersion", _ => FakeNetBrain.Ok("\"productVersion\":\"12.0.2\""));
        fake.On("GET", "/V3/CMDB/ADT/Manual/Tables/{id}", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().Build();
        NetBrainR12Service r12 = await client.GetServiceAsync<NetBrainR12Service>(Ct);

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(() => r12.Adt.GetTableAsync("t-1", Ct));

        Assert.Equal("R12", r12.Release);
        Assert.Equal(NetBrainApiErrorKind.NotSupported, refusal.Kind);
        Assert.Contains("from R12.1", refusal.Message, StringComparison.Ordinal);
        Assert.Empty(fake.Calls("GET", "/V3/CMDB/ADT/Manual/Tables/t-1"));
        NetBrainApiException untyped = await Assert.ThrowsAsync<NetBrainApiException>(() => r12.SendAsync(HttpMethod.Get, "/V3/CMDB/ADT/Manual/Tables/t-1", cancellationToken: Ct));
        Assert.Equal(NetBrainApiErrorKind.NotSupported, untyped.Kind);
    }

    [Theory]
    [InlineData("12.1.4", true)]
    [InlineData("12.0.2", false)]
    public async Task A_call_is_sent_when_the_release_documents_it_or_the_check_is_off(string reported, bool check)
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/System/ProductVersion", _ => FakeNetBrain.Ok("\"productVersion\":\"" + reported + "\""));
        fake.On("GET", "/V3/CMDB/ADT/Manual/Tables/t-1", _ => FakeNetBrain.Refuse(791006, "No such table."));
        await using NetBrainClient client = fake.Builder().WithReleaseCheck(check).Build();
        NetBrainR12Service r12 = await client.GetServiceAsync<NetBrainR12Service>(Ct);

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(() => r12.Adt.GetTableAsync("t-1", Ct));

        Assert.Equal(NetBrainApiErrorKind.NotFound, refusal.Kind);
        Assert.Single(fake.Calls("GET", "/V3/CMDB/ADT/Manual/Tables/t-1"));
    }

    [Fact]
    public async Task A_raw_call_takes_a_path_copied_with_ServicesAPI_API_in_front()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/DeviceGroups", _ => FakeNetBrain.Ok("\"deviceGroups\":[]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        await (await client.GetServiceAsync(Ct)).SendAsync(HttpMethod.Get, "/ServicesAPI/API/V1/CMDB/DeviceGroups", cancellationToken: Ct);

        Assert.Single(fake.Calls("GET", "/V1/CMDB/DeviceGroups"));
    }
}
