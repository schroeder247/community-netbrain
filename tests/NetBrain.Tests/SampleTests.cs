// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.Paths;
using Community.NetBrain.Samples;
using Community.NetBrain.Services;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>
/// Runs the learning path's samples (samples/NetBrain.Samples, compiled into this project) against the fake server, so
/// an example the documentation shows is one that works: each test answers what the sample asks and checks it asked it.
/// </summary>
public sealed class SampleTests
{
    private const string Transactions = "/V1/CMDB/Sites/Transactions";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<NetBrainR13Service> R13Async(FakeNetBrain fake, TimeProvider? time = null)
    {
        NetBrainClientBuilder builder = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13);
        if (time is not null) builder = builder.UseTimeProvider(time);
        return await builder.Build().GetServiceAsync<NetBrainR13Service>(Ct);
    }

    [Fact]
    public async Task Lesson_2_filters_queries_and_reads_a_site()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Devices", _ => FakeNetBrain.Ok("\"devices\":[{\"id\":\"d-1\",\"mgmtIP\":\"10.1.1.1\",\"hostname\":\"core1\"}]"));
        fake.On("GET", "/V1/CMDB/Sites/SiteInfo", _ => FakeNetBrain.Ok("\"siteInfo\":{\"siteId\":\"s-1\",\"sitePath\":\"My Network/US/HQ\",\"isContainer\":false}"));
        fake.On("GET", "/V1/CMDB/Sites/Devices", _ => FakeNetBrain.Ok("\"devices\":[{\"id\":\"d-1\",\"mgmtIP\":\"10.1.1.1\",\"hostname\":\"core1\"}]"));
        NetBrainR13Service netbrain = await R13Async(fake);

        await ReadingData.FilterAsync(netbrain);
        await ReadingData.QueryAsync(netbrain);
        await ReadingData.SitesAsync(netbrain);

        Assert.Equal(2, fake.Calls("GET", "/V1/CMDB/Devices").Count);
        Assert.Equal(["s-1"], fake.Calls("GET", "/V1/CMDB/Sites/Devices").Single().QueryValues("siteId"));
    }

    [Fact]
    public async Task Lesson_3_reports_a_refused_site_change_and_rolls_the_transaction_back()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Transactions, _ => FakeNetBrain.Ok())
            .On("DELETE", Transactions, _ => FakeNetBrain.Ok())
            .On("POST", Transactions + "/Heartbeat", _ => FakeNetBrain.Ok())
            .On("POST", "/V1/CMDB/Sites/Leaf", _ => FakeNetBrain.Refuse(791007, "The site already exists."));
        NetBrainR13Service netbrain = await R13Async(fake);

        await ErrorsAndChanges.RefusalsAsync(netbrain, Ct);

        Assert.Single(fake.Calls("DELETE", Transactions));
        Assert.Empty(fake.Calls("PUT", Transactions));
    }

    [Fact]
    public async Task Lesson_4_waits_for_a_discovery_and_a_path_and_takes_up_a_path_by_its_id()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> discovery = new([2, 11]);
        fake.On("POST", "/V1/CMDB/Discovery/Tasks/Nightly core/Run", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/Nightly core/Status", _ =>
        {
            // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"taskStatus\":" + discovery.Dequeue());
        });
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/Nightly core/Results", _ => FakeNetBrain.Ok("\"devices\":[]"));
        fake.On("GET", "/V1/CMDB/Path/Gateways", _ => FakeNetBrain.Ok("\"gatewayList\":[{\"gatewayName\":\"core1.Ethernet1/3(10.1.1.1)\",\"type\":\"Device Interface\","
            + "\"payload\":\"{\\\"ip\\\": \\\"10.1.1.1\\\", \\\"endPointInfo\\\": null, \\\"device\\\": \\\"core1\\\"}\"}]"));
        fake.On("POST", "/V1/CMDB/Path/Calculation", _ => FakeNetBrain.Ok("\"taskID\":\"t-1\""));
        fake.On("GET", "/V1/CMDB/Path/Calculation/t-1/Status", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(2));
            return FakeNetBrain.Ok("\"result\":{\"resultCode\":2,\"resultDescription\":\"Succeeded\"}");
        });
        fake.On("GET", "/V1/CMDB/Path/Calculation/t-1/OverView", _ => FakeNetBrain.Ok("\"path_overview\":[]"));
        NetBrainR13Service netbrain = await R13Async(fake, time);
        NetBrainPathGateway gateway = (await netbrain.Paths.ResolveGatewaysAsync("10.1.1.10", Ct))[0];

        await LongRunningWork.DiscoveryAsync(netbrain, Ct);
        await LongRunningWork.PathAsync(netbrain, Ct);
        await LongRunningWork.ResumeAsync(netbrain, new(IPAddress.Parse("10.1.1.10"), gateway, IPAddress.Parse("10.2.2.20")), Ct);

        Assert.Equal(2, fake.Calls("GET", "/V1/CMDB/Discovery/Tasks/Nightly core/Status").Count);
        Assert.Equal(2, fake.Calls("POST", "/V1/CMDB/Path/Calculation").Count);
    }

    [Fact]
    public async Task The_site_transaction_guide_makes_every_change_then_commits()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Transactions, _ => FakeNetBrain.Ok())
            .On("PUT", Transactions, _ => FakeNetBrain.Ok())
            .On("DELETE", Transactions, _ => FakeNetBrain.Ok())
            .On("POST", Transactions + "/Heartbeat", _ => FakeNetBrain.Ok())
            .On("POST", "/V1/CMDB/Sites/Parent", _ => FakeNetBrain.Ok())
            .On("POST", "/V1/CMDB/Sites/Leaf", _ => FakeNetBrain.Ok())
            .On("POST", "/V1/CMDB/Sites/Devices", _ => FakeNetBrain.Ok());
        NetBrainR13Service netbrain = await R13Async(fake);

        await Guides.TransactionAsync(netbrain, Ct);

        Assert.Single(fake.Calls("PUT", Transactions));
    }

    [Fact]
    public async Task The_untyped_call_and_the_test_double_samples_work_as_shown()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", "/V1/CMDB/Devices/Attributes", _ => FakeNetBrain.Ok());
        NetBrainR13Service netbrain = await R13Async(fake);

        await Production.UntypedAsync(netbrain);
        bool counted = await Testing.CountsAsync();

        Assert.Single(fake.Calls("PUT", "/V1/CMDB/Devices/Attributes"));
        Assert.True(counted);
    }

    [Fact]
    public async Task The_telemetry_page_watches_events_follows_a_discovery_run_and_registers_the_telemetry_service()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> states = new([2, 10]);
        fake.On("POST", "/V1/CMDB/Discovery/Tasks/Nightly core/Run", _ => FakeNetBrain.Ok());
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/Nightly core/Status", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"taskStatus\":" + states.Dequeue());
        });
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/Nightly core/LiveAccessLog", _ => FakeNetBrain.Ok("\"liveLogs\":[]"));
        fake.On("GET", "/V1/CMDB/Discovery/Tasks/Nightly core/Results", _ => FakeNetBrain.Ok("\"devices\":[{\"mgmtIP\":\"10.0.0.1\",\"ping\":\"Failed\"}]"));
        NetBrainR13Service netbrain = await R13Async(fake, time);
        using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(Ct);

        // The first poll reports the error; the fake cancels the watch from its second poll.
        fake.On("GET", "/V1/CMDB/EventConsole", call =>
        {
            if (fake.Calls("GET", "/V1/CMDB/EventConsole").Count > 3) stop.Cancel();
            return FakeNetBrain.Ok(call.QueryValues("eventLevel").Single() == "2" ? "\"content\":[{\"eventId\":\"e-1\",\"count\":1}]" : "\"content\":[]");
        });
        Task watching = Watching.EventsAsync(netbrain, stop.Token);
        time.Advance(TimeSpan.FromSeconds(15));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => watching);
        await Watching.DiscoveryAsync(netbrain, Ct);
        await using Microsoft.Extensions.DependencyInjection.ServiceProvider provider = Watching.Telemetry("id", "secret");

        Assert.Single(fake.Calls("POST", "/V1/CMDB/Discovery/Tasks/Nightly core/Run"));
        Assert.Single(fake.Calls("GET", "/V1/CMDB/Discovery/Tasks/Nightly core/Results"));
        Assert.NotNull(provider.GetService(typeof(Microsoft.Extensions.Hosting.IHostedService)));
    }
}
