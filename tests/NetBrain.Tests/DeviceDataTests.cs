// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class DeviceDataTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly NetBrainAttributeDefinition s_table = new()
    {
        Name = "circuits",
        DataType = NetBrainAttributeDataType.Table,
        DisplayName = "Circuits",
        Columns = [new() { Name = "id", DataType = NetBrainAttributeDataType.Text, IsKey = true }, new() { Name = "speed", DataType = NetBrainAttributeDataType.WholeNumber }],
    };

    [Fact]
    public async Task A_new_device_attribute_is_sent_with_NetBrain_s_names_and_types()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Devices/Attributes", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainAttributeDefinition owner = new()
        {
            Name = "owner",
            DataType = NetBrainAttributeDataType.List,
            DisplayName = "Owner",
            DeviceTypes = ["Cisco Router"],
            ItemDataType = NetBrainAttributeDataType.Text,
            FullSearch = true,
        };

        await (await client.GetServiceAsync(Ct)).Devices.CreateAttributeAsync(owner, Ct);

        JsonElement body = JsonElement.Parse(fake.Calls("POST", "/V1/CMDB/Devices/Attributes").Single().Body);
        Assert.Equal("owner", body.GetProperty("attributeName").GetString());
        Assert.Equal("Owner", body.GetProperty("attributeDisplayName").GetString());
        Assert.Equal(["Cisco Router"], body.GetProperty("deviceTypeNames").EnumerateArray().Select(e => e.GetString()));
        Assert.Equal("list", body.GetProperty("dataType").GetString());
        Assert.Equal("string", body.GetProperty("subDataType").GetString());
        Assert.True(body.GetProperty("isFullSearch").GetBoolean());
        Assert.False(body.TryGetProperty("interfaceType", out _));
    }

    [Fact]
    public async Task A_device_attribute_for_every_device_type_sends_an_explicit_null_and_its_search_flag()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Devices/Attributes", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        await (await client.GetServiceAsync(Ct)).Devices.CreateAttributeAsync(new() { Name = "rack", DataType = NetBrainAttributeDataType.Text }, Ct);

        JsonElement body = JsonElement.Parse(fake.Calls("POST", "/V1/CMDB/Devices/Attributes").Single().Body);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("deviceTypeNames").ValueKind);
        Assert.False(body.GetProperty("isFullSearch").GetBoolean());
        Assert.False(body.TryGetProperty("subDataType", out _));
    }

    [Theory]
    [InlineData(NetBrainServiceVersion.V8, true)]
    [InlineData(NetBrainServiceVersion.R11, false)]
    [InlineData(NetBrainServiceVersion.R12, true)]
    [InlineData(NetBrainServiceVersion.R13, true)]
    public async Task A_table_attribute_s_columns_go_where_the_family_s_page_puts_them(NetBrainServiceVersion family, bool inSubDataType)
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Devices/Attributes", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(family).Build();

        await (await client.GetServiceAsync(Ct)).Devices.CreateAttributeAsync(s_table, Ct);

        JsonElement body = JsonElement.Parse(fake.Calls("POST", "/V1/CMDB/Devices/Attributes").Single().Body);
        JsonElement columns = body.GetProperty(inSubDataType ? "subDataType" : "columns");
        Assert.False(body.TryGetProperty(inSubDataType ? "columns" : "subDataType", out _));
        Assert.Equal("table", body.GetProperty("dataType").GetString());
        Assert.Equal(("id", "string", true), (columns[0].GetProperty("name").GetString(), columns[0].GetProperty("dataType").GetString(), columns[0].GetProperty("isKey").GetBoolean()));
        Assert.Equal("int", columns[1].GetProperty("dataType").GetString());
    }

    [Fact]
    public async Task A_table_attribute_without_columns_is_refused_before_sending()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        await Assert.ThrowsAsync<ArgumentException>(() => service.Devices.CreateAttributeAsync(new() { Name = "circuits", DataType = NetBrainAttributeDataType.Table }, Ct));
        Assert.Empty(fake.Requests);
    }

    [Fact]
    public async Task A_device_attribute_is_deleted_by_its_name_in_the_path()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/Devices/Attributes/rack position", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        await (await client.GetServiceAsync(Ct)).Devices.DeleteAttributeAsync("rack position", Ct);

        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Devices/Attributes/rack position"));
    }

    [Fact]
    public async Task Device_data_is_asked_for_with_the_page_s_parameter_names_and_its_kind_as_a_code()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices/DeviceRawData", _ => FakeNetBrain.Ok("\"content\":\"Cisco IOS 15.2\",\"retrievalTime\":\"2019-04-16T14:53:29Z\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        NetBrainDeviceData data = await (await client.GetServiceAsync(Ct)).Devices.GetDataAsync(
            new NetBrainDeviceDataQuery { Kind = NetBrainDeviceDataKind.CommandOutput, ManagementIp = IPAddress.Parse("10.0.0.1"), Command = "show version", TableName = "ignored" }, Ct);

        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/Devices/DeviceRawData").Single();
        Assert.Equal(["10.0.0.1"], call.QueryValues("IP"));
        Assert.Equal(["2"], call.QueryValues("dataType"));
        Assert.Equal(["show version"], call.QueryValues("cmd"));
        Assert.Empty(call.QueryValues("hostname"));
        Assert.Empty(call.QueryValues("tableName"));
        Assert.Equal(("10.0.0.1", "Cisco IOS 15.2"), (data.Device, data.Content));
        Assert.Equal(new DateTimeOffset(2019, 4, 16, 14, 53, 29, TimeSpan.Zero), data.RetrievedAt);
    }

    [Fact]
    public async Task Device_data_without_a_retrieval_time_has_none_rather_than_year_one()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices/DeviceRawData", _ => FakeNetBrain.Ok("\"content\":\"ip route\",\"retrievalTime\":\"0001-01-01T00:00:00\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainDeviceData data = await (await client.GetServiceAsync(Ct)).Devices.GetDataAsync(
            new NetBrainDeviceDataQuery { Kind = NetBrainDeviceDataKind.DataTable, Hostname = "core1", TableName = "routeTable", Vrf = "mgmt" }, Ct);

        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/Devices/DeviceRawData").Single();
        Assert.Equal(("core1", "1", "routeTable", "mgmt"), (call.QueryValues("hostname").Single(), call.QueryValues("dataType").Single(), call.QueryValues("tableName").Single(), call.QueryValues("vrf").Single()));
        Assert.Null(data.RetrievedAt);
    }

    [Fact]
    public async Task A_data_table_read_without_its_table_name_is_refused_before_sending()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        await Assert.ThrowsAsync<ArgumentException>(() => service.Devices.GetDataAsync(new NetBrainDeviceDataQuery { Kind = NetBrainDeviceDataKind.DataTable, Hostname = "core1" }, Ct));
        Assert.Empty(fake.Requests);
    }

    [Fact]
    public async Task The_front_server_is_asked_at_device_not_at_the_heading_s_decive()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices/device/FrontServer", _ => FakeNetBrain.Ok("\"alias\":\"FS-Boston\",\"ipOrHostname\":\"10.9.9.9\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();

        NetBrainDeviceFrontServer server = await (await client.GetServiceAsync(Ct)).Devices.GetFrontServerAsync("core1", Ct);

        Assert.Equal(new NetBrainDeviceFrontServer { Hostname = "core1", Alias = "FS-Boston", IpOrHostname = "10.9.9.9" }, server);
        Assert.Equal(["core1"], fake.Calls("GET", "/V1/CMDB/Devices/device/FrontServer").Single().QueryValues("hostname"));
        Assert.Empty(fake.Calls("GET", "/V1/CMDB/Devices/decive/FrontServer"));
    }

    [Fact]
    public async Task A_baseline_data_table_comes_back_as_columns_and_rows_on_R12()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices/DeviceTableData", _ => FakeNetBrain.Ok(
            "\"columns\":[\"Dest.Addr\",\"Mask\",\"Interface\"],\"rows\":[[\"0.0.0.0\",0,\"Vlan10\"],[\"10.0.0.0\",8,\"Gi0/1\"]],\"isAllLoaded\":false"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR12Service service = await client.GetServiceAsync<NetBrainR12Service>(Ct);

        NetBrainDeviceDataTable table = await service.Devices.GetTableDataAsync(new NetBrainDeviceTableQuery { TableName = "routeTable", ManagementIp = IPAddress.Parse("10.0.0.1"), PageIndex = 1, PageSize = 2 }, Ct);

        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/Devices/DeviceTableData").Single();
        Assert.Equal(("10.0.0.1", "routeTable", "1", "2"), (call.QueryValues("ip").Single(), call.QueryValues("tableName").Single(), call.QueryValues("pageIndex").Single(), call.QueryValues("pageSize").Single()));
        Assert.Empty(call.QueryValues("hostname"));
        Assert.Equal(["Dest.Addr", "Mask", "Interface"], table.Columns);
        Assert.Equal(8, table.Rows[1][1].GetInt32());
        Assert.False(table.IsAllLoaded);
    }

    [Fact]
    public async Task The_baseline_data_table_is_a_member_of_R12_s_device_client_only()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient r11 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        await using NetBrainClient r13 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainService older = await r11.GetServiceAsync(Ct);
        NetBrainService newer = await r13.GetServiceAsync(Ct);

        Assert.IsNotType<NetBrainR12DevicesClient>(older.Devices, exactMatch: false);
        Assert.IsType<NetBrainR12DevicesClient>(newer.Devices);
        await Assert.ThrowsAsync<NetBrainVersionException>(() => older.SendAsync(HttpMethod.Get, "/V1/CMDB/Devices/DeviceTableData", cancellationToken: Ct));
    }
}
