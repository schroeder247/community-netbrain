// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Net.Sockets;
using System.Text.Json.Nodes;
using Community.NetBrain.Paths;
using Community.NetBrain.Services;
using Community.NetBrain.Topology;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class PathTests
{
    // A gateway as R13 documents it: payload is a JSON-encoded string, isCutomized is NetBrain's spelling, and a field
    // this SDK does not know rides along.
    private const string Gateway = "{\"gatewayName\":\"core1.Ethernet1/3(10.8.197.7)\",\"type\":\"Device Interface\","
        + "\"payload\":\"{\\\"ip\\\": \\\"10.8.197.7\\\", \\\"endPointInfo\\\": null, \\\"device\\\": \\\"core1\\\"}\","
        + "\"natInfo\":[],\"isCutomized\":false,\"zone\":\"dmz\"}";

    private const string Overview = "\"path_overview\":[{\"path_list\":[{\"branch_list\":[{\"hop_detail_list\":[{"
        + "\"fromDev\":{\"devId\":\"d1\",\"devName\":\"fw1\",\"devType\":10380,\"domainId\":\"\"},"
        + "\"fromIntf\":{\"intfKeyObj\":{\"schema\":\"intfs._id\",\"value\":\"i1\"},\"PhysicalInftName\":\"mgmt\",\"ipLoc\":\"192.168.0.10/22\"},"
        + "\"hopId\":\"h1\",\"isComplete\":false,\"isP2P\":true,\"mediaId\":\"m1\","
        + "\"mediaInfo\":{\"mediaName\":\"192.168.0.0/22\",\"mediaType\":\"Lan\",\"neat\":false,\"topoType\":\"L3_Topo_Type\"},"
        + "\"preHopId\":\"00000000-0000-0000-0000-000000000000\",\"sequnce\":0,"
        + "\"toDev\":{\"devId\":\"d2\",\"devName\":\"r2\",\"devType\":2001},\"toIntf\":{\"PhysicalInftName\":\"\",\"ipLoc\":\"\"},\"topoType\":\"L3_Topo_Type\",\"policy\":\"Default\",\"techs\":[]}],"
        + "\"failure_reason\":\"Output interface was not found\",\"status\":\"Failed\",\"category\":\"Lack of related information\",\"error_code\":426,\"priority\":2}],"
        + "\"failure_reasons\":[],\"path_name\":\"L3 Path\",\"description\":\"192.168.0.10 -> 192.168.1.1\",\"status\":\"Success\"}],"
        + "\"failure_reasons\":[],\"status\":\"Success\"}]";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<NetBrainPathGateway> ResolveAsync(FakeNetBrain fake, NetBrainService service, string gateway)
    {
        fake.On("GET", "/V1/CMDB/Path/Gateways", _ => FakeNetBrain.Ok("\"gatewayList\":[" + gateway + "],\"transip\":\"10.8.197.11\""));
        return (await service.Paths.ResolveGatewaysAsync("10.8.197.11", Ct)).Single();
    }

    [Fact]
    public async Task A_resolved_gateway_reads_NetBrain_s_fields_and_keeps_the_ones_it_does_not_name()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainPathGateway gateway = await ResolveAsync(fake, await client.GetServiceAsync(Ct), Gateway);

        Assert.Equal(["10.8.197.11"], fake.Calls("GET", "/V1/CMDB/Path/Gateways").Single().QueryValues("ipOrHost"));
        Assert.Equal(("core1.Ethernet1/3(10.8.197.7)", "Device Interface", false), (gateway.GatewayName, gateway.Type, gateway.IsCustomized));
        Assert.StartsWith("{\"ip\": \"10.8.197.7\"", gateway.Payload!.Value.GetString(), StringComparison.Ordinal);
        Assert.Equal("dmz", gateway.AdditionalProperties["zone"].GetString());
    }

    [Fact]
    public async Task A_request_without_a_gateway_takes_the_first_NetBrain_resolves_for_its_source()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Path/Gateways", _ => FakeNetBrain.Ok("\"gatewayList\":[" + Gateway + "," + Gateway.Replace("core1", "core2", StringComparison.Ordinal) + "]"));
        fake.On("POST", "/V1/CMDB/Path/Calculation", _ => FakeNetBrain.Ok("\"taskID\":\"t-1\""));
        FakeLogCollector logs = new();
        using ILoggerFactory logging = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Information).AddProvider(new FakeLoggerProvider(logs)));
        await using NetBrainClient client = fake.Builder(logging).WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);

        string taskId = await service.Paths.StartAsync(IPAddress.Parse("10.8.197.11"), IPAddress.Parse("10.8.1.51"), Ct);

        JsonNode body = JsonNode.Parse(fake.Calls("POST", "/V1/CMDB/Path/Calculation").Single().Body)!;
        Assert.Equal("t-1", taskId);
        Assert.Equal(["10.8.197.11"], fake.Calls("GET", "/V1/CMDB/Path/Gateways").Single().QueryValues("ipOrHost"));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(Gateway), body["sourceGateway"]), body["sourceGateway"]!.ToJsonString());
        Assert.Contains(logs.GetSnapshot(), r => r.Id.Id == 1204 && r.Message.Contains("first of 2", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_source_NetBrain_resolves_no_gateway_for_is_not_found_and_a_bad_port_is_refused_before_resolving()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Path/Gateways", _ => FakeNetBrain.Ok("\"gatewayList\":[]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);
        IPAddress a = IPAddress.Parse("10.0.0.1"), b = IPAddress.Parse("10.0.0.2");

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.Paths.StartAsync(new NetBrainPathRequest { Source = a, Destination = b, DestinationPort = 70000 }, Ct));
        int before = fake.Calls("GET", "/V1/CMDB/Path/Gateways").Count;
        NetBrainNotFoundException none = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => service.Paths.StartAsync(a, b, Ct));

        Assert.Equal((0, 1), (before, fake.Calls("GET", "/V1/CMDB/Path/Gateways").Count));
        Assert.Contains("10.0.0.1", none.Message, StringComparison.Ordinal);
        Assert.Empty(fake.Calls("POST", "/V1/CMDB/Path/Calculation"));
    }

    [Fact]
    public async Task From_R10_1_the_resolved_gateway_is_sent_back_unchanged_as_sourceGateway()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Path/Calculation", _ => FakeNetBrain.Ok("\"taskID\":\"t-1\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);
        NetBrainPathGateway gateway = await ResolveAsync(fake, service, Gateway);
        NetBrainPathRequest request = new()
        {
            Source = IPAddress.Parse("198.51.100.25"),
            SourceGateway = gateway,
            Destination = IPAddress.Parse("10.8.1.51"),
            DestinationPort = 443,
            Protocol = ProtocolType.Tcp,
            Live = true,
            Options = new() { ContinueWhenDeniedByAcl = true, L3ActivePath = true },
            RoutingScheme = NetBrainRoutingScheme.Unicast,
            Group = "g1",
        };

        string taskId = await service.Paths.StartAsync(request, Ct);

        JsonNode body = JsonNode.Parse(fake.Calls("POST", "/V1/CMDB/Path/Calculation").Single().Body)!;
        Assert.Equal("t-1", taskId);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(Gateway), body["sourceGateway"]), body["sourceGateway"]!.ToJsonString());
        Assert.Equal(("198.51.100.25", "10.8.1.51", 443, 6, true), ((string)body["sourceIP"]!, (string)body["destIP"]!, (int)body["destPort"]!, (int)body["protocol"]!, (bool)body["isLive"]!));
        Assert.True(body.AsObject().ContainsKey("sourcePort") && body["sourcePort"] is null);
        Assert.Equal("{\"calcWhenDeniedByACL\":true,\"calcL3ActivePath\":true}", body["advanced"]!.ToJsonString());
        Assert.Equal((0, "g1"), ((int)body["routingScheme"]!, (string)body["group"]!));
        Assert.False(body.AsObject().ContainsKey("pathAnalysisSet") || body.AsObject().ContainsKey("sourceGwIP"));
    }

    [Fact]
    public async Task On_8x_a_gateway_resolved_as_ip_devName_and_intfName_is_sent_flat_with_its_path_type()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Path/Calculation", _ => FakeNetBrain.Ok("\"taskID\":\"t-8\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);
        NetBrainPathGateway gateway = await ResolveAsync(fake, service, "{\"ip\":\"10.120.15.5\",\"devName\":\"R3\",\"intfName\":\"Ethernet0/3.15\"}");

        await service.Paths.StartAsync(new NetBrainPathRequest { Source = IPAddress.Parse("10.10.3.253"), SourceGateway = gateway, Destination = IPAddress.Parse("172.24.32.225"), PathType = NetBrainPathType.L2, Live = true }, Ct);

        JsonNode body = JsonNode.Parse(fake.Calls("POST", "/V1/CMDB/Path/Calculation").Single().Body)!;
        Assert.IsType<NetBrainV8PathsClient>(service.Paths);
        Assert.Equal(IPAddress.Parse("10.120.15.5"), gateway.Ip);
        Assert.Equal(("10.120.15.5", "R3", "Ethernet0/3.15"), ((string)body["sourceGwIP"]!, (string)body["sourceGwDev"]!, (string)body["sourceGwIntf"]!));
        Assert.Equal((2, 4, 1), ((int)body["pathAnalysisSet"]!, (int)body["protocol"]!, (int)body["isLive"]!));
        Assert.False(body.AsObject().ContainsKey("sourceGateway"));
    }

    [Fact]
    public async Task On_8x_a_gateway_resolved_in_the_newer_form_is_sent_as_sourceGateway()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Path/Calculation", _ => FakeNetBrain.Ok("\"taskID\":\"t-8\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);
        NetBrainPathGateway gateway = await ResolveAsync(fake, service, Gateway);

        await service.Paths.StartAsync(new NetBrainPathRequest { Source = IPAddress.Parse("10.8.197.11"), SourceGateway = gateway, Destination = IPAddress.Parse("10.8.1.51") }, Ct);

        JsonNode body = JsonNode.Parse(fake.Calls("POST", "/V1/CMDB/Path/Calculation").Single().Body)!;
        Assert.Equal("core1.Ethernet1/3(10.8.197.7)", (string)body["sourceGateway"]!["gatewayName"]!);
        Assert.False((bool)body["isLive"]!);
        Assert.False(body.AsObject().ContainsKey("sourceGwIP") || body.AsObject().ContainsKey("pathAnalysisSet"));
    }

    [Fact]
    public async Task An_incomplete_gateway_is_refused_before_anything_is_sent()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService service = await client.GetServiceAsync(Ct);
        NetBrainPathGateway handMade = new() { GatewayName = "core1.Ethernet1/3(10.8.197.7)" };

        ArgumentException refusal = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.Paths.StartAsync(new NetBrainPathRequest { Source = IPAddress.Parse("10.0.0.1"), SourceGateway = handMade, Destination = IPAddress.Parse("10.0.1.1") }, Ct));

        Assert.Contains("NB-API-033", refusal.Message, StringComparison.Ordinal);
        Assert.Empty(fake.Requests);
    }

    [Fact]
    public async Task Fields_a_body_does_not_have_are_refused_not_dropped()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient r13 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        await using NetBrainClient v8 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainPathGateway modern = await ResolveAsync(fake, await r13.GetServiceAsync(Ct), Gateway);
        NetBrainPathGateway flat = await ResolveAsync(fake, await v8.GetServiceAsync(Ct), "{\"ip\":\"10.1.1.1\",\"devName\":\"R1\",\"intfName\":\"e0\"}");
        IPAddress a = IPAddress.Parse("10.0.0.1"), b = IPAddress.Parse("10.0.1.1");

        await Assert.ThrowsAsync<NetBrainVersionException>(async () => await (await r13.GetServiceAsync(Ct)).Paths.StartAsync(new() { Source = a, SourceGateway = modern, Destination = b, PathType = NetBrainPathType.L3Active }, Ct));
        await Assert.ThrowsAsync<NetBrainVersionException>(async () => await (await v8.GetServiceAsync(Ct)).Paths.StartAsync(new() { Source = a, SourceGateway = flat, Destination = b, Options = new() { L3ActivePath = true } }, Ct));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () => await (await r13.GetServiceAsync(Ct)).Paths.StartAsync(new() { Source = a, SourceGateway = modern, Destination = b, DestinationPort = 70000 }, Ct));
        Assert.Empty(fake.Calls("POST", "/V1/CMDB/Path/Calculation"));
    }

    [Fact]
    public async Task RunAndWait_polls_the_state_on_the_client_s_clock_and_answers_the_overview()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> states = new([0, 1, 2]);
        fake.On("POST", "/V1/CMDB/Path/Calculation", _ => FakeNetBrain.Ok("\"taskID\":\"t-1\""));
        fake.On("GET", "/V1/CMDB/Path/Calculation/t-1/Status", _ =>
        {
            // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
            time.Advance(TimeSpan.FromSeconds(2));
            return FakeNetBrain.Ok("\"result\":{\"resultCode\":" + states.Dequeue() + ",\"resultDescription\":\"x\"}");
        });
        fake.On("GET", "/V1/CMDB/Path/Calculation/t-1/OverView", _ => FakeNetBrain.Ok(Overview));
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR12Service service = await client.GetServiceAsync<NetBrainR12Service>(Ct);
        NetBrainPathGateway gateway = await ResolveAsync(fake, service, Gateway);

        NetBrainPathCalculation done = await service.Paths.RunAndWaitAsync(new() { Source = IPAddress.Parse("192.168.0.10"), SourceGateway = gateway, Destination = IPAddress.Parse("192.168.1.1") }, cancellationToken: Ct);

        Assert.Equal(3, fake.Calls("GET", "/V1/CMDB/Path/Calculation/t-1/Status").Count);
        NetBrainPathDetail path = done.Overview.Single().Paths.Single();
        NetBrainPathBranch branch = path.Branches.Single();
        NetBrainPathHopDetail hop = branch.Hops.Single();
        Assert.Equal(("t-1", "L3 Path", "192.168.0.10 -> 192.168.1.1"), (done.TaskId, path.Name, path.Description));
        Assert.Equal(("Output interface was not found", 426, "Failed"), (branch.FailureReason, branch.ErrorCode, branch.Status));
        Assert.Equal((0, "fw1", 10380, "mgmt", "192.168.0.10/22"), (hop.Sequence, hop.FromDevice!.Name, hop.FromDevice.Type, hop.FromInterface!.Name, hop.FromInterface.IpLocation?.ToString()));
        Assert.Equal(("r2", "192.168.0.0/22", true, "Default"), (hop.ToDevice!.Name, hop.Media!.Name, hop.IsPointToPoint, hop.Policy));
        Assert.True(hop.FromInterface.AdditionalProperties.ContainsKey("intfKeyObj"));
        Assert.Equal((IPAddress.Parse("192.168.0.10"), 22), (hop.FromInterface.IpLocation!.Value.Address, hop.FromInterface.IpLocation.Value.PrefixLength));
        Assert.Null(hop.ToInterface!.IpLocation);
        Assert.Equal((NetBrainTopologyName.Layer3, NetBrainTopologyName.Layer3), (hop.TopologyType, hop.Media.TopologyType));
    }

    [Fact]
    public async Task A_calculation_that_fails_is_thrown_with_its_task_id_and_no_overview_is_read()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Path/Calculation/t-9/Status", _ => FakeNetBrain.Ok("\"result\":{\"resultCode\":3,\"resultDescription\":\"Failed\"}"));
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainR11Service service = await client.GetServiceAsync<NetBrainR11Service>(Ct);

        NetBrainApiException failure = await Assert.ThrowsAsync<NetBrainApiException>(() => service.Paths.WaitAsync("t-9", cancellationToken: Ct));

        Assert.Contains("t-9 ended Failed", failure.Message, StringComparison.Ordinal);
        Assert.Empty(fake.Calls("GET", "/V1/CMDB/Path/Calculation/t-9/OverView"));
    }

    [Fact]
    public async Task A_calculation_still_running_at_the_timeout_ends_the_wait()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Path/Calculation/t-2/Status", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"result\":{\"resultCode\":1,\"resultDescription\":\"Running\"}");
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainR13Service service = await client.GetServiceAsync<NetBrainR13Service>(Ct);

        await Assert.ThrowsAsync<TimeoutException>(() => service.Paths.WaitAsync("t-2", TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(25), Ct));

        Assert.Equal(3, fake.Calls("GET", "/V1/CMDB/Path/Calculation/t-2/Status").Count);
    }

    [Fact]
    public async Task The_result_reads_the_hop_graph_by_NetBrain_s_field_names()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Path/Calculation/t-1/Result", _ => FakeNetBrain.Ok("\"hopList\":["
            + "{\"hopId\":\"h1\",\"srcDeviceName\":\"R5\",\"inboundInterface\":\"Ethernet0/0\",\"mediaName\":\"10.1.1.12/30\",\"dstDeviceName\":\"R3\",\"outboundInterface\":\"Ethernet0/2\",\"nextHopIdList\":[\"h2\"]},"
            + "{\"hopId\":\"h2\",\"srcDeviceName\":\"R3\",\"dstDeviceName\":\"R4\",\"nextHopIdList\":[]}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        IReadOnlyList<NetBrainPathHop> hops = await (await client.GetServiceAsync(Ct)).Paths.GetResultAsync("t-1", Ct);

        Assert.Equal(("R5", "Ethernet0/0", "R3", "Ethernet0/2"), (hops[0].SourceDevice, hops[0].InboundInterface, hops[0].DestinationDevice, hops[0].OutboundInterface));
        Assert.Equal(["h2"], hops[0].NextHopIds);
        Assert.Empty(hops[1].NextHopIds);
    }

    [Fact]
    public async Task Stopping_a_calculation_names_its_task_in_the_query()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Path/Calculation/Stop", _ => FakeNetBrain.Ok("\"result\":true"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        bool stopped = await (await client.GetServiceAsync(Ct)).Paths.StopAsync("t-3", Ct);

        Assert.True(stopped);
        Assert.Equal(["t-3"], fake.Calls("POST", "/V1/CMDB/Path/Calculation/Stop").Single().QueryValues("taskId"));
    }

    [Theory]
    [InlineData(NetBrainServiceVersion.V8, typeof(NetBrainV8PathsClient))]
    [InlineData(NetBrainServiceVersion.R11, typeof(NetBrainR11PathsClient))]
    [InlineData(NetBrainServiceVersion.R12, typeof(NetBrainR11PathsClient))]
    [InlineData(NetBrainServiceVersion.R13, typeof(NetBrainR11PathsClient))]
    public async Task Each_family_gets_the_paths_client_of_its_release(NetBrainServiceVersion version, Type expected)
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(version).Build();

        NetBrainService service = await client.GetServiceAsync(Ct);

        Assert.IsType(expected, service.Paths);
    }

    [Fact]
    public async Task Saved_paths_are_read_a_page_at_a_time_until_a_short_page()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/PathBrowser/Paths", r =>
        {
            int skip = int.Parse(r.QueryValues("skip").Single(), System.Globalization.CultureInfo.InvariantCulture);
            int count = skip < 20 ? 10 : 3;
            return FakeNetBrain.Ok("\"paths\":[" + string.Join(",", Enumerable.Range(skip, count).Select(i =>
                "{\"applicationName\":\"App\",\"pathName\":\"p" + i + "\",\"sourceIP\":\"10.0.0.1\",\"compareWithGolden\":\"No Change\""
                + (i > 20 ? ",\"compareWithLast\":\"" + (i == 22 ? "changed" : "Rerouted") + "\"" : string.Empty) + "}")) + "]");
        });
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR11Service service = await client.GetServiceAsync<NetBrainR11Service>(Ct);

        List<NetBrainSavedPath> paths = await service.Paths.EnumerateSavedPathsAsync("App", allAttributes: true, pageSize: 10, cancellationToken: Ct).ToListAsync(Ct);

        Assert.Equal(23, paths.Count);
        Assert.Equal(("p22", "10.0.0.1", NetBrainPathComparison.NoChange), (paths[22].Name, paths[22].SourceIp, paths[22].CompareWithGolden));
        Assert.Equal((NetBrainPathComparison.Changed, "Rerouted", default(NetBrainPathComparison)), (paths[22].CompareWithLast, paths[21].CompareWithLast.ToString(), paths[20].CompareWithLast));
        IReadOnlyList<FakeNetBrain.Recorded> calls = fake.Calls("GET", "/V1/CMDB/PathBrowser/Paths");
        Assert.Equal(["0", "10", "20"], calls.Select(c => c.QueryValues("skip").Single()));
        Assert.All(calls, c => Assert.Equal(("App", "10", "1"), (c.QueryValues("application").Single(), c.QueryValues("limit").Single(), c.QueryValues("fullattr").Single())));
    }

    [Fact]
    public async Task A_page_size_NetBrain_does_not_allow_is_refused()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainR11Service service = await client.GetServiceAsync<NetBrainR11Service>(Ct);

        Assert.Throws<ArgumentOutOfRangeException>(() => service.Paths.EnumerateSavedPathsAsync(pageSize: 5, cancellationToken: Ct));
        Assert.Empty(fake.Requests);
    }
}
