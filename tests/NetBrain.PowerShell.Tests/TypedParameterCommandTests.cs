// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Text.Json;
using Community.NetBrain.Discovery;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>Cmdlet parameters typed on the BCL (ADR 0009): addresses, site paths and durations parse from what admins type.</summary>
public sealed class TypedParameterCommandTests
{
    [Theory]
    [InlineData("TimeLimit", 90, "90")]
    [InlineData("TimeLimit", "2h", "120")]
    [InlineData("TimeLimitMinutes", 30, "30")]
    [InlineData("TimeLimit", "90s", "2")]
    public async Task A_benchmark_task_s_time_limit_is_a_duration_whose_bare_number_is_minutes(string parameter, object value, string minutes)
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell create = Command("New-NBBenchmarkTask", connection);
        create.AddParameter("Name", "Nightly").AddParameter("Schedule", NetBrainDiscoverySchedule.Daily(1, new TimeOnly(2, 0)))
            .AddParameter("Site", "My Network/US/Boston").AddParameter(parameter, value).AddParameter("Confirm", false);

        await InvokeAsync(create);

        Assert.False(create.HadErrors, string.Join("; ", create.Streams.Error));
        JsonElement body = JsonElement.Parse(server.Body("POST", "/V1/CMDB/Benchmark/Tasks"));
        Assert.Equal(minutes, body.GetProperty("limitRunMins").GetString());
        Assert.Equal("My Network/US/Boston", body.GetProperty("deviceScope").GetProperty("scopes")[0].GetString());
    }

    [Fact]
    public async Task A_data_center_timeout_takes_a_duration_or_its_old_seconds()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/data-center/status", "\"status\":1");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell text = Command("Get-NBDataCenterStatus", connection);
        text.AddParameter("Timeout", "2m");
        using SmaPowerShell seconds = Command("Get-NBDataCenterStatus", connection);
        seconds.AddParameter("TimeoutSec", 45);

        await InvokeAsync(text);
        await InvokeAsync(seconds);

        Assert.Equal(["timeout=120", "timeout=45"], server.Calls("GET", "/V1/data-center/status").Select(c => c.Query.TrimStart('?')));
    }

    [Fact]
    public async Task Discovery_results_are_asked_for_by_typed_addresses()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Discovery/Tasks/Nightly/Results", "\"devices\":[{\"mgmtIP\":\"10.1.13.2\",\"hostname\":\"Client2\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell results = Command("Get-NBDiscoveryResult", connection);
        results.AddParameter("Task", "Nightly").AddParameter("ManagementIp", new[] { "10.1.13.2" });

        PSObject[] found = await InvokeAsync(results);

        Assert.Equal(IPAddress.Parse("10.1.13.2"), ((NetBrainDiscoveryResult)Assert.Single(found).BaseObject).ManagementIp);
        Assert.Contains("ips=10.1.13.2", server.Calls("GET", "/V1/CMDB/Discovery/Tasks/Nightly/Results").Single().Query, StringComparison.Ordinal);
    }
}
