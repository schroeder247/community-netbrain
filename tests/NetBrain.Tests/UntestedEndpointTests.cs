// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Services;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>
/// Calls docs/sdk-coverage.md listed as typed but answered by no test: each is sent where NetBrain documents it, with
/// the values it was given.
/// </summary>
public sealed class UntestedEndpointTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_device_group_is_created_given_members_read_and_removed_and_deleted_by_id()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/DeviceGroups", _ => FakeNetBrain.Ok("\"deviceGroupID\":\"g-1\""));
        fake.On("POST", "/V1/CMDB/DeviceGroups/g-1/devices", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/DeviceGroups/g-1/devices", _ => FakeNetBrain.Ok("\"devices\":[\"core1\",\"core2\"]"));
        fake.On("DELETE", "/V1/CMDB/DeviceGroups/g-1/devices", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V1/CMDB/DeviceGroups/g-1", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().Build();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);

        string id = await netbrain.DeviceGroups.CreateAsync("Core", description: "Core routers", cancellationToken: Ct);
        await netbrain.DeviceGroups.AddMembersAsync(id, ["core1", "core2"], Ct);
        IReadOnlyList<string> members = await netbrain.DeviceGroups.ListMembersAsync(id, Ct);
        await netbrain.DeviceGroups.RemoveMembersAsync(id, ["core2"], Ct);
        await netbrain.DeviceGroups.DeleteAsync(id, Ct);

        Assert.Equal("g-1", id);
        Assert.Equal(["core1", "core2"], members);
        string created = Assert.Single(fake.Calls("POST", "/V1/CMDB/DeviceGroups")).Body;
        Assert.Contains("\"Core\"", created, StringComparison.Ordinal);
        Assert.Contains("\"public\"", created, StringComparison.Ordinal);
        Assert.Contains("core2", Assert.Single(fake.Calls("POST", "/V1/CMDB/DeviceGroups/g-1/devices")).Body, StringComparison.Ordinal);
        Assert.DoesNotContain("core1", Assert.Single(fake.Calls("DELETE", "/V1/CMDB/DeviceGroups/g-1/devices")).Body, StringComparison.Ordinal);
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/DeviceGroups/g-1"));
    }

    [Fact]
    public async Task A_discovery_task_s_seeds_are_read_and_the_task_deleted_by_name()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/Nightly/Seeds", _ => FakeNetBrain.Ok("\"IPs\":[\"10.1.1.1\",\"10.1.1.2\"]"));
        fake.On("DELETE", "/V1/CMDB/Discovery/Tasks/Nightly", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().Build();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);

        IReadOnlyList<string> seeds = await netbrain.Discovery.ListSeedsAsync("Nightly", Ct);
        await netbrain.Discovery.DeleteAsync("Nightly", Ct);

        Assert.Equal(["10.1.1.1", "10.1.1.2"], seeds);
        Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Discovery/Tasks/Nightly"));
    }

    [Fact]
    public async Task Devices_are_deleted_by_address_and_name_in_one_body()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V1/CMDB/Devices", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().Build();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);

        await netbrain.Devices.DeleteAsync(hostnames: ["old-core"], managementIps: ["10.1.1.1"], cancellationToken: Ct);

        string body = Assert.Single(fake.Calls("DELETE", "/V1/CMDB/Devices")).Body;
        Assert.Contains("10.1.1.1", body, StringComparison.Ordinal);
        Assert.Contains("old-core", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_ADT_table_is_deleted_by_path_and_an_AAM_application_by_id()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", "/V3/CMDB/ADT/Manual/Tables", _ => FakeNetBrain.Ok());
        fake.On("DELETE", "/V3/AAM/Application/a-1", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().Build();
        NetBrainR12Service r12 = await client.GetServiceAsync<NetBrainR12Service>(Ct);

        await r12.Adt.DeleteTableByPathAsync("Shared/Inventory", Ct);
        await r12.Aam.DeleteApplicationAsync("a-1", Ct);

        Assert.Equal(["Shared/Inventory"], Assert.Single(fake.Calls("DELETE", "/V3/CMDB/ADT/Manual/Tables")).QueryValues("path"));
        Assert.Single(fake.Calls("DELETE", "/V3/AAM/Application/a-1"));
    }
}
