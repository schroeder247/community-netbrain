// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using Community.NetBrain.Services;
using Community.NetBrain.TafLite;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class TafLiteTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<NetBrainTafLiteClient> LiteAsync(NetBrainClient client) =>
        (await client.GetServiceAsync<NetBrainR12Service>(Ct)).TafLite;

    [Fact]
    public async Task A_run_is_sent_with_its_options_waited_for_and_its_pass_key_never_printed()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<string> states = new(["0", "\"1\"", "2"]);
        fake.On("POST", "/V3/TAF/Lite/run", _ => FakeNetBrain.Ok("\"taskId\":\"ef97\""));
        fake.On("POST", "/V3/TAF/Lite/result", _ =>
        {
            // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
            time.Advance(TimeSpan.FromSeconds(5));
            return FakeNetBrain.Ok("\"taskId\":\"ef97\",\"status\":" + states.Dequeue() + ",\"statusMessage\":\"x\",\"intents\":[{\"id\":\"ni-1\",\"name\":\"NI2\",\"resultId\":\"r-1\",\"hasAlert\":true}]");
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTafLiteRunRequest run = new()
        {
            Endpoint = "T100007",
            PassKey = "TAFLite!secret",
            IntentColumns = ["NI2"],
            DataSource = NetBrainTafLiteDataSource.Baseline,
            RowFilter = new Dictionary<string, string> { ["Column1"] = "v1" },
            MaxIntentColumns = 2,
        };

        NetBrainTafLiteStatus status = await (await LiteAsync(client)).RunAndWaitAsync(run, cancellationToken: Ct);

        Assert.Equal("{\"endpoint\":\"T100007\",\"passKey\":\"TAFLite!secret\",\"filterDevices\":[],\"intentColumns\":[\"NI2\"],\"option\":{\"dataSource\":1,\"rowFilter\":{\"Column1\":\"v1\"},\"maxExecuteNIColumn\":2}}",
            fake.Calls("POST", "/V3/TAF/Lite/run").Single().Body);
        Assert.Equal(("ef97", NetBrainTafLiteTaskStatus.Finished), (status.TaskId, status.Status));
        Assert.Equal(new NetBrainTafLiteIntent { Id = "ni-1", Name = "NI2", ResultId = "r-1", HasAlert = true }, Assert.Single(status.Intents));
        Assert.Equal(3, fake.Calls("POST", "/V3/TAF/Lite/result").Count);
        Assert.Equal("{\"endpoint\":\"T100007\",\"taskId\":\"ef97\"}", fake.Calls("POST", "/V3/TAF/Lite/result")[0].Body);
        Assert.DoesNotContain("secret", run.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Intent_results_are_read_as_a_list_with_either_device_spelling_and_the_envelope_s_fields_left_out()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V3/TAF/Lite/result/datas", _ => (HttpStatusCode.OK, "[{\"niId\":\"ni-1\",\"niName\":\"DrawMap\",\"niResultId\":\"r-1\",\"timePoint\":\"2024-06-20T02:17:40.853Z\","
            + "\"statusCodes\":[\"Gi0/0.4 is interface\"],\"csvs\":[{\"fileName\":\"t.csv\",\"csv\":\"a,b\"}],\"rawDatas\":[{\"device\":\"BJ-R1\",\"command\":\"show config\",\"rawData\":\"raw\"},"
            + "{\"deviceName\":\"GW2Lab\",\"command\":\"show int\",\"rawData\":\"up\"}],\"maps\":[{\"id\":\"m-1\",\"name\":\"DrawMap\",\"url\":\"map.html?id=m-1\",\"type\":\"Intent Map\"}],"
            + "\"statusCode\":790200,\"statusDescription\":\"Success.\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        NetBrainIntentResult result = Assert.Single(await (await LiteAsync(client)).GetIntentResultsAsync("T100007", "r-1", [NetBrainIntentOutput.RawData, NetBrainIntentOutput.Maps], Ct));

        Assert.Equal("{\"endpoint\":\"T100007\",\"niResultId\":\"r-1\",\"output\":[1,4]}", fake.Calls("POST", "/V3/TAF/Lite/result/datas").Single().Body);
        Assert.Equal(("ni-1", "r-1", new DateTimeOffset(2024, 6, 20, 2, 17, 40, 853, TimeSpan.Zero)), (result.IntentId, result.ResultId, result.TimePoint));
        Assert.Equal(["BJ-R1", "GW2Lab"], result.RawData.Select(r => r.DeviceName));
        Assert.Equal(("map.html?id=m-1", NetBrainIntentMapType.IntentMap), (result.Maps.Single().Url?.OriginalString, result.Maps.Single().Type));
        Assert.Equal(new NetBrainIntentCsv { FileName = "t.csv", Csv = "a,b" }, result.Csvs.Single());
        Assert.Empty(result.AdditionalProperties);
    }

    [Fact]
    public async Task The_latest_results_ask_for_every_part_and_a_download_ticket_s_zip_is_written_as_it_comes()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V3/CMDB/NI/result", _ => FakeNetBrain.Ok("\"downloadTicketId\":\"ZTA2==\""));
        byte[] zip = [0x50, 0x4B, 0x03, 0x04, 1, 2, 3];
        fake.OnFile("GET", "/V3/download", zip, "application/zip");
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTafLiteClient lite = await LiteAsync(client);

        NetBrainIntentResult result = Assert.Single(await lite.GetLatestIntentResultsAsync("Public\\ni1", new DateTimeOffset(2024, 6, 1, 0, 0, 0, TimeSpan.Zero), cancellationToken: Ct));
        using MemoryStream file = new();
        await lite.DownloadAsync(result.DownloadTicketId!, file, Ct);

        Assert.Equal("{\"niIdOrPath\":\"Public\\\\ni1\",\"startTime\":\"2024-06-01T00:00:00.000Z\",\"output\":[0,1,2,3,4]}", fake.Calls("POST", "/V3/CMDB/NI/result").Single().Body);
        Assert.Equal(zip, file.ToArray());
        Assert.Equal("ZTA2==", Assert.Single(fake.Calls("GET", "/V3/download").Single().QueryValues("dl_ticket")));
    }

    [Fact]
    public async Task A_download_answered_with_a_refusal_writes_nothing_and_throws()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V3/download", _ => FakeNetBrain.Refuse(791001, "The download ticket has expired."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        using MemoryStream file = new();
        NetBrainTafLiteClient lite = await LiteAsync(client);

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(() => lite.DownloadAsync("old", file, Ct));

        Assert.Equal(791001, refusal.StatusCode);
        Assert.Equal(0, file.Length);
    }

    [Fact]
    public async Task ADT_rows_are_read_by_column_name_from_each_cell_s_shape()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V3/TAF/Lite/adt/data", _ => FakeNetBrain.Ok("\"adtName\":\"Critical Application Path\",\"columns\":[{\"name\":\"Path\",\"type\":\"Path\"},{\"name\":\"Path Devices\",\"type\":\"Device List\"},"
            + "{\"name\":\"Count\",\"type\":\"Int\"}],\"rows\":[[{\"id\":\"p-1\",\"name\":\"SJC - BOS\",\"Path\":\"SJC - BOS\"},{\"value\":[\"13.82.11.2\"],\"Path Devices\":[\"13.82.11.2\"]},{\"value\":\"1\"}]],"
            + "\"summary\":\"1 Rows 3 Columns\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainAdtData data = await (await LiteAsync(client)).GetAdtDataAsync(new() { Endpoint = "T123123Z", PassKey = "Aaaa$$", AutoRefresh = true, PageSize = 50 }, Ct);

        Assert.Equal("{\"endpoint\":\"T123123Z\",\"passKey\":\"Aaaa$$\",\"filterDevices\":[],\"option\":{\"autoRefresh\":true,\"pageSize\":50}}", fake.Calls("POST", "/V3/TAF/Lite/adt/data").Single().Body);
        Assert.Equal(("Critical Application Path", "1 Rows 3 Columns", "Device List"), (data.AdtName, data.Summary, data.Columns[1].Type));
        IReadOnlyList<KeyValuePair<string, JsonElement>> row = data.GetRow(0);
        Assert.Equal(["Path", "Path Devices", "Count"], row.Select(c => c.Key));
        Assert.Equal(("SJC - BOS", "13.82.11.2", "1"), (row[0].Value.GetString(), row[1].Value[0].GetString(), row[2].Value.GetString()));
    }

    [Fact]
    public async Task Only_R12_and_later_have_TAF_Lite()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient r11 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();

        await Assert.ThrowsAsync<NetBrainVersionException>(() => r11.GetServiceAsync<NetBrainR12Service>(Ct));
    }

    [Fact]
    public async Task A_map_kind_or_a_state_NetBrain_adds_later_is_kept_and_an_empty_time_or_kind_is_none()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V3/TAF/Lite/result", _ => FakeNetBrain.Ok("\"taskId\":\"t-1\",\"status\":7"));
        fake.On("POST", "/V3/TAF/Lite/result/datas", _ => (HttpStatusCode.OK, "[{\"niId\":\"ni-1\",\"timePoint\":\"\","
            + "\"maps\":[{\"id\":\"m-1\",\"type\":\"external map\"},{\"id\":\"m-2\",\"type\":\"Path Map\"},{\"id\":\"m-3\",\"type\":\"\"}]}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainTafLiteClient lite = await LiteAsync(client);

        NetBrainTafLiteStatus status = await lite.GetStatusAsync("T1", "t-1", Ct);
        NetBrainIntentResult result = Assert.Single(await lite.GetIntentResultsAsync("T1", "r-1", cancellationToken: Ct));

        Assert.Equal((NetBrainTafLiteTaskStatus)7, status.Status);
        Assert.Null(result.TimePoint);
        Assert.Equal([NetBrainIntentMapType.ExternalMap, new NetBrainIntentMapType("Path Map"), default], result.Maps.Select(m => m.Type));
        Assert.Equal("external map", result.Maps[0].Type.ToString());
    }
}
