// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.DeviceGroups;
using Community.NetBrain.Services;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class DeviceGroupsTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_group_handle_makes_no_call_until_asked_and_sends_its_id_to_each_call()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/DeviceGroups/g-7/devices", _ => FakeNetBrain.Ok("\"devices\":[\"core1\"]"));
        fake.On("POST", "/V1/CMDB/DeviceGroups/g-7/devices", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/DeviceGroups/g-7/devices", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/DeviceGroups/g-7", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);
        int before = fake.Requests.Count;

        NetBrainDeviceGroupClient core = netbrain.DeviceGroups["g-7"];

        Assert.Equal((before, "g-7", "g-7"), (fake.Requests.Count, core.Id, core.ToString()));
        Assert.Throws<ArgumentException>(() => netbrain.DeviceGroups[" "]);
        await core.AddMembersAsync(["core2"], Ct);
        IReadOnlyList<string> members = await core.GetMembersAsync(Ct);
        await core.RemoveMembersAsync(["core1"], Ct);
        await core.DeleteAsync(Ct);

        Assert.Equal(["core1"], members);
        Assert.Equal("{\"devices\":[\"core2\"]}", fake.Calls("POST", "/V1/CMDB/DeviceGroups/g-7/devices").Single().Body);
        Assert.Equal("{\"devices\":[\"core1\"]}", fake.Calls("DELETE", "/V1/CMDB/DeviceGroups/g-7/devices").Single().Body);
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/DeviceGroups/g-7"));
    }

    [Fact]
    public async Task A_group_NetBrain_does_not_list_is_null_to_Find_and_an_error_to_Get()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/DeviceGroups", _ => FakeNetBrain.Ok("\"deviceGroups\":[{\"id\":\"g1\",\"name\":\"Shared Device Groups/Core\",\"type\":2}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);

        Assert.Null(await netbrain.DeviceGroups["g-ghost"].FindAsync(Ct));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => netbrain.DeviceGroups["g-ghost"].GetAsync(Ct));
        Assert.Contains("g-ghost", missing.Message, StringComparison.Ordinal);
        Assert.Equal("Shared Device Groups/Core", (await netbrain.DeviceGroups["g1"].GetAsync(Ct)).Name);
    }
}
