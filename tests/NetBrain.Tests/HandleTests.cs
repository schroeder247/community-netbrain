// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;
using Community.NetBrain.Sites;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>Handles on one object (ADR 0009 §6) and the Get/Find pairs beside them (§7).</summary>
public sealed class HandleTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<NetBrainService> ServiceAsync(FakeNetBrain fake, NetBrainServiceVersion family = NetBrainServiceVersion.R13)
    {
        NetBrainClient client = fake.Builder().WithServiceVersion(family).Build();
        return await client.GetServiceAsync(Ct);
    }

    [Fact]
    public async Task An_indexer_makes_no_call_until_the_handle_is_asked()
    {
        using FakeNetBrain fake = new();
        NetBrainService netbrain = await ServiceAsync(fake);
        int before = fake.Requests.Count;

        NetBrainDeviceClient core = netbrain.Devices["core1"];
        NetBrainSiteClient berlin = netbrain.Sites["My Network/EMEA/Berlin"];

        Assert.Equal(before, fake.Requests.Count);
        Assert.Equal(("core1", "My Network/EMEA/Berlin"), (core.Hostname, berlin.Path.ToString()));
        Assert.Throws<ArgumentException>(() => netbrain.Devices[" "]);
        Assert.Throws<ArgumentException>(() => netbrain.Sites["/nowhere"]);
    }

    [Fact]
    public async Task A_device_that_is_not_listed_is_null_to_Find_and_an_error_to_Get()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices", _ => FakeNetBrain.Ok("\"devices\":[]"));
        NetBrainService netbrain = await ServiceAsync(fake);

        Assert.Null(await netbrain.Devices["ghost"].FindAsync(Ct));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => netbrain.Devices["ghost"].GetAsync(Ct));
        Assert.Contains("ghost", missing.Message, StringComparison.Ordinal);
        Assert.All(fake.Calls("GET", "/V1/CMDB/Devices"), r => Assert.Equal(["ghost"], r.QueryValues("hostname")));
    }

    [Fact]
    public async Task A_device_handle_reads_the_device_its_configuration_and_its_data_by_its_hostname()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices", _ => FakeNetBrain.Ok("\"devices\":[{\"id\":\"d-1\",\"hostname\":\"core1\",\"mgmtIP\":\"10.0.0.1\"}]"));
        fake.On("GET", "/V1/CMDB/DataEngine/DeviceData/Configuration", _ => FakeNetBrain.Ok("\"content\":\"hostname core1\",\"time\":\"2026-01-01T00:00:00Z\""));
        fake.On("GET", "/V1/CMDB/Devices/DeviceRawData", _ => FakeNetBrain.Ok("\"content\":\"Cisco IOS\""));
        NetBrainService netbrain = await ServiceAsync(fake);
        NetBrainDeviceClient core = netbrain.Devices["core1"];

        NetBrainDevice device = await core.GetAsync(Ct);
        NetBrainDeviceConfiguration configuration = await core.GetConfigurationAsync(Ct);
        NetBrainDeviceData version = await core.GetDataAsync(NetBrainDeviceDataKind.CommandOutput, command: "show version", cancellationToken: Ct);

        Assert.Equal(IPAddress.Parse("10.0.0.1"), device.ManagementIp);
        Assert.Equal(("core1", new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)), (configuration.Hostname, configuration.RetrievedAt!.Value));
        Assert.Equal(["core1"], fake.Calls("GET", "/V1/CMDB/Devices/DeviceRawData").Single().QueryValues("hostname"));
        Assert.Equal("Cisco IOS", version.Content);
    }

    [Fact]
    public async Task A_site_NetBrain_says_it_has_not_is_null_to_Find()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Sites/SiteInfo", _ => FakeNetBrain.Refuse(791006, "Site does not exist"));
        NetBrainService netbrain = await ServiceAsync(fake);

        Assert.Null(await netbrain.Sites["My Network/Nowhere"].FindAsync(Ct));
        NetBrainApiException refused = await Assert.ThrowsAsync<NetBrainApiException>(() => netbrain.Sites["My Network/Nowhere"].GetAsync(Ct));
        Assert.Equal(NetBrainApiErrorKind.NotFound, refused.Kind);
        Assert.Equal(["My Network/Nowhere"], fake.Calls("GET", "/V1/CMDB/Sites/SiteInfo")[0].QueryValues("sitePath"));
    }

    [Fact]
    public async Task A_release_that_does_not_serve_the_call_still_throws_from_Find()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Sites/SiteInfo", _ => (HttpStatusCode.NotFound, string.Empty));
        NetBrainService netbrain = await ServiceAsync(fake);

        NetBrainApiException refused = await Assert.ThrowsAsync<NetBrainApiException>(() => netbrain.Sites["My Network/EMEA"].FindAsync(Ct));
        Assert.Equal((NetBrainApiErrorKind.NotFound, 0), (refused.Kind, refused.StatusCode));
    }
}
