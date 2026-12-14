// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Nodes;
using Community.NetBrain.Paths;
using Community.NetBrain.Topology;
using Community.NetBrain.Triggers;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class TriggerTests
{
    private const string Opened = "{\"mapId\":\"m-1\",\"mapName\":\"stub1-20190211161535\",\"mapType\":1,"
        + "\"mapUrl\":\"map.html?t=fb24&d=0201&id=m-1&maptype=1\",\"taskId\":\"t-7\"}";

    private static readonly string[] s_paraKeys =
    [
        "map_device_para", "map_device_sitemap_para", "map_open_para", "map_path_para", "context_map_legacy_device_para",
        "context_map_cisco_aci_device_para", "map_qapp_para", "map_devices_para",
    ];

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static NetBrainTriggerRequest Request(NetBrainTriggerMap? map = null) => new() { TenantId = "tenant-1", DomainId = "domain-1", StubName = "stub1", User = "netops", Map = map };

    private static async Task<JsonNode> SendAsync(NetBrainTriggerRequest request)
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/Triggers/Run", _ => (HttpStatusCode.OK, Opened));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        await (await client.GetServiceAsync(Ct)).Triggers.RunAsync(request, Ct);
        return JsonNode.Parse(fake.Calls("POST", "/V1/Triggers/Run").Single().Body)!;
    }

    [Fact]
    public async Task A_triggered_path_map_is_written_with_NetBrain_s_section_and_field_names()
    {
        NetBrainTriggerPathMap map = new()
        {
            Source = "R3",
            Destination = "R2",
            SourceGateway = IPAddress.Parse("10.120.15.5"),
            SourceGatewayDevice = "R3",
            SourceGatewayInterface = "Ethernet0/3.15",
            SourcePort = 80,
            Protocol = ProtocolType.Tcp,
            LiveUsesBaselineConfig = true,
            Options = new NetBrainPathOptions { ContinueWhenDeniedByAcl = false, EnablePathFixup = true },
            DataSource = NetBrainTriggerDataSource.Live(TimeSpan.FromMinutes(5)),
        };

        JsonNode body = await SendAsync(Request(map) with { Device = "R20", StubMode = NetBrainTriggerStubMode.OnDemand, MaxWaiting = TimeSpan.FromMinutes(90) });

        Assert.Equal("{\"tenant_id\":\"tenant-1\",\"domain_id\":\"domain-1\"}", body["domain_setting"]!.ToJsonString());
        Assert.Equal("{\"triggered_by\":\"netops\",\"user\":\"netops\",\"device\":\"R20\",\"stub_name\":\"stub1\",\"stub_setting\":{\"mode\":1,\"max_waiting_hours\":2}}",
            body["basic_setting"]!.ToJsonString());
        JsonNode setting = body["map_setting"]!;
        JsonNode para = setting["map_path_para"]!;
        Assert.Equal(3, (int)setting["map_create_mode"]!);
        Assert.Equal(("R3", "R2", "10.120.15.5", "Ethernet0/3.15", 80),
            ((string)para["source"]!, (string)para["destination"]!, (string)para["source_gateway"]!, (string)para["source_gateway_intf"]!, (int)para["source_port"]!));
        Assert.Equal((1, 6, true), ((int)para["direction"]!, (int)para["protocol"]!, (bool)para["isLiveUseBaseLineConfig"]!));
        Assert.Equal("{\"calcWhenDeniedByACL\":false,\"enablePathFixup\":true}", para["advancedOption"]!.ToJsonString());
        Assert.Equal("{\"type\":1,\"recent\":{\"duration\":5,\"unit\":2}}", para["dataSource"]!.ToJsonString());
        Assert.Equal(["map_create_mode", "map_path_para"], setting.AsObject().Select(p => p.Key));
    }

    [Fact]
    public async Task Each_map_variant_writes_its_mode_and_only_its_own_parameters()
    {
        (NetBrainTriggerMap Map, int Mode, string? Para, string Json)[] variants =
        [
            (new NetBrainTriggerDeviceMap { Device = "SW4", IncludeNeighbors = false, Interfaces = ["e0/1"], NeighborType = NetBrainTopologyName.Layer2 }, 0, "map_device_para",
                "{\"device\":\"SW4\",\"include_neighbor\":false,\"interfaces\":[\"e0/1\"],\"neighbor_type\":\"L2_Topo_Type\"}"),
            (new NetBrainTriggerDeviceMap(), 0, "map_device_para", "{}"),
            (new NetBrainTriggerSiteMap { Device = "SW4", Duplicate = false }, 1, "map_device_sitemap_para", "{\"device\":\"SW4\",\"duplicate_map\":false}"),
            (new NetBrainTriggerExistingMap { MapId = "m-9", Duplicate = true, SiteId = "s-1" }, 2, "map_open_para", "{\"map_id\":\"m-9\",\"site_id\":\"s-1\",\"duplicate_map\":true}"),
            (new NetBrainTriggerEmptyMap(), 4, null, string.Empty),
            (new NetBrainTriggerLegacyContextMap { Device = "R1" }, 5, "context_map_legacy_device_para", "{\"device\":\"R1\"}"),
            (new NetBrainTriggerAciContextMap { Apic = "apic1", PodId = "1", VrfName = "prod" }, 6, "context_map_cisco_aci_device_para", "{\"apic\":\"apic1\",\"pod_id\":\"1\",\"vrf_name\":\"prod\"}"),
            (new NetBrainTriggerQappMap
            {
                Device = "BJ-R1",
                Thresholds = [new() { Name = "Input Errors Occurred", Value = "800" }],
                InputVariables = [new() { Name = "VLAN", Value = "100" }],
                Live = false,
                Repeat = 3,
                RepeatInterval = TimeSpan.FromSeconds(30),
            }, 7, "map_qapp_para",
                "{\"device\":\"BJ-R1\",\"thresholdParamters\":[{\"name\":\"Input Errors Occurred\",\"value\":\"800\"}],\"inputVariableParameters\":[{\"name\":\"VLAN\",\"value\":\"100\"}],"
                + "\"dataSource\":{\"type\":2},\"frequency\":{\"type\":2,\"times\":3,\"interval\":{\"duration\":30,\"unit\":3}}}"),
            (new NetBrainTriggerDevicesMap { Devices = ["R1", "R2"], AutoLink = true, AutoLinkType = NetBrainTopologyName.Layer3 }, 9, "map_devices_para",
                "{\"devices\":[\"R1\",\"R2\"],\"auto_link\":true,\"auto_link_type\":\"L3_Topo_Type\"}"),
        ];

        foreach ((NetBrainTriggerMap map, int mode, string? para, string json) in variants)
        {
            JsonNode setting = (await SendAsync(Request(map)))["map_setting"]!;

            Assert.Equal(mode, (int)setting["map_create_mode"]!);
            Assert.Equal(mode, (int)map.Mode);
            Assert.Equal(para is null ? ["map_create_mode"] : ["map_create_mode", para], setting.AsObject().Select(p => p.Key));
            if (para is not null) Assert.Equal(json, setting[para]!.ToJsonString());
            Assert.DoesNotContain(s_paraKeys.Where(k => k != para), setting.AsObject().ContainsKey);
        }
    }

    [Fact]
    public async Task Further_sections_are_written_at_the_top_level_as_given()
    {
        JsonElement ping = JsonSerializer.SerializeToElement(new[] { new { source_type = 2, source = "R20", destination = "10.1.1.6" } });

        JsonNode body = await SendAsync(Request() with { AdditionalSettings = new Dictionary<string, JsonElement> { ["ping_settings"] = ping } });

        Assert.Equal("[{\"source_type\":2,\"source\":\"R20\",\"destination\":\"10.1.1.6\"}]", body["ping_settings"]!.ToJsonString());
        Assert.False(body.AsObject().ContainsKey("map_setting"));
    }

    [Fact]
    public void A_further_section_that_repeats_a_typed_one_is_refused()
    {
        NetBrainTriggerRequest request = Request(new NetBrainTriggerEmptyMap()) with
        {
            AdditionalSettings = new Dictionary<string, JsonElement> { ["map_setting"] = JsonSerializer.SerializeToElement(new { map_create_mode = 4 }) },
        };

        Assert.Throws<ArgumentException>(() => Http.Wire.TriggerRunRequest.From(request));
    }

    [Fact]
    public async Task A_reply_without_a_status_code_is_read_as_the_map_it_opened()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/Triggers/Run", _ => (HttpStatusCode.OK, Opened));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        NetBrainTriggerResult result = await (await client.GetServiceAsync(Ct)).Triggers.RunAsync(Request(new NetBrainTriggerEmptyMap()), Ct);

        Assert.Equal(("m-1", 1, "t-7"), (result.MapId, result.MapType, result.TaskId));
        Assert.Equal(new Uri("map.html?t=fb24&d=0201&id=m-1&maptype=1", UriKind.Relative), result.MapUrl);
    }

    [Fact]
    public async Task NetBrain_s_error_text_is_thrown_as_a_refusal()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/Triggers/Run", _ => (HttpStatusCode.OK, "{\"error\":\"The designated stub (stub1) does not exist\"}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () => await (await client.GetServiceAsync(Ct)).Triggers.RunAsync(Request(), Ct));

        Assert.Equal(("The designated stub (stub1) does not exist", "/V1/Triggers/Run"), (refusal.StatusDescription, refusal.Path));
    }

    [Fact]
    public async Task A_refusal_with_NetBrain_s_status_code_is_still_thrown()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/Triggers/Run", _ => FakeNetBrain.Refuse(795003, "Insufficient permissions"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () => await (await client.GetServiceAsync(Ct)).Triggers.RunAsync(Request(), Ct));

        Assert.Equal(NetBrainApiErrorKind.Permission, refusal.Kind);
    }

    [Fact]
    public void A_data_source_s_span_is_written_in_the_largest_unit_that_divides_it()
    {
        Assert.Equal((2, 4), Unit(TimeSpan.FromDays(2)));
        Assert.Equal((36, 1), Unit(TimeSpan.FromHours(36)));
        Assert.Equal((90, 2), Unit(TimeSpan.FromMinutes(90)));
        Assert.Equal((1.5, 3), Unit(TimeSpan.FromSeconds(1.5)));

        static (double, int) Unit(TimeSpan span)
        {
            Http.Wire.TriggerDurationWire wire = Http.Wire.TriggerDurationWire.From(span, withDays: true);
            return (wire.Duration, wire.Unit);
        }
    }

    [Fact]
    public async Task A_map_made_without_its_required_values_as_PowerShell_can_make_one_is_refused_before_anything_is_sent()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTriggersClient triggers = (await client.GetServiceAsync(Ct)).Triggers;
        NetBrainTriggerSiteMap empty = Activator.CreateInstance<NetBrainTriggerSiteMap>();

        ArgumentException refusal = await Assert.ThrowsAsync<ArgumentException>(() => triggers.RunAsync(Request(empty), Ct));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => triggers.RunAsync(Request() with { MaxWaiting = TimeSpan.Zero }, Ct));

        Assert.Equal("Device", refusal.ParamName);
        Assert.Empty(fake.Calls("POST", "/V1/Triggers/Run"));
    }
}
