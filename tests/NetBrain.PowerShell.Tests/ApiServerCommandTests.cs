// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Security;
using Community.NetBrain.ApiServers;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class ApiServerCommandTests
{
    private static SecureString Secret(string text)
    {
        SecureString secret = new();
        foreach (char c in text) secret.AppendChar(c);
        secret.MakeReadOnly();
        return secret;
    }

    [Fact]
    public async Task API_servers_are_piped_to_Set_NBApiServerCredential_which_takes_a_PSCredential()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/APIServers", "\"apiServers\":[{\"id\":\"3cf1\",\"serverName\":\"ServiceNow Lab\",\"username\":\"admin\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell list = Command("Get-NBApiServer", connection);
        using SecureString password = Secret("Sn0w-pw");
        using SmaPowerShell set = Command("Set-NBApiServerCredential", connection);
        set.AddParameter("Credential", new PSCredential("svc", password)).AddParameter("Confirm", false);

        PSObject[] servers = await InvokeAsync(list);
        await InvokeAsync(set, [.. servers.Select(s => s.BaseObject)]);

        Assert.False(set.HadErrors, string.Join("; ", set.Streams.Error));
        Assert.Equal("ServiceNow Lab", ((NetBrainApiServer)Assert.Single(servers).BaseObject).ServerName);
        Assert.Equal("{\"serverName\":\"ServiceNow Lab\",\"username\":\"svc\",\"password\":\"Sn0w-pw\"}", server.Body("PUT", "/V1/CMDB/ApiServers"));
    }

    [Fact]
    public async Task AWS_accounts_are_added_by_parameter_set_rekeyed_with_a_secure_string_and_listed()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/CMDB/ApiServers/AWSAccounts", "\"id\":\"b928\"");
        server.Answer("GET", "/V1/CMDB/ApiServers/AWSAccounts", "\"accounts\":[{\"id\":\"b928\",\"AccessMethod\":\"RoleBased\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell role = Command("New-NBAwsAccount", connection);
        role.AddParameter("AccountId", "222").AddParameter("Name", "AWS ROLE").AddParameter("FrontServer", "fs").AddParameter("RoleName", "Monitor").AddParameter("ExternalId", "ext-1").AddParameter("Confirm", false);
        using SecureString secret = Secret("new-key");
        using SmaPowerShell rekey = Command("Set-NBAwsAccount", connection);
        rekey.AddParameter("Id", "b928").AddParameter("SecretAccessKey", secret).AddParameter("Confirm", false);
        using SmaPowerShell list = Command("Get-NBAwsAccount", connection);

        PSObject[] id = await InvokeAsync(role);
        await InvokeAsync(rekey);
        PSObject[] accounts = await InvokeAsync(list);

        Assert.Equal("b928", Assert.Single(id).BaseObject);
        Assert.Equal("{\"accountId\":\"222\",\"name\":\"AWS ROLE\",\"AccessMethod\":\"RoleBased\",\"RoleName\":\"Monitor\",\"ExternalId\":\"ext-1\",\"frontServerAndGroupId\":\"fs\"}",
            server.Body("POST", "/V1/CMDB/ApiServers/AWSAccounts"));
        Assert.Equal("{\"id\":\"b928\",\"AWS_SERVER_SECRET_KEY\":\"new-key\"}", server.Body("PATCH", "/V1/CMDB/ApiServers/AWSAccounts"));
        Assert.Equal(NetBrainAwsAccessMethod.RoleBased, ((NetBrainAwsAccount)Assert.Single(accounts).BaseObject).AccessMethod);
    }

    [Fact]
    public async Task Deleting_an_account_or_an_instance_s_data_asks_at_high_impact()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        using SmaPowerShell remove = Command("Remove-NBTechInstance", await ConnectAsync(client));
        remove.AddParameter("TechType", "AWS").AddParameter("Instance", "111").AddParameter("WhatIf");

        await InvokeAsync(remove);

        Assert.Empty(server.Requests);
        Assert.All(new[] { typeof(Commands.RemoveNBAwsAccountCommand), typeof(Commands.RemoveNBTechInstanceCommand) },
            t => Assert.Equal(ConfirmImpact.High, ((CmdletAttribute)Attribute.GetCustomAttribute(t, typeof(CmdletAttribute))!).ConfirmImpact));
    }
}
