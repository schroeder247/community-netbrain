// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.Aam;
using Community.NetBrain.Services;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class AamTests
{
    private const string Application = "/V3/AAM/Application";
    private const string Path = "/V3/AAM/Application/Path";
    private const string App = "\"id\":\"ddc7\",\"name\":\"App01\",\"description\":\"worker\",\"relatedDevices\":[{\"deviceId\":\"549b\",\"deviceName\":\"BJ*POP\",\"weight\":10}]";
    private const string OnePath = "{\"id\":\"1d23\",\"name\":\"p1\",\"source\":\"BJ-R2\",\"sourceIp\":\"172.24.10.10\",\"dest\":\"BJ-R3\",\"destIp\":\"BJ-R3\",\"protocol\":256,\"protocolKeyWord\":\"IPv4\","
        + "\"advancedOption\":{\"useSettingType\":0,\"calcWhenDeniedByACL\":false,\"useCommandsWithArguments\":false,\"enablePathFixup\":true},\"routingScheme\":0,\"group\":\"\",\"applicationId\":\"ddc7\",\"applicationName\":\"App01\"}";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<NetBrainAamClient> AamAsync(NetBrainClient client) => (await client.GetServiceAsync<NetBrainR12Service>(Ct)).Aam;

    [Fact]
    public async Task Applications_are_created_with_their_devices_read_by_id_and_by_name_on_the_singular_path_and_updated()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Application, _ => FakeNetBrain.Ok(App));
        fake.On("PUT", Application, _ => FakeNetBrain.Ok(App));
        fake.On("GET", Application, _ => FakeNetBrain.Ok("\"id\":\"7e30\",\"name\":\"ADT\""));
        fake.On("GET", Application + "/ddc7", _ => FakeNetBrain.Ok(App));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainAamClient aam = await AamAsync(client);
        NetBrainAamApplicationDefinition definition = new() { Name = "App01", Description = "worker", RelatedDevices = [new() { DeviceName = "BJ*POP", Weight = 10 }, new() { DeviceName = "BJ-R1" }] };

        NetBrainAamApplication created = await aam.CreateApplicationAsync(definition, overwrite: true, Ct);
        NetBrainAamApplication byName = await aam.GetApplicationByNameAsync("ADT", Ct);
        NetBrainAamApplication byId = await aam.GetApplicationAsync("ddc7", Ct);
        await aam.UpdateApplicationAsync("ddc7", definition with { Description = null }, Ct);

        Assert.Equal("{\"name\":\"App01\",\"description\":\"worker\",\"relatedDevices\":[{\"deviceName\":\"BJ*POP\",\"weight\":10},{\"deviceName\":\"BJ-R1\"}],\"overwrite\":true}", fake.Calls("POST", Application).Single().Body);
        Assert.Equal("{\"id\":\"ddc7\",\"name\":\"App01\",\"relatedDevices\":[{\"deviceName\":\"BJ*POP\",\"weight\":10},{\"deviceName\":\"BJ-R1\"}]}", fake.Calls("PUT", Application).Single().Body);
        Assert.Equal(("ddc7", "549b", 10), (created.Id, created.RelatedDevices.Single().DeviceId, created.RelatedDevices.Single().Weight!.Value));
        Assert.Equal(("ADT", 0), (byName.Name, byName.RelatedDevices.Count));
        Assert.Equal("ADT", Assert.Single(fake.Calls("GET", Application).Single().QueryValues("application")));
        Assert.Equal("App01", byId.Name);
    }

    [Fact]
    public async Task Paths_are_added_with_the_examples_option_spelling_read_from_paths_or_path_updated_and_deleted()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Path, _ => FakeNetBrain.Ok("\"paths\":[" + OnePath + "]"));
        fake.On("GET", Path + "/1d23", _ => FakeNetBrain.Ok("\"path\":" + OnePath));
        fake.On("GET", Path, _ => FakeNetBrain.Ok("\"path\":" + OnePath));
        fake.On("PUT", Path, _ => FakeNetBrain.Ok("\"path\":" + OnePath));
        fake.On("DELETE", Path + "/1d23", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainAamClient aam = await AamAsync(client);
        NetBrainAamPathDefinition definition = new() { Name = "p1", Source = "172.24.10.10", Destination = "BJ-R3", ProtocolKeyword = "IPv4", DestinationPort = "443", Options = new() { UseCommandsWithArguments = true, ContinueWhenDeniedByAcl = false } };

        NetBrainAamPath added = Assert.Single(await aam.AddPathsAsync("ddc7", [definition], cancellationToken: Ct));
        NetBrainAamPath byId = await aam.GetPathAsync("1d23", Ct);
        await aam.GetPathByNameAsync("App01", "p1", Ct);
        await aam.UpdatePathAsync("1d23", definition with { Destination = "BJ-R1" }, Ct);
        await aam.DeletePathAsync("1d23", Ct);

        Assert.Equal("{\"applicationId\":\"ddc7\",\"paths\":[{\"name\":\"p1\",\"source\":\"172.24.10.10\",\"dest\":\"BJ-R3\",\"destPort\":\"443\",\"protocolKeyWord\":\"IPv4\",\"advancedOption\":{\"calcWhenDeniedByACL\":false,\"useCommandsWithArguments\":true}}],\"overwrite\":false}",
            fake.Calls("POST", Path).Single().Body);
        Assert.Equal(("BJ-R3", 256, "IPv4", true), (added.Destination, added.Protocol!.Value, added.ProtocolKeyword, added.Options!.EnablePathFixup!.Value));
        Assert.Equal(("1d23", NetBrainAamRoutingScheme.Unicast), (byId.Id, byId.RoutingScheme!.Value));
        FakeNetBrain.Recorded byName = fake.Calls("GET", Path).Single();
        Assert.Equal(("App01", "p1"), (byName.QueryValues("application").Single(), byName.QueryValues("path").Single()));
        Assert.StartsWith("{\"id\":\"1d23\",\"name\":\"p1\",\"source\":\"172.24.10.10\",\"dest\":\"BJ-R1\"", fake.Calls("PUT", Path).Single().Body, StringComparison.Ordinal);
        Assert.Single(fake.Calls("DELETE", Path + "/1d23"));
    }

    [Fact]
    public async Task Batches_add_and_delete_paths_by_application_name_and_the_report_takes_a_bare_list_and_reads_ports_of_either_type()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V3/AAM/Batch/Add", _ => FakeNetBrain.Ok("\"data\":[{\"aamName\":\"testApp1\",\"aamId\":\"35c0\",\"id\":\"fe96\",\"name\":\"testPath1\",\"sourceIp\":\"10.10.0.17\",\"destName\":\"10.10.19.11\",\"goldenPathType\":0}]"));
        fake.On("POST", "/V3/AAM/Batch/Delete", _ => FakeNetBrain.Ok("\"data\":[{\"application\":\"testApp1\",\"paths\":[]},{\"application\":\"testApp2\",\"paths\":[\"testPath1\"]}]"));
        fake.On("POST", "/V3/AAM/Report", _ => FakeNetBrain.Ok("\"data\":[{\"lastVerifiedResult\":1,\"previousCompareResult\":true,\"lastVerifiedTime\":\"2025-07-26T01:58:34Z\",\"applicationName\":\"testApp2\","
            + "\"pathName\":\"testPath1\",\"sourcePort\":80,\"desPort\":\"\",\"desIp\":\"10.10.19.11\",\"protocol\":\"IPv4\",\"pathNIStatusDetail\":\"\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainAamClient aam = await AamAsync(client);

        NetBrainAamBatchPath added = Assert.Single(await aam.AddPathsInBatchAsync([new() { ApplicationName = "testApp1", Paths = [new() { Name = "testPath1", Source = "10.10.0.17", Destination = "10.10.19.11" }] }], cancellationToken: Ct));
        IReadOnlyList<NetBrainAamPathSelection> deleted = await aam.DeletePathsInBatchAsync([new() { Application = "testApp1" }, new() { Application = "testApp2", Paths = ["testPath1"] }], Ct);
        NetBrainAamReportEntry row = Assert.Single(await aam.GetReportAsync(cancellationToken: Ct));
        await aam.GetReportAsync([new() { Application = "testApp2", Paths = ["testPath1"] }], Ct);

        Assert.Equal("{\"applicationPaths\":[{\"name\":\"testApp1\",\"paths\":[{\"name\":\"testPath1\",\"source\":\"10.10.0.17\",\"dest\":\"10.10.19.11\"}]}],\"overwrite\":false}", fake.Calls("POST", "/V3/AAM/Batch/Add").Single().Body);
        Assert.Equal(("testApp1", "35c0", "10.10.19.11", 0), (added.ApplicationName, added.ApplicationId, added.DestinationName, added.AdditionalProperties["goldenPathType"].GetInt32()));
        Assert.Equal("[{\"application\":\"testApp1\"},{\"application\":\"testApp2\",\"paths\":[\"testPath1\"]}]", fake.Calls("POST", "/V3/AAM/Batch/Delete").Single().Body);
        Assert.Equal([("testApp1", 0), ("testApp2", 1)], deleted.Select(d => (d.Application, d.Paths.Count)));
        Assert.Equal(("testPath1", "80", null, "IPv4", true), (row.PathName, row.SourcePort, row.DestinationPort, row.Protocol, row.PreviousCompareResult!.Value));
        Assert.Equal(["[]", "[{\"application\":\"testApp2\",\"paths\":[\"testPath1\"]}]"], fake.Calls("POST", "/V3/AAM/Report").Select(c => c.Body));
        await Assert.ThrowsAsync<ArgumentException>(() => aam.DeletePathsInBatchAsync([], Ct));
    }

    [Fact]
    public async Task A_name_another_application_has_is_refused_as_NetBrain_answers_it()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", Application, _ => FakeNetBrain.Refuse(791007, "The application with name xxx already exists."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () => await (await AamAsync(client)).UpdateApplicationAsync("ddc7", new() { Name = "xxx" }, Ct));

        Assert.Equal((791007, HttpStatusCode.OK), (refusal.StatusCode, (HttpStatusCode)refusal.HttpStatus));
    }

    [Fact]
    public async Task An_application_or_path_NetBrain_has_not_is_null_to_Find_and_an_error_to_Get()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Application + "/gone", _ => FakeNetBrain.Refuse(791006, "The application (id: gone) does not exist."));
        fake.On("GET", Application, _ => FakeNetBrain.Ok());
        fake.On("GET", Path + "/gone", _ => FakeNetBrain.Refuse(791006, "The path does not exist."));
        fake.On("GET", Path, _ => FakeNetBrain.Ok("\"paths\":[]"));
        fake.On("GET", Path + "/1d23", _ => FakeNetBrain.Ok("\"path\":" + OnePath));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainAamClient aam = await AamAsync(client);

        Assert.Null(await aam.FindApplicationAsync("gone", Ct));
        Assert.Null(await aam.FindApplicationByNameAsync("Nowhere", Ct));
        Assert.Null(await aam.FindPathAsync("gone", Ct));
        Assert.Null(await aam.FindPathByNameAsync("App01", "nowhere", Ct));
        Assert.Equal("p1", (await aam.FindPathAsync("1d23", Ct))!.Name);
        NetBrainApiException refused = await Assert.ThrowsAsync<NetBrainApiException>(() => aam.GetApplicationAsync("gone", Ct));
        NetBrainNotFoundException unnamed = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => aam.GetApplicationByNameAsync("Nowhere", Ct));
        NetBrainNotFoundException pathless = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => aam.GetPathByNameAsync("App01", "nowhere", Ct));
        Assert.Equal(NetBrainApiErrorKind.NotFound, refused.Kind);
        Assert.Contains("Nowhere", unnamed.Message, StringComparison.Ordinal);
        Assert.Contains("nowhere", pathless.Message, StringComparison.Ordinal);
        Assert.All(fake.Calls("GET", Application), call => Assert.Equal(["Nowhere"], call.QueryValues("application")));
    }

    [Fact]
    public async Task A_report_row_reads_its_time_leniently_and_keeps_a_device_s_name_as_its_source()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V3/AAM/Report", _ => FakeNetBrain.Ok("\"data\":["
            + "{\"pathName\":\"a\",\"lastVerifiedTime\":\"2025-07-26T01:58:34Z\",\"sourceIp\":\"BJ_L2_Core_3\",\"desIp\":\"10.10.19.11\"},"
            + "{\"pathName\":\"b\",\"lastVerifiedTime\":\"1/25/2019 2:31:35 PM\"},"
            + "{\"pathName\":\"c\",\"lastVerifiedTime\":\"\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        IReadOnlyList<NetBrainAamReportEntry> rows = await (await AamAsync(client)).GetReportAsync(cancellationToken: Ct);

        Assert.Equal((new DateTimeOffset(2025, 7, 26, 1, 58, 34, TimeSpan.Zero), "BJ_L2_Core_3", "10.10.19.11"), (rows[0].LastVerifiedTime!.Value, rows[0].SourceIp, rows[0].DestinationIp));
        Assert.Equal(new DateTimeOffset(2019, 1, 25, 14, 31, 35, TimeSpan.Zero), rows[1].LastVerifiedTime);
        Assert.Null(rows[2].LastVerifiedTime);
    }
}
