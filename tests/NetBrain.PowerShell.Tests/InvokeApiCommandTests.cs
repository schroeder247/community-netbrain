// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class InvokeApiCommandTests
{
    [Fact]
    public async Task Whole_numbers_in_a_reply_come_out_as_whole_numbers_and_fractions_as_fractions()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Devices", "\"count\":3,\"ratio\":0.5,\"devices\":[{\"id\":7}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Invoke-NBApi", await ConnectAsync(client));
        shell.AddParameter("Path", "/V1/CMDB/Devices");

        PSObject reply = Assert.Single(await InvokeAsync(shell));

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.IsType<long>(reply.Properties["count"].Value);
        Assert.IsType<double>(reply.Properties["ratio"].Value);
        Assert.Equal(7L, ((PSObject)((object[])reply.Properties["devices"].Value)[0]).Properties["id"].Value);
    }

    [Fact]
    public async Task Query_values_go_as_NetBrain_reads_them_Booleans_in_lower_case_and_nulls_left_out()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Devices", "\"devices\":[]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Invoke-NBApi", await ConnectAsync(client));
        shell.AddParameter("Path", "/V1/CMDB/Devices").AddParameter("Query", new System.Collections.Hashtable { ["ignoreCase"] = true, ["skip"] = null });

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        string query = Assert.Single(server.Calls("GET", "/V1/CMDB/Devices")).Query;
        Assert.Contains("ignoreCase=true", query, StringComparison.Ordinal);
        Assert.DoesNotContain("skip", query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_body_that_is_not_JSON_is_one_error_record_and_nothing_is_sent()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Invoke-NBApi", await ConnectAsync(client));
        shell.AddParameter("Path", "/V1/CMDB/Sites").AddParameter("Method", "POST").AddParameter("Body", "{ not json");

        await InvokeAsync(shell);

        Assert.StartsWith("NetBrainArgument", Assert.Single(shell.Streams.Error).FullyQualifiedErrorId, StringComparison.Ordinal);
        Assert.Empty(server.Calls("POST", "/V1/CMDB/Sites"));
    }
}
