// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Aam;
using Community.NetBrain.ChangeManagement;
using Community.NetBrain.DeviceSettings;
using Community.NetBrain.Devices;
using Community.NetBrain.Discovery;
using Community.NetBrain.NetworkSettings;
using Community.NetBrain.Paths;
using Community.NetBrain.Services;
using Community.NetBrain.Topology;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>
/// The gaps docs/sdk-coverage.md listed: fields NetBrain documents that had no property, and typed calls no test's
/// fake server answered by their documented path.
/// </summary>
public sealed class ApiGapTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Each_resolved_gateway_carries_the_address_it_was_resolved_for_and_does_not_send_it_back()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Path/Gateways", _ => FakeNetBrain.Ok("\"gatewayList\":[{\"gatewayName\":\"core1.Eth1(10.8.197.7)\",\"type\":\"Device Interface\",\"payload\":\"{}\"}],\"transip\":\"10.8.197.11\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainPathGateway gateway = Assert.Single(await (await client.GetServiceAsync(Ct)).Paths.ResolveGatewaysAsync("web01", Ct));

        Assert.Equal("10.8.197.11", gateway.ResolvedFor);
        Assert.DoesNotContain("10.8.197.11", System.Text.Json.JsonSerializer.Serialize(gateway, Http.PathsJsonContext.Default.NetBrainPathGateway), StringComparison.Ordinal);
        Assert.False(gateway.AdditionalProperties.ContainsKey("transip"));
    }

    [Fact]
    public async Task One_IP_rows_carry_their_external_switch_ports_and_batch_added_paths_their_golden_path_state()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Topology/OneIPTable", _ => FakeNetBrain.Ok("\"OneIPList\":[{\"ip\":\"10.0.0.1\",\"extSwitchPorts\":[{\"switch\":\"sw1\"}]},{\"ip\":\"10.0.0.2\"}],\"paging\":{\"hasMore\":false}"));
        fake.On("POST", "/V3/AAM/Batch/Add", _ => FakeNetBrain.Ok("\"data\":[{\"aamName\":\"app\",\"id\":\"p-1\",\"advancedOption\":{\"debugMode\":true},\"historyApplicationCount\":2,\"goldenPathType\":0,"
            + "\"autoSetGolden\":{\"finished\":false,\"calcCount\":3,\"notChangedCount\":1},\"latestPathApplication\":{\"verifiedResult\":0}}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);

        List<NetBrainOneIpEntry> rows = [];
        await foreach (NetBrainOneIpEntry row in netbrain.Topology.EnumerateOneIpTableAsync(new NetBrainOneIpQuery(), Ct)) rows.Add(row);
        NetBrainAamBatchPath path = Assert.Single(await ((NetBrainR13Service)netbrain).Aam.AddPathsInBatchAsync([new NetBrainAamApplicationPaths("app") { Paths = [new("web", "10.0.0.1", "10.0.0.2")] }], cancellationToken: Ct));

        Assert.Equal("sw1", Assert.Single(rows[0].ExtSwitchPorts).GetProperty("switch").GetString());
        Assert.Empty(rows[1].ExtSwitchPorts);
        Assert.Equal((true, 2, 0), (path.Options!.DebugMode, path.HistoryApplicationCount, path.GoldenPathType));
        Assert.Equal(new NetBrainAamAutoSetGolden { Finished = false, CalculationCount = 3, NotChangedCount = 1 }, path.AutoSetGolden);
        Assert.Equal(0, path.LatestPathApplication!.Value.GetProperty("verifiedResult").GetInt32());
        Assert.False(path.AdditionalProperties.ContainsKey("autoSetGolden"));
    }

    [Fact]
    public async Task An_8_x_seed_names_its_front_server_by_alias_and_the_alias_shows_in_its_text()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Discovery/Tasks/nightly/Seeds", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainDiscoverySeed seed = new("10.0.0.1") { FrontServerOrGroupAlias = "fs-east" };

        await (await client.GetServiceAsync(Ct)).Discovery.AddSeedsAsync("nightly", [seed], Ct);

        Assert.Contains("\"frontServerOrGroupAlias\":\"fs-east\"", fake.Calls("POST", "/V1/CMDB/Discovery/Tasks/nightly/Seeds").Single().Body, StringComparison.Ordinal);
        Assert.Contains("FrontServerOrGroupAlias = fs-east", seed.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_schedule_moves_to_the_heading_s_ScheduledTask_path_when_the_examples_path_answers_404()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/CM/Tasks/ScheduledTask", _ => FakeNetBrain.Ok("\"scheduled_task_id\":\"st-1\""));
        fake.On("PUT", "/V1/CMDB/CM/Tasks/ScheduledTask", _ => FakeNetBrain.Ok("\"scheduled_task_id\":\"st-1\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainChangeManagementClient cm = (await client.GetServiceAsync(Ct)).ChangeManagement;
        DateTimeOffset start = new(2027, 1, 4, 9, 0, 0, TimeSpan.Zero);

        string? id = await cm.ScheduleAsync(NetBrainChangeRunbookKey.ByRunbook("r-1"), start, start.AddHours(1), Ct);
        NetBrainChangeSchedule moved = await cm.UpdateScheduleAsync(NetBrainChangeRunbookKey.ByTicket("CHG1"), start.AddDays(1), start.AddDays(1).AddHours(1), Ct);

        Assert.Equal(("st-1", "st-1"), (id, moved.ScheduledTaskId));
        Assert.Single(fake.Calls("POST", "/V1/CM/Tasks/ScheduleTask"));
        Assert.Contains("CHG1", Assert.Single(fake.Calls("PUT", "/V1/CMDB/CM/Tasks/ScheduledTask")).Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Discovery_tasks_are_listed_and_edited_and_a_switch_port_and_module_attribute_reach_their_documented_paths()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Discovery/Tasks", _ => FakeNetBrain.Ok("\"tasks\":[{\"id\":\"t-1\",\"name\":\"Weekly core\",\"enable\":true}]"));
        fake.On("PUT", "/V1/CMDB/Discovery/Tasks", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/Topology/Devices/10.0.0.9/ConnectedSwitchPort", _ => FakeNetBrain.Ok("\"hostname\":\"sw1\",\"interface\":\"Gi0/9\""));
        fake.On("POST", "/V1/CMDB/Modules/Attributes", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);
        NetBrainDiscoveryTaskDefinition task = new("Weekly core", new DateOnly(2026, 12, 14), new DateOnly(2027, 12, 31), NetBrainDiscoverySchedule.Weekly(1, [DayOfWeek.Monday], new TimeOnly(2, 30)));

        NetBrainDiscoveryTask listed = Assert.Single(await netbrain.Discovery.ListAsync(Ct));
        await netbrain.Discovery.UpdateAsync(task, "Weekly edge", Ct);
        NetBrainConnectedSwitchPort port = await netbrain.Topology.GetConnectedSwitchPortAsync("10.0.0.9", Ct);
        await netbrain.Modules.CreateAttributeAsync(new NetBrainAttributeDefinition("asset_tag", NetBrainAttributeDataType.Text), Ct);

        Assert.Equal(("t-1", true), (listed.Id, listed.Enable));
        Assert.Contains("Weekly edge", Assert.Single(fake.Calls("PUT", "/V1/CMDB/Discovery/Tasks")).Body, StringComparison.Ordinal);
        Assert.Equal(new NetBrainConnectedSwitchPort("10.0.0.9", "sw1", "Gi0/9"), port);
        Assert.Contains("asset_tag", Assert.Single(fake.Calls("POST", "/V1/CMDB/Modules/Attributes")).Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Network_settings_are_changed_by_alias_and_API_server_settings_read_on_their_own()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V1/CMDB/NetworkSettings", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/SharedDeviceSettings/APIServerSetting", _ => FakeNetBrain.Ok("\"shareDeviceSettings\":[{\"HostName\":\"R1\",\"ManageIp\":\"10.0.0.1\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainService netbrain = await client.GetServiceAsync(Ct);

        await netbrain.NetworkSettings.UpdateAsync(new NetBrainNetworkSettingsChange { TelnetLogin = new NetBrainTelnetLogin("ops") { UserName = "netops" } }, Ct);
        List<NetBrainDeviceSettings> settings = [];
        await foreach (NetBrainDeviceSettings s in netbrain.SharedDeviceSettings.EnumerateAsync(new() { Section = NetBrainDeviceSettingsSection.ApiServers }, Ct)) settings.Add(s);

        Assert.Contains("\"netops\"", Assert.Single(fake.Calls("PUT", "/V1/CMDB/NetworkSettings")).Body, StringComparison.Ordinal);
        Assert.Equal("R1", Assert.Single(settings).Hostname);
    }
}
