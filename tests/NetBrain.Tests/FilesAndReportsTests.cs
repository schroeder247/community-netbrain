// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.AuditLogs;
using Community.NetBrain.ChangeAnalysis;
using Community.NetBrain.Files;
using Community.NetBrain.Services;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class FilesAndReportsTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task The_file_tree_is_listed_by_folder_and_by_path_and_a_file_downloaded_with_NetBrain_s_name()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Files/", _ => FakeNetBrain.Ok("\"items\":[{\"id\":\"f-1\",\"name\":\"Public/OpenTopo\",\"type\":0},{\"originalId\":\"m-1\",\"id\":\"f-2\",\"name\":\"Public/test/Map3\",\"type\":11}]"));
        fake.On("POST", "/V1/CMDB/Files/GetFolderIdByFolderPath", _ => FakeNetBrain.Ok("\"folderId\":\"3db7\""));
        fake.On("POST", "/V1/CMDB/Files/BinaryFiles/GetAllFilesByFolderPath", _ => FakeNetBrain.Ok("\"items\":[{\"originalId\":\"697c\",\"id\":\"a562\",\"name\":\"Public/test/deviceinfo\",\"type\":999}]"));
        fake.OnFile("GET", "/V1/CMDB/Files/BinaryFiles/download/a562", [1, 2, 3], "application/octet-stream", "../deviceinfo.txt");
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainFilesClient files = (await client.GetServiceAsync(Ct)).Files;

        IReadOnlyList<NetBrainFileItem> root = await files.GetAllAsync(types: [NetBrainFileType.Folder, NetBrainFileType.Map], cancellationToken: Ct);
        await files.GetAllAsync(cancellationToken: Ct);
        string folderId = await files.GetFolderIdAsync("Public/test", Ct);
        NetBrainFileItem file = Assert.Single(await files.GetAllByPathAsync("Public/test", Ct));
        using MemoryStream content = new();
        string? name = await files.DownloadAsync(file.Id!, content, Ct);

        Assert.Equal([(NetBrainFileType.Folder, "Public/OpenTopo"), (NetBrainFileType.Map, "Public/test/Map3")], root.Select(i => (i.Type!.Value, i.Name!)));
        Assert.Equal("{\"folderId\":\"\",\"fileTypes\":[0,11]}", fake.Calls("POST", "/V1/CMDB/Files/")[0].Body);
        Assert.Equal("{\"folderId\":\"\",\"fileTypes\":[0,11,21,999]}", fake.Calls("POST", "/V1/CMDB/Files/")[1].Body);
        Assert.Equal(("3db7", "{\"folderpath\":\"Public/test\"}"), (folderId, fake.Calls("POST", "/V1/CMDB/Files/GetFolderIdByFolderPath").Single().Body));
        Assert.Equal((NetBrainFileType.WindowsFile, "697c"), (file.Type!.Value, file.OriginalId!));
        Assert.Equal("deviceinfo.txt", name);
        Assert.Equal([1, 2, 3], content.ToArray());
    }

    [Fact]
    public async Task A_Change_Analysis_report_is_exported_waited_for_until_every_file_is_processed_and_downloaded()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> processed = new([0, 1, 2]);
        fake.On("POST", "/V1/CMDB/ChangeAnalysis/Export/Tasks", _ => FakeNetBrain.Ok("\"taskID\":\"ca-1\""));
        fake.On("GET", "/V1/CMDB/ChangeAnalysis/Export/Tasks/ca-1/Status", _ =>
        {
            // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
            time.Advance(TimeSpan.FromSeconds(3));
            return FakeNetBrain.Ok("\"fileTotal\":2,\"fileProcessed\":" + processed.Dequeue());
        });
        fake.OnFile("GET", "/V1/CMDB/ChangeAnalysis/Export/Tasks/ca-1/Download", [0x50, 0x4B], "application/zip", "ChangeAnalysis.zip");
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainChangeAnalysisClient analysis = (await client.GetServiceAsync(Ct)).ChangeAnalysis;
        NetBrainChangeAnalysisExport report = new()
        {
            Start = new DateTimeOffset(2020, 6, 1, 4, 0, 0, TimeSpan.Zero),
            End = new DateTimeOffset(2020, 6, 2, 4, 0, 0, TimeSpan.Zero),
            DataTypes = [NetBrainChangeAnalysisDataTypes.Configuration, NetBrainChangeAnalysisDataTypes.Table("BGP Neighbors")],
        };
        using MemoryStream file = new();

        string? name = await analysis.ExportAsync(report, file, cancellationToken: Ct);

        Assert.Equal("{\"startDate\":\"2020-06-01T04:00:00.000Z\",\"endDate\":\"2020-06-02T04:00:00.000Z\",\"dataTypeList\":[\"config/config\",\"nctTable/BGP Neighbors\"],\"deviceIDList\":[]}",
            fake.Calls("POST", "/V1/CMDB/ChangeAnalysis/Export/Tasks").Single().Body);
        Assert.Equal(3, fake.Calls("GET", "/V1/CMDB/ChangeAnalysis/Export/Tasks/ca-1/Status").Count);
        Assert.Equal(("ChangeAnalysis.zip", 2L), (name, file.Length));
        await Assert.ThrowsAsync<ArgumentException>(() => analysis.StartExportAsync(report with { DataTypes = [] }, Ct));
    }

    [Fact]
    public async Task Audit_logs_are_read_100_at_a_time_with_From_and_To_until_a_short_page()
    {
        using FakeNetBrain fake = new();
        string Entry(int i) => "{\"time\":\"2025-08-28T14:19:57.476Z\",\"userName\":\"user" + i + "\",\"tenantName\":\"\",\"module\":\"Login\",\"message\":\"Log in\",\"status\":0}";
        fake.On("GET", "/V1/CMDB/AuditLogs", call => FakeNetBrain.Ok("\"auditLogs\":[" + string.Join(",", Enumerable.Range(int.Parse(call.QueryValues("skip").Single(), System.Globalization.CultureInfo.InvariantCulture),
            call.QueryValues("skip").Single() == "0" ? 100 : 30).Select(Entry)) + "]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainAuditLogQuery query = new()
        {
            Start = new DateTimeOffset(2025, 8, 28, 16, 20, 0, TimeSpan.FromHours(2)),
            End = new DateTimeOffset(2025, 8, 28, 15, 37, 0, TimeSpan.Zero),
            Modules = ["Login", "Device Management"],
        };

        List<NetBrainAuditLog> logs = [];
        await foreach (NetBrainAuditLog log in (await client.GetServiceAsync(Ct)).AuditLogs.EnumerateAsync(query, Ct)) logs.Add(log);

        Assert.Equal(130, logs.Count);
        Assert.Equal(("user0", null, "Login", new DateTimeOffset(2025, 8, 28, 14, 19, 57, 476, TimeSpan.Zero)), (logs[0].UserName, logs[0].TenantName, logs[0].Module, logs[0].Time!.Value));
        FakeNetBrain.Recorded first = fake.Calls("GET", "/V1/CMDB/AuditLogs")[0];
        Assert.Equal(("2025-08-28T14:20:00.000Z", "2025-08-28T15:37:00.000Z", "100"), (first.QueryValues("From").Single(), first.QueryValues("To").Single(), first.QueryValues("limit").Single()));
        Assert.Equal(["Login", "Device Management"], first.QueryValues("modules"));
        Assert.Equal(["0", "100"], fake.Calls("GET", "/V1/CMDB/AuditLogs").Select(c => c.QueryValues("skip").Single()));
    }

    [Fact]
    public async Task A_folder_NetBrain_answers_no_id_for_is_null_to_Find_and_an_error_to_Get()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Files/GetFolderIdByFolderPath", _ => FakeNetBrain.Ok("\"folderId\":\"\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainFilesClient files = (await client.GetServiceAsync(Ct)).Files;

        Assert.Null(await files.FindFolderIdAsync("Public/Nowhere", Ct));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => files.GetFolderIdAsync("Public/Nowhere", Ct));
        Assert.Contains("Public/Nowhere", missing.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_audit_log_server_that_ignores_skip_is_read_once_not_forever()
    {
        using FakeNetBrain fake = new();
        string page = string.Join(',', Enumerable.Range(1, 100).Select(i => "{\"time\":\"2026-01-01T00:00:" + (i % 60).ToString("00", System.Globalization.CultureInfo.InvariantCulture) + "Z\",\"machineName\":\"m" + i + "\"}"));
        fake.On("GET", "/V1/CMDB/AuditLogs", _ => FakeNetBrain.Ok("\"auditLogs\":[" + page + "]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        DateTimeOffset from = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        int count = await (await client.GetServiceAsync(Ct)).AuditLogs.EnumerateAsync(from, from.AddDays(1), Ct).CountAsync(Ct);

        Assert.Equal(100, count);
        Assert.Equal(2, fake.Calls("GET", "/V1/CMDB/AuditLogs").Count);
    }

    [Fact]
    public async Task An_audit_log_s_address_and_time_are_typed_and_read_leniently_and_a_span_needs_no_query()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/AuditLogs", _ => FakeNetBrain.Ok("\"auditLogs\":["
            + "{\"time\":\"2020-05-26T14:18:22.785Z\",\"ipAddress\":\"96.237.64.81\"},"
            + "{\"time\":\"2025-08-28T14:19:57.476Z\",\"ipAddress\":\"2607:fea8:60e2:6f00:cdbd:100c:327d:e6f6\"},"
            + "{\"time\":\"\",\"ipAddress\":\"\"},{\"time\":\"soon\",\"ipAddress\":\"workstation-7\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        DateTimeOffset from = new(2020, 5, 26, 0, 0, 0, TimeSpan.Zero);

        List<NetBrainAuditLog> logs = [];
        await foreach (NetBrainAuditLog log in (await client.GetServiceAsync(Ct)).AuditLogs.EnumerateAsync(from, from.AddYears(6), Ct)) logs.Add(log);

        Assert.Equal([System.Net.IPAddress.Parse("96.237.64.81"), System.Net.IPAddress.Parse("2607:fea8:60e2:6f00:cdbd:100c:327d:e6f6"), null, null], logs.Select(l => l.IpAddress));
        Assert.Equal([new DateTimeOffset(2020, 5, 26, 14, 18, 22, 785, TimeSpan.Zero), new DateTimeOffset(2025, 8, 28, 14, 19, 57, 476, TimeSpan.Zero), null, null], logs.Select(l => l.Time));
        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/AuditLogs").Single();
        Assert.Equal(("2020-05-26T00:00:00.000Z", "2026-05-26T00:00:00.000Z"), (call.QueryValues("From").Single(), call.QueryValues("To").Single()));
        Assert.Empty(call.QueryValues("modules"));
    }

    [Fact]
    public async Task Devices_are_searched_by_keyword_on_R12_a_hundred_at_a_time_until_a_page_holds_fewer()
    {
        using FakeNetBrain fake = new();
        string[] first = [.. Enumerable.Range(0, 100).Select(i => "BJ-" + i.ToString(System.Globalization.CultureInfo.InvariantCulture))];
        fake.On("GET", "/V3/CMDB/Search", call => call.QueryValues("index").Single() == "0"
            ? FakeNetBrain.Ok("\"searchResult\":{\"devices\":[" + string.Join(',', first.Select(n => "{\"deviceName\":\"" + n + "\"}")) + "]}")
            : FakeNetBrain.Ok("\"searchResult\":{\"devices\":[{\"deviceName\":\"BJ*POP\"},{\"deviceName\":\"BJ_core_3550\"}]}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR12Service r12 = await client.GetServiceAsync<NetBrainR12Service>(Ct);

        List<string> names = await r12.Search.EnumerateDevicesAsync("bj", Ct).ToListAsync(Ct);
        List<string> few = await r12.Search.EnumerateDevicesAsync("bj", Ct).Take(3).ToListAsync(Ct);

        Assert.Equal([.. first, "BJ*POP", "BJ_core_3550"], names);
        Assert.Equal(["BJ-0", "BJ-1", "BJ-2"], few);
        Assert.Equal(["0", "100", "0"], fake.Calls("GET", "/V3/CMDB/Search").Select(c => c.QueryValues("index").Single()));
        Assert.All(fake.Calls("GET", "/V3/CMDB/Search"), c => Assert.Equal(("bj", "100"), (c.QueryValues("keyword").Single(), c.QueryValues("limit").Single())));
        Assert.Throws<ArgumentException>(() => r12.Search.EnumerateDevicesAsync(" ", Ct));
    }

    [Fact]
    public async Task A_search_follows_the_index_a_server_answers_and_stops_on_a_page_it_has_seen()
    {
        using FakeNetBrain fake = new();
        string page = "\"searchResult\":{\"devices\":[" + string.Join(',', Enumerable.Range(0, 100).Select(i => "{\"deviceName\":\"D" + i.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\"}")) + "]},\"index\":4000";
        fake.On("GET", "/V3/CMDB/Search", _ => FakeNetBrain.Ok(page));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR12Service r12 = await client.GetServiceAsync<NetBrainR12Service>(Ct);

        List<string> names = await r12.Search.EnumerateDevicesAsync("d", Ct).ToListAsync(Ct);

        Assert.Equal(100, names.Count);
        Assert.Equal(["0", "4001"], fake.Calls("GET", "/V3/CMDB/Search").Select(c => c.QueryValues("index").Single()));
    }
}
