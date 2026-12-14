// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.DeviceTuning;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class DeviceTuningTests
{
    private const string Tune = "/V1/CMDB/TuneDevices";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string Device(string name) => "{\"deviceName\":\"" + name + "\",\"log\":\"Begin tune process\",\"TuneState\":{\"ping\":\"Succeeded\",\"mgrIp\":\"10.8.1.30\","
        + "\"mgrIntf\":\"Vlan101\",\"telnetSSH\":\"Succeeded\",\"login\":\"Succeeded\",\"enable\":\"Failed\",\"snmpRo\":\"public\",\"vendor\":\"Cisco\",\"networkServer\":\"FS2\"}}";

    private static (HttpStatusCode, string) Result(int status, IEnumerable<string> names) =>
        FakeNetBrain.Ok("\"taskId\":\"t-1\",\"status\":" + status + ",\"devices\":[" + string.Join(",", names.Select(Device)) + "]");

    private static int Begin(FakeNetBrain.Recorded call) => int.Parse(Assert.Single(call.QueryValues("begin")), System.Globalization.CultureInfo.InvariantCulture);

    [Fact]
    public async Task A_tune_task_is_started_with_its_checks_as_JSON_Booleans_and_its_id_answered()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Tune, _ => FakeNetBrain.Ok("\"taskId\":\"8bf5fc21\",\"status\":true"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();

        string id = await (await client.GetServiceAsync(Ct)).DeviceTuning.StartAsync(new() { Hostnames = ["US-BOS-SW3"], CheckPing = true, CheckCliEnable = false }, Ct);

        Assert.Equal("8bf5fc21", id);
        Assert.Equal("{\"isCheckPing\":true,\"isCheckCliEnable\":false,\"hostnames\":[\"US-BOS-SW3\"]}", fake.Calls("POST", Tune).Single().Body);
    }

    [Fact]
    public async Task Every_device_s_result_is_read_100_at_a_time_with_its_checks_and_never_prints_the_community_string()
    {
        using FakeNetBrain fake = new();
        string[] all = [.. Enumerable.Range(1, 130).Select(i => "sw" + i)];
        fake.On("GET", Tune, call => Result(3, all.Skip(Begin(call)).Take(100)));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainTuneResult result = await (await client.GetServiceAsync(Ct)).DeviceTuning.GetResultAsync("t-1", cancellationToken: Ct);

        Assert.Equal((NetBrainTuneTaskStatus.Stopped, 130), (result.Status, result.Devices.Count));
        NetBrainTuneDeviceResult first = result.Devices[0];
        Assert.Equal(("sw1", "Succeeded", "Failed", IPAddress.Parse("10.8.1.30"), "Vlan101", "FS2", "public"),
            (first.DeviceName, first.TelnetSsh, first.Enable, first.ManagementIp, first.ManagementInterface, first.FrontServer, first.SnmpReadCommunity));
        Assert.DoesNotContain("public", first.ToString(), StringComparison.Ordinal);
        Assert.Equal([0, 100], fake.Calls("GET", Tune).Select(Begin));
    }

    [Fact]
    public async Task A_management_address_that_is_empty_or_not_one_is_null()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Tune, _ => FakeNetBrain.Ok("\"taskId\":\"t-1\",\"status\":3,\"devices\":[{\"deviceName\":\"sw1\",\"TuneState\":{\"mgrIp\":\"\"}},"
            + "{\"deviceName\":\"sw2\",\"TuneState\":{\"mgrIp\":\"FS2(192.168.28.194)\"}},{\"deviceName\":\"sw3\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainTuneResult result = await (await client.GetServiceAsync(Ct)).DeviceTuning.GetResultAsync("t-1", ["sw1", "sw2", "sw3"], Ct);

        Assert.All(result.Devices, d => Assert.Null(d.ManagementIp));
    }

    [Fact]
    public async Task A_server_that_ignores_begin_is_read_once_not_forever()
    {
        using FakeNetBrain fake = new();
        string page = string.Join(',', Enumerable.Range(1, 100).Select(i => "{\"deviceName\":\"sw" + i + "\"}"));
        fake.On("GET", Tune, _ => FakeNetBrain.Ok("\"taskId\":\"t-1\",\"status\":3,\"devices\":[" + page + "]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainTuneResult result = await (await client.GetServiceAsync(Ct)).DeviceTuning.GetResultAsync("t-1", cancellationToken: Ct);

        Assert.Equal(100, result.Devices.Count);
        Assert.Equal(2, fake.Calls("GET", Tune).Count);
    }

    [Fact]
    public async Task Named_devices_results_are_asked_for_by_hostname_in_one_call()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Tune, _ => Result(1, ["sw3"]));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();

        NetBrainTuneResult result = await (await client.GetServiceAsync(Ct)).DeviceTuning.GetResultAsync("t-1", ["sw3"], Ct);

        Assert.Equal(NetBrainTuneTaskStatus.Running, result.Status);
        FakeNetBrain.Recorded call = fake.Calls("GET", Tune).Single();
        Assert.Equal(["sw3"], call.QueryValues("hostnames"));
        Assert.Empty(call.QueryValues("begin"));
    }

    [Fact]
    public async Task RunAndWait_polls_until_the_task_stops_and_answers_every_result()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> states = new([0, 1, 3]);
        fake.On("POST", Tune, _ => FakeNetBrain.Ok("\"taskId\":\"t-1\",\"status\":true"));
        fake.On("GET", Tune, call =>
        {
            if (call.QueryValues("count") is ["1"])
            {
                // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
                time.Advance(TimeSpan.FromSeconds(5));
                return Result(states.Dequeue(), []);
            }
            return Result(3, ["sw1", "sw2"]);
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R12).Build();

        NetBrainTuneResult result = await (await client.GetServiceAsync(Ct)).DeviceTuning.RunAndWaitAsync(cancellationToken: Ct);

        Assert.Equal(["sw1", "sw2"], result.Devices.Select(d => d.DeviceName));
        Assert.Equal(3, fake.Calls("GET", Tune).Count(c => c.QueryValues("count") is ["1"]));
    }

    [Fact]
    public async Task RunAndWait_refuses_a_task_NetBrain_answers_as_invalid()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Tune, _ => FakeNetBrain.Ok("\"taskId\":\"t-9\",\"status\":true"));
        fake.On("GET", Tune, _ => Result(-1, []));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDeviceTuningClient tuning = (await client.GetServiceAsync(Ct)).DeviceTuning;

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(() => tuning.RunAndWaitAsync(cancellationToken: Ct));

        Assert.Contains("t-9", refusal.Message, StringComparison.Ordinal);
    }
}
