// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Maps;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class MapTests
{
    private const string MapUrl = "https://netbrain.test/map.html?t=fb24&d=0201&id=7f71";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task An_exported_map_is_the_decoded_file_and_its_address_is_one_query_value()
    {
        using FakeNetBrain fake = new();
        byte[] file = [0x50, 0x4B, 0x03, 0x04, 0xFF];
        fake.On("GET", "/V1/CMDB/Maps", _ => FakeNetBrain.Ok("\"fileData\":\"" + Convert.ToBase64String(file) + "\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        byte[] exported = await (await client.GetServiceAsync(Ct)).Maps.ExportAsync(new Uri(MapUrl), NetBrainMapFormat.Visio, ["Page-1", "Page-2"], Ct);

        FakeNetBrain.Recorded call = fake.Calls("GET", "/V1/CMDB/Maps").Single();
        Assert.Equal(file, exported);
        Assert.Equal([MapUrl], call.QueryValues("url"));
        Assert.Equal(["visio"], call.QueryValues("format"));
        Assert.Equal(["Page-1", "Page-2"], call.QueryValues("pages"));
        Assert.Empty(call.QueryValues("id"));
    }

    [Fact]
    public async Task A_map_address_relative_to_the_server_is_sent_whole()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/Maps", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        await (await client.GetServiceAsync(Ct)).Maps.DeleteAsync(new Uri("map.html?t=fb24&d=0201&id=7f71", UriKind.Relative), Ct);

        Assert.Equal([MapUrl], fake.Calls("DELETE", "/V1/CMDB/Maps").Single().QueryValues("url"));
    }

    [Fact]
    public async Task A_map_that_does_not_exist_is_NetBrain_s_refusal()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Maps", _ => FakeNetBrain.Refuse(792010, "The map file does not exist in the tenant and domain."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(async () => await (await client.GetServiceAsync(Ct)).Maps.ExportAsync(new Uri(MapUrl), cancellationToken: Ct));

        Assert.Equal(792010, refusal.StatusCode);
        Assert.Equal(["xmap"], fake.Calls("GET", "/V1/CMDB/Maps").Single().QueryValues("format"));
    }
}
