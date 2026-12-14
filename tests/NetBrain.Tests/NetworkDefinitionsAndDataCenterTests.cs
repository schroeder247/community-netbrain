// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.DataCenter;
using Community.NetBrain.NetworkDefinitions;
using Community.NetBrain.Services;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class NetworkDefinitionsAndDataCenterTests
{
    private const string Definitions = "/V1/network-definition";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<NetBrainR12Service> R12Async(NetBrainClient client) => await client.GetServiceAsync<NetBrainR12Service>(Ct);

    [Fact]
    public async Task Network_definitions_are_paged_by_query_until_hasMore_ends_and_created_updated_and_deleted()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Definitions, call => call.QueryValues("pageIndex").Single() == "1"
            ? FakeNetBrain.Ok("\"networkDefinitions\":[{\"ID\":\"ae54\",\"devNameExp\":null,\"isRegx\":true,\"ipAddrRange\":\"192.168.0.40\",\"devSubType\":2009,\"devDriverName\":\"Cisco ASA Firewall\",\"devSubTypeName\":\"Cisco ASA Firewall\"}],\"hasMore\":true")
            : FakeNetBrain.Ok("\"networkDefinitions\":[{\"ID\":\"bf94\",\"ipAddrRange\":\"172.24.31.0\",\"devSubType\":\"2\"}],\"hasMore\":false"));
        fake.On("POST", Definitions, _ => FakeNetBrain.Ok("\"success\":true"));
        fake.On("PUT", Definitions, _ => FakeNetBrain.Ok("\"success\":false"));
        fake.On("DELETE", Definitions, _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainNetworkDefinitionsClient definitions = (await R12Async(client)).NetworkDefinitions;

        List<NetBrainNetworkDefinition> all = [];
        await foreach (NetBrainNetworkDefinition d in definitions.EnumerateAsync(Ct)) all.Add(d);
        await definitions.CreateAsync(new() { DeviceTypeName = "Cisco Router", DriverName = "Cisco Router", IpAddressRange = "172.24.31.0-172.24.32.0" }, Ct);
        NetBrainApiException unsuccessful = await Assert.ThrowsAsync<NetBrainApiException>(() =>
            definitions.UpdateAsync("bf94", new() { DeviceTypeName = "APC UPS", DriverName = "APC UPS", IpAddressRange = "172.24.31.0", IsRegex = false }, Ct));
        await definitions.DeleteAsync("bf94", Ct);

        Assert.Equal([("ae54", "2009", true), ("bf94", "2", false)], all.Select(d => (d.Id!, d.DeviceType!, d.IsRegex ?? false)));
        Assert.Equal(["1", "2"], fake.Calls("GET", Definitions).Select(c => c.QueryValues("pageIndex").Single()));
        Assert.Equal(("PUT", Definitions, "success: false"), (unsuccessful.Method, unsuccessful.Path, unsuccessful.StatusDescription));
        Assert.Equal("{\"devSubTypeName\":\"Cisco Router\",\"devDriverName\":\"Cisco Router\",\"ipAddrRange\":\"172.24.31.0-172.24.32.0\"}", fake.Calls("POST", Definitions).Single().Body);
        Assert.Equal("{\"ID\":\"bf94\",\"devSubTypeName\":\"APC UPS\",\"devDriverName\":\"APC UPS\",\"ipAddrRange\":\"172.24.31.0\",\"isRegx\":false}", fake.Calls("PUT", Definitions).Single().Body);
        Assert.Equal("{\"ID\":\"bf94\"}", fake.Calls("DELETE", Definitions).Single().Body);
    }

    [Fact]
    public async Task The_data_center_s_state_is_read_and_switched_and_tenants_moved_between_controllers()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/data-center/status", _ => FakeNetBrain.Ok("\"status\":1"));
        fake.On("POST", "/V1/data-center/opr", _ => FakeNetBrain.Ok("\"success\":true"));
        fake.On("POST", "/V1/CMDB/fsc/migrate-tenants", _ => FakeNetBrain.Ok("\"success\":true"));
        fake.On("POST", "/V1/CMDB/fsc/transfer-tenants", _ => FakeNetBrain.Ok("\"success\":false"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainDataCenterClient center = (await R12Async(client)).DataCenter;

        NetBrainDataCenterStatus status = await center.GetStatusAsync(TimeSpan.FromSeconds(45), Ct);
        await center.DeactivateAsync(TimeSpan.FromSeconds(30), Ct);
        await center.MigrateTenantsAsync(["QA Tenant", "PROD Tenant"], "FSC_East", Ct);
        NetBrainApiException unsuccessful = await Assert.ThrowsAsync<NetBrainApiException>(() => center.TransferTenantsAsync("FSC_West", "FSC_East", Ct));

        Assert.Equal(NetBrainDataCenterStatus.Active, status);
        Assert.Equal("NetBrain answered POST /V1/CMDB/fsc/transfer-tenants with success: false.", unsuccessful.Message);
        Assert.Equal("45", fake.Calls("GET", "/V1/data-center/status").Single().QueryValues("timeout").Single());
        Assert.Equal("{\"operation\":0,\"timeout\":30}", fake.Calls("POST", "/V1/data-center/opr").Single().Body);
        Assert.Equal("{\"tenantNames\":[\"QA Tenant\",\"PROD Tenant\"],\"targetFSC\":\"FSC_East\"}", fake.Calls("POST", "/V1/CMDB/fsc/migrate-tenants").Single().Body);
        Assert.Equal("{\"sourceFSC\":\"FSC_West\",\"targetFSC\":\"FSC_East\"}", fake.Calls("POST", "/V1/CMDB/fsc/transfer-tenants").Single().Body);
    }

    [Fact]
    public async Task Front_servers_and_controllers_are_listed_with_their_tenants_from_tenants_or_tenantInfo()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/fs/list", _ => FakeNetBrain.Ok("\"items\":[{\"id\":\"FS1\",\"ip\":\"10.99.98.12\",\"alias\":\"CAN-DTP-090\",\"registered\":true,\"registeredTime\":\"2025-10-10T18:11:20Z\","
            + "\"tenantInfo\":{\"id\":\"5aaa\",\"name\":\"Tenant1\"},\"connected\":true},{\"id\":\"FS2\",\"ip\":\"\",\"registeredTime\":\"\"}]"));
        fake.On("GET", "/V1/CMDB/fsc/list", _ => FakeNetBrain.Ok("\"items\":[{\"name\":\"FSC\",\"groupName\":\"FSC\",\"ip\":\"10.99.98.1\",\"port\":9095,\"timeout\":5,\"tenants\":[{\"id\":\"5aaa\",\"name\":\"Tenant1\"}],\"desc\":\"rrrr\",\"connected\":true},"
            + "{\"name\":\"FSC1\",\"tenantInfo\":{\"id\":\"2420\",\"name\":\"Tenant2\"},\"desc\":\"\",\"connected\":false}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDataCenterClient center = (await R12Async(client)).DataCenter;

        IReadOnlyList<NetBrainFrontServer> servers = await center.GetFrontServersAsync(Ct);
        NetBrainFrontServer server = servers[0];
        IReadOnlyList<NetBrainFrontServerController> controllers = await center.GetFrontServerControllersAsync(Ct);

        Assert.Equal(("FS1", true, "Tenant1"), (server.Id, server.Connected!.Value, server.Tenant!.Name));
        Assert.Equal((IPAddress.Parse("10.99.98.12"), new DateTimeOffset(2025, 10, 10, 18, 11, 20, TimeSpan.Zero)), (server.Ip, server.RegisteredTime!.Value));
        Assert.Equal(("FS2", (IPAddress?)null, (DateTimeOffset?)null), (servers[1].Id, servers[1].Ip, servers[1].RegisteredTime));
        Assert.Equal([IPAddress.Parse("10.99.98.1"), null], controllers.Select(c => c.Ip));
        Assert.Equal(("FSC", 9095, "5", "rrrr", "Tenant1"), (controllers[0].Name, controllers[0].Port!.Value, controllers[0].Timeout, controllers[0].Description, controllers[0].Tenants.Single().Name));
        Assert.Equal(("Tenant2", null), (controllers[1].Tenants.Single().Name, controllers[1].Description));
    }

    [Theory]
    [InlineData("\"status\":-1", NetBrainDataCenterStatus.Unsupported)]
    [InlineData("\"status\":3", NetBrainDataCenterStatus.Activating)]
    [InlineData("\"status\":9", (NetBrainDataCenterStatus)9)]
    [InlineData("", NetBrainDataCenterStatus.Error)]
    public async Task A_data_center_state_NetBrain_does_not_list_reads_as_its_number(string fields, NetBrainDataCenterStatus expected)
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/data-center/status", _ => FakeNetBrain.Ok(fields));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainDataCenterStatus status = await (await R12Async(client)).DataCenter.GetStatusAsync(cancellationToken: Ct);

        Assert.Equal(expected, status);
        Assert.Empty(fake.Calls("GET", "/V1/data-center/status").Single().QueryValues("timeout"));
    }
}
