// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json;
using Community.NetBrain.AssessmentLibrary;
using Community.NetBrain.Devices;
using Community.NetBrain.DownloadLibraries;
using Community.NetBrain.Maps;
using Community.NetBrain.Services;
using Community.NetBrain.TafLite;
using Community.NetBrain.Topology;
using Community.NetBrain.TriggeredAutomation;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>Paged reads as streams, the SDK's collections, and the calls that start work and wait for it.</summary>
public sealed class StreamsAndWaitsTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string Text(int i) => i.ToString(CultureInfo.InvariantCulture);

    [Fact]
    public async Task Neighbors_stream_as_read_and_stop_asking_once_the_reader_stops()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Topology/Devices/Neighbors", call => FakeNetBrain.Ok("\"topology\":[" + string.Join(',', call.QueryValues("hostname").Select(h =>
            "{\"hostname\":\"" + h + "\",\"neighbors\":[{\"interface\":\"e0/0\",\"topology\":\"L2_Topo_Type\",\"connected_device\":{\"nbr_device\":\"" + h + "-peer\",\"nbr_intf\":\"e0/1\"}}]}")) + "]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR12TopologyClient topology = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).Topology;
        string[] hostnames = [.. Enumerable.Range(1, 150).Select(i => "sw" + Text(i))];

        List<NetBrainNeighbor> first = await topology.EnumerateNeighborsAsync(hostnames, cancellationToken: Ct).Take(2).ToListAsync(Ct);

        Assert.Equal(["sw1", "sw2"], first.Select(n => n.Device));
        Assert.Equal(NetBrainTopologyName.Layer2, first[0].Topology);
        Assert.Single(fake.Calls("GET", "/V1/CMDB/Topology/Devices/Neighbors"));
        Assert.Throws<ArgumentException>(() => topology.EnumerateNeighborsAsync([], cancellationToken: Ct));
    }

    [Fact]
    public async Task A_device_table_streams_page_by_page_with_its_headers_until_a_page_is_the_last()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices/DeviceTableData", call => call.QueryValues("pageIndex").Single() switch
        {
            "0" => FakeNetBrain.Ok("\"columns\":[\"Dest.Addr\",\"Mask\",\"Mask\"],\"rows\":[[\"0.0.0.0\",0,1],[\"10.0.0.0\",8,9]],\"isAllLoaded\":false"),
            _ => FakeNetBrain.Ok("\"columns\":[\"Dest.Addr\",\"Mask\",\"Mask\"],\"rows\":[[\"172.16.0.0\",12,13]],\"isAllLoaded\":true"),
        });
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR12DevicesClient devices = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).Devices;

        List<IReadOnlyList<KeyValuePair<string, JsonElement>>> rows = await devices.EnumerateTableRowsAsync(new() { TableName = "routeTable", Hostname = "core1", PageSize = 2 }, Ct).ToListAsync(Ct);

        Assert.Equal(["0.0.0.0", "10.0.0.0", "172.16.0.0"], rows.Select(r => r[0].Value.GetString()));
        Assert.Equal(["Dest.Addr", "Mask", "Mask"], rows[0].Select(c => c.Key));
        Assert.Equal(9, rows[1][2].Value.GetInt32());
        Assert.Equal(["0", "1"], fake.Calls("GET", "/V1/CMDB/Devices/DeviceTableData").Select(c => c.QueryValues("pageIndex").Single()));
    }

    [Fact]
    public async Task A_device_table_read_whole_is_one_call_and_a_repeated_page_ends_a_paged_read()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices/DeviceTableData", _ => FakeNetBrain.Ok("\"columns\":[\"A\"],\"rows\":[[\"x\"],[\"y\"]]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR12DevicesClient devices = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).Devices;

        int whole = await devices.EnumerateTableRowsAsync(new() { TableName = "arpTable", Hostname = "core1" }, Ct).CountAsync(Ct);
        int paged = await devices.EnumerateTableRowsAsync(new() { TableName = "arpTable", Hostname = "core1", PageSize = 2 }, Ct).CountAsync(Ct);

        Assert.Equal((2, 2), (whole, paged));
        Assert.Equal(["0", "0", "1"], fake.Calls("GET", "/V1/CMDB/Devices/DeviceTableData").Select(c => c.QueryValues("pageIndex").Single()));
        Assert.Throws<ArgumentException>(() => devices.EnumerateTableRowsAsync(new() { TableName = "arpTable" }, Ct));
    }

    [Fact]
    public async Task ADT_rows_stream_from_every_page_until_one_holds_fewer_than_the_page_size()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V3/TAF/Lite/adt/data", call =>
        {
            int page = JsonElement.Parse(call.Body).GetProperty("option").GetProperty("pageNumber").GetInt32();
            int rows = page < 3 ? 2 : 1;
            return FakeNetBrain.Ok("\"columns\":[{\"name\":\"Device\",\"type\":\"String\"}],\"rows\":[" + string.Join(',', Enumerable.Range(0, rows).Select(i => "[{\"value\":\"d" + Text(page) + Text(i) + "\"}]")) + "]");
        });
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTafLiteClient lite = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).TafLite;

        List<IReadOnlyList<KeyValuePair<string, JsonElement>>> rows = await lite.EnumerateAdtRowsAsync(new() { Endpoint = "T1", PassKey = "k", PageSize = 2 }, Ct).ToListAsync(Ct);

        Assert.Equal(["d10", "d11", "d20", "d21", "d30"], rows.Select(r => r.Single().Value.GetString()));
        Assert.Equal("Device", rows[0][0].Key);
        Assert.Equal(3, fake.Calls("POST", "/V3/TAF/Lite/adt/data").Count);
        Assert.Throws<ArgumentOutOfRangeException>(() => lite.EnumerateAdtRowsAsync(new() { Endpoint = "T1", PassKey = "k", PageNumber = 0 }, Ct));
    }

    [Fact]
    public async Task A_map_is_written_to_a_caller_s_stream()
    {
        using FakeNetBrain fake = new();
        byte[] file = [0x50, 0x4B, 0x03, 0x04];
        fake.On("GET", "/V1/CMDB/Maps", _ => FakeNetBrain.Ok("\"fileData\":\"" + Convert.ToBase64String(file) + "\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainMapsClient maps = (await client.GetServiceAsync(Ct)).Maps;
        using MemoryStream written = new();

        await maps.ExportAsync(new Uri("https://netbrain.test/map.html?id=1"), written, cancellationToken: Ct);

        Assert.Equal(file, written.ToArray());
        Assert.Equal(["xmap"], fake.Calls("GET", "/V1/CMDB/Maps").Single().QueryValues("format"));
        await Assert.ThrowsAsync<ArgumentNullException>(() => maps.ExportAsync(new Uri("https://netbrain.test/map.html?id=1"), null!, cancellationToken: Ct));
    }

    [Fact]
    public async Task A_device_s_attributes_are_a_dictionary_by_name_ignoring_case()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices/Attributes", _ => FakeNetBrain.Ok("\"hostname\":\"core1\",\"attributes\":{\"vendor\":\"Cisco\",\"rackPosition\":12}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        NetBrainDeviceAttributes attributes = await (await client.GetServiceAsync(Ct)).Devices.GetAttributesAsync("core1", cancellationToken: Ct);

        Assert.Equal(("core1", 2), (attributes.Hostname, attributes.Count));
        Assert.Equal("Cisco", attributes["Vendor"].GetString());
        Assert.True(attributes.TryGetValue("RACKPOSITION", out JsonElement rack) && rack.GetInt32() == 12);
        Assert.False(attributes.ContainsKey("serial"));
        Assert.Equal(["rackPosition", "vendor"], attributes.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(2, attributes.Count(a => a.Value.ValueKind != JsonValueKind.Null));
        Assert.Throws<KeyNotFoundException>(() => attributes["serial"]);
    }

    [Fact]
    public async Task Assessment_analysis_starts_and_is_waited_for_in_one_call()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<string> states = new(["Running", "Completed"]);
        fake.On("POST", "/V1/GES/Assessment-Library/Analyze", _ => FakeNetBrain.Ok("\"taskId\":\"a1\""));
        fake.On("GET", "/V1/GES/Assessment-Library/Tasks/a1/Status", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"taskId\":\"a1\",\"status\":\"" + states.Dequeue() + "\"");
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainAssessmentLibraryClient library = (await client.GetServiceAsync<NetBrainR13Service>(Ct)).AssessmentLibrary;

        NetBrainAssessmentTask ended = await library.AnalyzeAndWaitAsync(new() { AfIds = ["af1"] }, cancellationToken: Ct);

        Assert.Equal(("a1", NetBrainAssessmentTaskStatus.Completed), (ended.TaskId, ended.Status));
        Assert.Equal(2, fake.Calls("GET", "/V1/GES/Assessment-Library/Tasks/a1/Status").Count);
    }

    [Fact]
    public async Task A_library_install_starts_and_is_waited_for_in_one_call_through_its_handle()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> activity = new([1, 0]);
        const string Library = "/V1/NBDownload/Libraries/5f1c";
        fake.On("POST", Library + "/Install", _ => FakeNetBrain.Ok("\"taskIds\":[\"6a01\"]"));
        fake.On("GET", Library + "/Status", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"activity\":" + Text(activity.Dequeue()));
        });
        fake.On("GET", Library + "/Tasks", _ => FakeNetBrain.Ok("\"tasks\":[{\"id\":\"6a01\",\"status\":2}]"));
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDownloadLibraryClient library = (await client.GetServiceAsync<NetBrainR13Service>(Ct)).DownloadLibraries["5f1c"];

        IReadOnlyList<NetBrainDownloadTask> tasks = await library.InstallAndWaitAsync(["6a01"], cancellationToken: Ct);

        Assert.Equal(NetBrainDownloadTaskStatus.Installed, Assert.Single(tasks).Status);
        Assert.Equal("{\"taskIds\":[\"6a01\"]}", fake.Calls("POST", Library + "/Install").Single().Body);
        Assert.Equal(2, fake.Calls("GET", Library + "/Status").Count);
    }

    [Fact]
    public async Task A_diagnosis_runs_and_is_waited_for_in_one_call_and_no_task_started_is_an_error()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> states = new([1, 2]);
        fake.On("POST", "/V1/TAF/Run", _ => FakeNetBrain.Ok("\"incidentId\":\"10017G\",\"taskId\":\"t-3\""));
        fake.On("POST", "/V1/TAF/Auto", _ => FakeNetBrain.Ok("\"incidentId\":\"10018G\""));
        fake.On("POST", "/V1/TAF/Result", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(5));
            return FakeNetBrain.Ok("\"status\":" + Text(states.Dequeue()) + ",\"statusDesc\":\"x\",\"NIResults\":[]");
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainTriggeredAutomationClient taf = (await client.GetServiceAsync<NetBrainR11Service>(Ct)).TriggeredAutomation;
        NetBrainTafRequest request = new() { SpecificData = JsonElement.Parse("{\"device\":\"core1\"}"), Source = "Monitor", Category = "CPU" };

        NetBrainTafResult result = await taf.RunDiagnosisAndWaitAsync(request, "High CPU", cancellationToken: Ct);
        NetBrainApiException none = await Assert.ThrowsAsync<NetBrainApiException>(() => taf.TriggerAndWaitAsync(request, cancellationToken: Ct));

        Assert.Equal(NetBrainTafTaskStatus.Finished, result.Status);
        Assert.Equal(2, fake.Calls("POST", "/V1/TAF/Result").Count);
        Assert.Contains("10018G", none.Message, StringComparison.Ordinal);
        await Assert.ThrowsAsync<ArgumentNullException>(() => taf.RunDiagnosisAndWaitAsync(null!, "High CPU", cancellationToken: Ct));
    }
}
