// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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
    public async Task An_endpoint_piped_from_the_catalog_binds_its_path_and_its_method()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/DeviceGroups", "\"deviceGroups\":[{\"id\":\"g1\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("Invoke-NBApi", connection);
        shell.Commands.Clear();
        shell.AddCommand("Get-NBApiEndpoint").AddParameter("Path", "/V1/CMDB/DeviceGroups").AddParameter("All");
        shell.AddCommand("Where-Object").AddParameter("Property", "Method").AddParameter("EQ").AddParameter("Value", "GET");
        shell.AddCommand("Invoke-NBApi").AddParameter("Connection", connection);

        PSObject reply = Assert.Single(await InvokeAsync(shell));

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("g1", ((PSObject)((object[])reply.Properties["deviceGroups"].Value)[0]).Properties["id"].Value);
        Assert.Single(server.Calls("GET", "/V1/CMDB/DeviceGroups"));
    }

    [Fact]
    public async Task A_method_is_read_from_text_in_any_case_and_sent_as_HTTP_writes_it()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/CMDB/Devices/DeviceRawData", "\"content\":\"x\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Invoke-NBApi", await ConnectAsync(client));
        shell.AddParameter("Path", "/V1/CMDB/Devices/DeviceRawData").AddParameter("Method", "post").AddParameter("Confirm", false);

        await InvokeAsync(shell);

        Assert.Single(server.Calls("POST", "/V1/CMDB/Devices/DeviceRawData"));
    }
}
