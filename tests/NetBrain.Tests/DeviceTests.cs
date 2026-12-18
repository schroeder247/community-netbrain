// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class DeviceTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string Devices(int from, int count) => "\"devices\":[" + string.Join(",", Enumerable.Range(from, count).Select(i =>
        string.Create(CultureInfo.InvariantCulture, $"{{\"id\":\"{i}\",\"name\":\"r{i}\",\"mgmtIP\":\"10.0.0.{i}\",\"subTypeName\":\"Cisco Router\",\"vendor\":\"Cisco\"}}"))) + "]";

    [Fact]
    public async Task Devices_are_read_a_page_at_a_time_until_a_short_page()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices", r =>
        {
            int skip = int.Parse(r.QueryValues("skip").Single(), CultureInfo.InvariantCulture);
            return FakeNetBrain.Ok(Devices(skip, skip < 20 ? 10 : 5));
        });
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        List<NetBrainDevice> devices = await service.Devices.EnumerateAsync(new NetBrainDeviceQuery().WithPageSize(10), Ct).ToListAsync(Ct);

        Assert.Equal(Enumerable.Range(0, 25).Select(i => "r" + i), devices.Select(d => d.Hostname));
        Assert.Equal(["0", "10", "20"], fake.Calls("GET", "/V1/CMDB/Devices").Select(r => r.QueryValues("skip").Single()));
        Assert.All(fake.Calls("GET", "/V1/CMDB/Devices"), r => Assert.Equal(["1"], r.QueryValues("version")));
    }

    [Fact]
    public async Task Reading_stops_asking_for_pages_when_the_caller_stops_reading()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices", r => FakeNetBrain.Ok(Devices(int.Parse(r.QueryValues("skip").Single(), CultureInfo.InvariantCulture), 10)));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        List<NetBrainDevice> first = await service.Devices.EnumerateAsync(new NetBrainDeviceQuery().WithPageSize(10), Ct).Take(13).ToListAsync(Ct);

        Assert.Equal(13, first.Count);
        Assert.Equal(2, fake.Calls("GET", "/V1/CMDB/Devices").Count);
    }

    [Fact]
    public async Task A_LINQ_condition_becomes_NetBrain_s_own_hostname_and_filter_parameters()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices", _ => FakeNetBrain.Ok(Devices(1, 1)));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);
        string site = "My Network/HQ";
        string[] core = ["core1", "core2"];

        await service.Devices.EnumerateAsync(d => d.Vendor == "Cisco" && d.Site == site && core.Contains(d.Hostname) && d.GetAttribute("owner") == "noc", Ct).ToListAsync(Ct);

        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/Devices").Single();
        Assert.Equal(["core1", "core2"], call.QueryValues("hostname"));
        Assert.Equal("{\"vendor\":\"Cisco\",\"site\":\"My Network/HQ\",\"owner\":\"noc\"}", call.QueryValues("filter").Single());
    }

    [Fact]
    public void A_LINQ_condition_NetBrain_cannot_filter_by_is_refused_not_filtered_locally()
    {
        NotSupportedException refusal = Assert.Throws<NotSupportedException>(() => new NetBrainDeviceQuery().Where(d => d.Hostname.StartsWith("core", StringComparison.Ordinal)));

        Assert.Contains("Filter anything else from the results with LINQ", refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_device_reads_the_field_names_of_either_release_family()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices", _ => FakeNetBrain.Ok("\"devices\":["
            + "{\"id\":\"a\",\"hostname\":\"old\",\"mgmtIP\":\"10.1.1.1\",\"deviceTypeName\":\"Cisco Switch\",\"firstDiscoverTime\":\"2022-10-21T13:27:16Z\"},"
            + "{\"id\":\"b\",\"name\":\"new\",\"mgmtIP\":\"\",\"subTypeName\":\"Arista Switch\",\"fDiscoveryTime\":\"2025-01-03T20:29:36Z\",\"sn\":\"XYZ\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        List<NetBrainDevice> devices = await (await client.GetServiceAsync(Ct)).Devices.EnumerateAsync(cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal(("old", "Cisco Switch", "10.1.1.1"), (devices[0].Hostname, devices[0].DeviceType, devices[0].ManagementAddress?.ToString()));
        Assert.Equal(new DateTimeOffset(2022, 10, 21, 13, 27, 16, TimeSpan.Zero), devices[0].FirstDiscovered);
        Assert.Equal(("new", "Arista Switch", "XYZ"), (devices[1].Hostname, devices[1].DeviceType, devices[1].SerialNumber));
        Assert.Null(devices[1].ManagementIp);
    }

    [Fact]
    public async Task A_refusal_that_arrives_as_an_HTTP_error_still_carries_NetBrain_s_code()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices/Attributes", _ => (System.Net.HttpStatusCode.Forbidden, "{\"statusCode\":795003,\"statusDescription\":\"Insufficient permissions\"}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () => await (await client.GetServiceAsync(Ct)).Devices.GetAttributesAsync("core1", cancellationToken: Ct));

        Assert.Equal((795003, NetBrainApiErrorKind.Permission, 403), (refusal.StatusCode, refusal.Kind, refusal.HttpStatus));
    }

    [Fact]
    public async Task A_refusal_that_arrives_as_HTTP_200_is_thrown_with_its_kind()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/DataEngine/DeviceData/Configuration", _ => FakeNetBrain.Refuse(791006, "Device does not exist."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () => await (await client.GetServiceAsync(Ct)).Devices.GetConfigurationAsync("ghost", Ct));

        Assert.Equal((791006, NetBrainApiErrorKind.NotFound, 200), (refusal.StatusCode, refusal.Kind, refusal.HttpStatus));
        Assert.Equal("/V1/CMDB/DataEngine/DeviceData/Configuration", refusal.Path);
    }

    [Fact]
    public async Task One_device_is_asked_for_with_the_smallest_page_NetBrain_accepts()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices", _ => FakeNetBrain.Ok(Devices(1, 1)));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainDevice? device = await (await client.GetServiceAsync(Ct)).Devices.GetAsync("r1", Ct);

        Assert.Equal("r1", device?.Hostname);
        Assert.Equal(["10"], fake.Calls("GET", "/V1/CMDB/Devices").Single().QueryValues("limit"));
    }

    [Theory]
    [InlineData(9)]
    [InlineData(101)]
    public void A_page_size_outside_NetBrain_s_range_is_refused(int size) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new NetBrainDeviceQuery().WithPageSize(size));

    [Fact]
    public async Task Filtering_by_device_type_on_8x_is_refused_since_8x_cannot_filter_on_it()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        Assert.Equal(NetBrainApiErrorKind.NotSupported, (await Assert.ThrowsAsync<NetBrainApiException>(async () => await service.Devices.EnumerateAsync(d => d.DeviceType == "Cisco Router", Ct).ToListAsync(Ct))).Kind);

        Assert.Empty(fake.Calls("GET", "/V1/CMDB/Devices"));
    }

    [Fact]
    public async Task Two_LINQ_conditions_on_one_field_joined_by_and_narrow_rather_than_widen()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices", _ => FakeNetBrain.Ok(Devices(1, 1)));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);
        string[] core = ["core1", "core2", "core3"];
        string[] east = ["core2", "core3", "edge1"];

        await service.Devices.EnumerateAsync(d => core.Contains(d.Hostname) && east.Contains(d.Hostname), Ct).ToListAsync(Ct);

        Assert.Equal(["core2", "core3"], fake.Calls("GET", "/V1/CMDB/Devices").Single().QueryValues("hostname"));
    }

    [Fact]
    public async Task A_LINQ_condition_that_contradicts_itself_matches_no_device_and_asks_NetBrain_nothing()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices", _ => FakeNetBrain.Ok(Devices(1, 3)));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        List<NetBrainDevice> vendors = await service.Devices.EnumerateAsync(d => d.Vendor == "Cisco" && d.Vendor == "Juniper", Ct).ToListAsync(Ct);
        List<NetBrainDevice> hosts = await service.Devices.EnumerateAsync(d => d.Hostname == "core1" && d.Hostname == "core2", Ct).ToListAsync(Ct);
        List<NetBrainDevice> same = await service.Devices.EnumerateAsync(d => d.Vendor == "Cisco" && d.Vendor == "Cisco", Ct).ToListAsync(Ct);

        Assert.Empty(vendors);
        Assert.Empty(hosts);
        Assert.Equal(3, same.Count);
        Assert.Equal("{\"vendor\":\"Cisco\"}", fake.Calls("GET", "/V1/CMDB/Devices").Single().QueryValues("filter").Single());
    }
}
