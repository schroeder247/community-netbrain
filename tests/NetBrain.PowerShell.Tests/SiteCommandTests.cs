// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Text.Json;
using Community.NetBrain.Sites;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class SiteCommandTests
{
    private const string Transactions = "/V1/CMDB/Sites/Transactions";

    [Fact]
    public async Task Piped_hostnames_are_added_in_one_call_inside_one_committed_transaction()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("Add-NBSiteDevice", connection);
        shell.AddParameter("Path", "My Network/EMEA/Berlin");

        await InvokeAsync(shell, "ber-core1", "ber-core2");

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal(["POST " + Transactions, "POST /V1/CMDB/Sites/Devices", "PUT " + Transactions, "DELETE " + Transactions], server.CallsUnder("/V1/CMDB/Sites"));
        JsonElement body = JsonElement.Parse(server.Body("POST", "/V1/CMDB/Sites/Devices"));
        Assert.Equal("My Network/EMEA/Berlin", body.GetProperty("sitePath").GetString());
        Assert.Equal(["ber-core1", "ber-core2"], body.GetProperty("devices").EnumerateArray().Select(d => d.GetString()));
        Assert.False(JsonElement.Parse(server.Body("PUT", Transactions)).GetProperty("rebuildSite").GetBoolean());
    }

    [Fact]
    public async Task Piped_sites_are_named_by_path_and_a_refusal_discards_the_whole_transaction()
    {
        using ModuleServer server = new();
        server.Refuse("DELETE", "/V1/CMDB/Sites", call => call.Query.Contains("Old2", StringComparison.Ordinal));
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("Remove-NBSite", connection);
        shell.AddParameter("Confirm", false);

        await InvokeAsync(shell, new NetBrainSite { Id = "id-1", Path = new("My Network/Old1") }, new NetBrainSite { Id = "id-2", Path = new("My Network/Old2") });

        ErrorRecord error = Assert.Single(shell.Streams.Error);
        Assert.StartsWith("NetBrainRefused.NotFound", error.FullyQualifiedErrorId, StringComparison.Ordinal);
        Assert.Equal(["POST " + Transactions, "DELETE /V1/CMDB/Sites", "DELETE /V1/CMDB/Sites", "DELETE " + Transactions], server.CallsUnder("/V1/CMDB/Sites"));
        Assert.All(server.Calls("DELETE", "/V1/CMDB/Sites"), call =>
        {
            Assert.Contains("sitePath=My%20Network%2FOld", call.Query, StringComparison.Ordinal);
            Assert.DoesNotContain("siteId", call.Query, StringComparison.Ordinal);
        });
    }

    [Fact]
    public async Task WhatIf_creates_nothing_and_opens_no_transaction()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("New-NBSite", connection);
        shell.AddParameter("Path", new[] { "My Network/EU", "My Network/EU/Paris" }).AddParameter("WhatIf");

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Empty(server.Requests);
    }

    [Fact]
    public async Task Setting_one_property_writes_back_the_others_as_they_were_read()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Sites/SiteInfo", "\"siteInfo\":{\"siteId\":\"s-7\",\"sitePath\":\"My Network/EMEA/Berlin\",\"siteType\":2,"
            + "\"properties\":{\"name\":\"Berlin\",\"region\":\"EMEA\",\"locAdr\":\"Alexanderplatz 1\",\"employeeNum\":40,\"deviceNum\":8,\"customizedInfo\":{\"tags\":\"core\",\"owner\":\"noc\"}}}");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("Set-NBSiteProperty", connection);
        shell.AddParameter("Path", "My Network/EMEA/Berlin")
            .AddParameter("Region", "Europe").AddParameter("CustomizedInfo", new System.Collections.Hashtable { ["owner"] = "neteng" });

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal(["POST " + Transactions, "GET /V1/CMDB/Sites/SiteInfo", "PUT /V1/CMDB/Sites/SiteInfo", "PUT " + Transactions, "DELETE " + Transactions], server.CallsUnder("/V1/CMDB/Sites"));
        JsonElement properties = JsonElement.Parse(server.Body("PUT", "/V1/CMDB/Sites/SiteInfo")).GetProperty("properties");
        Assert.Equal(("Europe", "Alexanderplatz 1", 40), (properties.GetProperty("region").GetString(), properties.GetProperty("locAdr").GetString(), properties.GetProperty("employeeNum").GetInt32()));
        Assert.Equal(("core", "neteng"), (properties.GetProperty("customizedInfo").GetProperty("tags").GetString(), properties.GetProperty("customizedInfo").GetProperty("owner").GetString()));
        Assert.False(properties.TryGetProperty("name", out _));
    }

    [Fact]
    public async Task A_site_property_change_on_8x_is_one_version_error_and_nothing_is_sent()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("Set-NBSiteProperty", connection);
        shell.AddParameter("Path", "My Network/EMEA/Berlin").AddParameter("Region", "Europe");

        await InvokeAsync(shell);

        Assert.Equal("NetBrainVersion,Community.NetBrain.PowerShell.Commands.SetNBSitePropertyCommand", Assert.Single(shell.Streams.Error).FullyQualifiedErrorId);
        Assert.Empty(server.Requests);
    }

    [Fact]
    public void Deleting_a_site_asks_for_confirmation_at_high_impact()
    {
        CmdletAttribute remove = (CmdletAttribute)Attribute.GetCustomAttribute(typeof(Commands.RemoveNBSiteCommand), typeof(CmdletAttribute))!;

        Assert.Equal(ConfirmImpact.High, remove.ConfirmImpact);
    }
}
