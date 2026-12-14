// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class PathAndDomainCommandTests
{
    private const string Gateway = "{\"gatewayName\":\"core1.Ethernet1/3(10.8.197.7)\",\"type\":\"Device Interface\",\"payload\":\"{}\"}";

    [Fact]
    public async Task A_working_domain_named_by_name_is_set_by_its_ids()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Tenants", "\"tenants\":[{\"tenantId\":\"t-1\",\"tenantName\":\"Initial Tenant\"}]");
        server.Answer("GET", "/V1/CMDB/Domains", "\"domains\":[{\"domainId\":\"d-1\",\"domainName\":\"Production\",\"tenantId\":\"t-1\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Set-NBDomain", await ConnectAsync(client));
        shell.AddParameter("Tenant", "initial tenant").AddParameter("Domain", "PRODUCTION").AddParameter("Confirm", false);

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("{\"tenantId\":\"t-1\",\"domainId\":\"d-1\"}", server.Calls("PUT", "/V1/Session/CurrentDomain")[^1].Body);
    }

    [Fact]
    public async Task A_path_without_a_gateway_is_calculated_through_the_first_NetBrain_resolves()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Path/Gateways", "\"gatewayList\":[" + Gateway + "]");
        server.Answer("POST", "/V1/CMDB/Path/Calculation", "\"taskID\":\"p-1\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Start-NBPathCalculation", await ConnectAsync(client));
        shell.AddParameter("Source", "10.8.197.11").AddParameter("Destination", "10.8.1.51").AddParameter("Confirm", false);

        object task = Assert.Single(await InvokeAsync(shell)).BaseObject;

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("p-1", task);
        Assert.Contains("ipOrHost=10.8.197.11", Assert.Single(server.Calls("GET", "/V1/CMDB/Path/Gateways")).Query, StringComparison.Ordinal);
        Assert.Contains("\"gatewayName\":\"core1.Ethernet1/3(10.8.197.7)\"", server.Body("POST", "/V1/CMDB/Path/Calculation"), StringComparison.Ordinal);
    }
}
