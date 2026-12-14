// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using Community.NetBrain.Devices;
using Community.NetBrain.Interfaces;
using Community.NetBrain.Modules;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class InterfaceAndModuleTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_device_s_interface_names_are_read_by_hostname()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Interfaces", _ => FakeNetBrain.Ok("\"interfaces\":[\"Loopback0\",\"Ethernet0/0\"]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        IReadOnlyList<string> names = await (await client.GetServiceAsync(Ct)).Interfaces.GetNamesAsync("SW5", Ct);

        Assert.Equal(["Loopback0", "Ethernet0/0"], names);
        Assert.Equal(["SW5"], fake.Calls("GET", "/V1/CMDB/Interfaces").Single().QueryValues("hostname"));
    }

    [Fact]
    public async Task Interface_attributes_keyed_by_interface_become_one_interface_each()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Interfaces/Attributes", _ => FakeNetBrain.Ok("\"hostname\":\"CA-TOR-SW2\",\"attributes\":{"
            + "\"Ethernet1/0\":{\"name\":\"Ethernet1/0\",\"ips\":[{\"ip\":168297218,\"ipLoc\":\"10.8.3.2/30\",\"maskLen\":30}],\"mibIndex\":5,\"intfStatus\":\"up/up\",\"macAddr\":\"aabb.cc00.0101\",\"mplsVrf\":\"\"},"
            + "\"Ethernet1/1\":{\"name\":\"Ethernet1/1\",\"descr\":\"uplink\"}}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        IReadOnlyList<NetBrainInterface> interfaces = await (await client.GetServiceAsync(Ct)).Interfaces.GetAttributesAsync("CA-TOR-SW2", type: NetBrainInterfaceType.Ipv4, cancellationToken: Ct);

        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/Interfaces/Attributes").Single();
        Assert.Equal(["ipIntfs"], call.QueryValues("interfaceType"));
        Assert.Empty(call.QueryValues("interfaceName"));
        Assert.Equal(["Ethernet1/0", "Ethernet1/1"], interfaces.Select(i => i.Name));
        Assert.Equal(("CA-TOR-SW2", "up/up", "AABBCC000101", "5"), (interfaces[0].Hostname, interfaces[0].Status, interfaces[0].MacAddress?.ToString(), interfaces[0].GetAttribute("mibIndex")));
        Assert.Equal(["10.8.3.2/30"], interfaces[0].Ipv4Addresses.Select(a => a.ToString()));
        Assert.Equal(IPNetwork.Parse("10.8.3.0/30"), interfaces[0].Ipv4Addresses[0].Network);
        Assert.Equal("uplink", interfaces[1].Description);
    }

    [Fact]
    public async Task One_interface_attribute_in_the_table_s_shape_is_read_too_and_physical_sends_no_type()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Interfaces/Attributes", _ => FakeNetBrain.Ok("\"hostname\":\"R1\",\"attributeName\":\"bandwidth\",\"interfaceAttributeValue\":\"10000\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();

        IReadOnlyList<NetBrainInterface> interfaces = await (await client.GetServiceAsync(Ct)).Interfaces.GetAttributesAsync("R1", "Ethernet0/3", NetBrainInterfaceType.Physical, "bandwidth", Ct);

        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/Interfaces/Attributes").Single();
        Assert.Equal(("Ethernet0/3", "bandwidth"), (call.QueryValues("interfaceName").Single(), call.QueryValues("attributeName").Single()));
        Assert.Empty(call.QueryValues("interfaceType"));
        Assert.Equal(("R1", "Ethernet0/3", "10000"), (interfaces.Single().Hostname, interfaces.Single().Name, interfaces.Single().GetAttribute("bandwidth")));
    }

    [Fact]
    public async Task An_interface_attribute_is_set_with_the_example_s_field_names()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V1/CMDB/Interfaces/Attributes", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        await (await client.GetServiceAsync(Ct)).Interfaces.SetAttributeAsync("R1", "Ethernet0/3", "bandwidth", "100000", Ct);

        Assert.Equal("{\"hostname\":\"R1\",\"interfaceName\":\"Ethernet0/3\",\"attributeName\":\"bandwidth\",\"attributeValue\":\"100000\"}",
            fake.Calls("PUT", "/V1/CMDB/Interfaces/Attributes").Single().Body);
    }

    [Fact]
    public async Task An_interface_attribute_is_created_for_its_type_and_deleted_by_query()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Interfaces/Attributes", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/Interfaces/Attributes", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainInterfacesClient interfaces = (await client.GetServiceAsync(Ct)).Interfaces;

        await interfaces.CreateAttributeAsync(NetBrainInterfaceType.GreVpn, new NetBrainAttributeDefinition { Name = "circuitId", DataType = NetBrainAttributeDataType.Text }, Ct);
        await interfaces.DeleteAttributeAsync(NetBrainInterfaceType.Ipv6, "circuitId", Ct);

        JsonElement body = JsonElement.Parse(fake.Calls("POST", "/V1/CMDB/Interfaces/Attributes").Single().Body);
        Assert.Equal(("greVpnIntfs", "circuitId", "string"), (body.GetProperty("interfaceType").GetString(), body.GetProperty("attributeName").GetString(), body.GetProperty("dataType").GetString()));
        FakeNetBrain.Recorded delete = fake.Calls("DELETE", "/V1/CMDB/Interfaces/Attributes").Single();
        Assert.Equal(("ip6Intfs", "circuitId"), (delete.QueryValues("interfaceType").Single(), delete.QueryValues("attributeName").Single()));
        Assert.Empty(delete.Body);
    }

    [Theory]
    [InlineData("modules")]
    [InlineData("moudules")]
    public async Task Module_names_are_read_under_the_sample_s_name_and_the_table_s_misspelling(string field)
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Modules", _ => FakeNetBrain.Ok("\"" + field + "\":[\"slot1\",\"slot2\"]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        IReadOnlyList<string> modules = await (await client.GetServiceAsync(Ct)).Modules.GetNamesAsync("R1", Ct);

        Assert.Equal(["slot1", "slot2"], modules);
    }

    [Fact]
    public async Task One_module_attribute_is_read_from_the_sample_s_value_field()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Modules/Attributes", _ => FakeNetBrain.Ok("\"hostname\":\"Bos-Core-1\",\"attributeName\":\"sn\",\"moduleAttributeValue\":\"FOC123\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainDeviceModule module = await (await client.GetServiceAsync(Ct)).Modules.GetAttributesAsync("Bos-Core-1", "slot1", "sn", Ct);

        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/Modules/Attributes").Single();
        Assert.Equal(("Bos-Core-1", "slot1", "sn"), (call.QueryValues("hostname").Single(), call.QueryValues("moduleName").Single(), call.QueryValues("attributeName").Single()));
        Assert.Equal(("slot1", "FOC123"), (module.Name, module.SerialNumber));
    }

    [Fact]
    public async Task All_module_attributes_keyed_by_module_are_unwrapped()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Modules/Attributes", _ => FakeNetBrain.Ok("\"hostname\":\"R1\",\"attributes\":{\"slot1\":{\"type\":\"NM-16ESW\",\"hwrev\":\"1.0\"}}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainDeviceModule module = await (await client.GetServiceAsync(Ct)).Modules.GetAttributesAsync("R1", "slot1", cancellationToken: Ct);

        Assert.Equal(("NM-16ESW", "1.0"), (module.Type, module.HardwareRevision));
        Assert.Empty(fake.Calls("GET", "/V1/CMDB/Modules/Attributes").Single().QueryValues("attributeName"));
    }

    [Fact]
    public async Task A_module_attribute_is_set_and_deleted_with_the_example_s_bodies()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V1/CMDB/Modules/Attributes", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/Modules/Attributes", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainModulesClient modules = (await client.GetServiceAsync(Ct)).Modules;

        await modules.SetAttributeAsync("Bos-Core1", "slot1", "descr", "Boston", Ct);
        await modules.DeleteAttributeAsync("rackUnit", Ct);

        Assert.Equal("{\"hostname\":\"Bos-Core1\",\"moduleName\":\"slot1\",\"attributeName\":\"descr\",\"attributeValue\":\"Boston\"}", fake.Calls("PUT", "/V1/CMDB/Modules/Attributes").Single().Body);
        FakeNetBrain.Recorded delete = fake.Calls("DELETE", "/V1/CMDB/Modules/Attributes").Single();
        Assert.Equal("{\"attributeName\":\"rackUnit\"}", delete.Body);
        Assert.Empty(delete.QueryValues("attributeName"));
    }
}
