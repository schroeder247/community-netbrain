// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Text.Json;
using Community.NetBrain.Tenants;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class TenantCommandTests
{
    private const string Tenants = """
        "tenants":[{"tenantId":"t-1","tenantName":"Lab","description":"Test lab","licenseInfo":{"modules":[{"name":"Foundation","amount":100,"max_amount":500},{"name":"Change Management","amount":10,"enable":false}],"networkTechs":[{"name":"Cisco ACI","amount":5}]}},
                   {"tenantId":"t-2","tenantName":"Prod"}]
        """;

    private const string Domains = """
        "domains":[{"domainId":"d-1","domainName":"Core","tenantId":"t-1","licenseInfo":{"modules":[{"name":"Foundation","amount":50}]}}]
        """;

    [Fact]
    public async Task Setting_a_module_amount_sends_the_tenant_s_name_description_and_other_amounts_as_they_were_read()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Tenants", Tenants);
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Set-NBTenant", await ConnectAsync(client));
        shell.AddParameter("Tenant", "lab").AddParameter("Module", new Hashtable { ["Foundation"] = 200 });

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal(
            "{\"tenantId\":\"t-1\",\"tenantName\":\"Lab\",\"description\":\"Test lab\",\"licenseInfo\":{\"modules\":[{\"name\":\"Foundation\",\"amount\":200},"
            + "{\"name\":\"Change Management\",\"amount\":10,\"enable\":false}],\"networkTechs\":[{\"name\":\"Cisco ACI\",\"amount\":5}]}}",
            server.Body("PUT", "/V3/CMDB/Tenants"));
    }

    [Fact]
    public async Task A_new_8x_domain_is_created_in_the_named_tenant_and_written_with_the_id_NetBrain_gave_it()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Tenants", Tenants);
        server.Answer("POST", "/V1/CMDB/Domains", "\"domainId\":\"d-9\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        using SmaPowerShell shell = Command("New-NBDomain", await ConnectAsync(client));
        shell.AddParameter("Tenant", "Prod").AddParameter("Name", "Edge").AddParameter("MaximumNodes", 25);

        PSObject[] output = await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        NetBrainDomain domain = Assert.IsType<NetBrainDomain>(Assert.Single(output).BaseObject);
        Assert.Equal(("d-9", "Edge", "t-2"), (domain.Id, domain.Name, domain.TenantId));
        Assert.Equal("{\"tenantId\":\"t-2\",\"domainName\":\"Edge\",\"maximumNodes\":25}", server.Body("POST", "/V1/CMDB/Domains"));
    }

    [Fact]
    public async Task A_domain_name_two_tenants_use_is_refused_until_the_tenant_is_named()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Tenants", Tenants);
        server.Answer("GET", "/V1/CMDB/Domains", Domains);
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell ambiguous = Command("Remove-NBDomain", connection);
        ambiguous.AddParameter("Domain", "Core").AddParameter("Confirm", false);
        using SmaPowerShell named = Command("Remove-NBDomain", connection);
        named.AddParameter("Domain", "Core").AddParameter("Tenant", "Lab").AddParameter("Confirm", false);

        await InvokeAsync(ambiguous);
        await InvokeAsync(named);

        Assert.Contains("2 tenants have a domain named 'Core'", Assert.Single(ambiguous.Streams.Error).ToString(), StringComparison.Ordinal);
        Assert.False(named.HadErrors, string.Join("; ", named.Streams.Error));
        Assert.Single(server.Calls("DELETE", "/V1/CMDB/Domains/d-1"));
    }

    [Fact]
    public async Task Piped_user_names_are_given_a_domain_with_their_roles_by_number()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Tenants", Tenants);
        server.Answer("GET", "/V1/CMDB/Domains", Domains);
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R11);
        using SmaPowerShell shell = Command("Add-NBDomainUser", await ConnectAsync(client));
        shell.AddParameter("Domain", "d-1").AddParameter("Tenant", "t-1").AddParameter("Role", new[] { "Engineer", "Guest" });

        await InvokeAsync(shell, "alice", "bob");

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal(
            ["{\"domainId\":\"d-1\",\"users\":[{\"userName\":\"alice\",\"roles\":[7,8]}]}", "{\"domainId\":\"d-1\",\"users\":[{\"userName\":\"bob\",\"roles\":[7,8]}]}"],
            server.Calls("POST", "/V1/CMDB/Domains/Users").Select(c => c.Body));
    }

    [Fact]
    public async Task A_new_tenant_s_database_password_is_taken_as_a_credential_and_sent()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V3/CMDB/Tenants", "\"tenantId\":\"t-7\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("New-NBTenant", await ConnectAsync(client));
        using System.Security.SecureString password = new();
        foreach (char c in "m0ngo") password.AppendChar(c);
        shell.AddParameter("Name", "Lab").AddParameter("Module", new Hashtable { ["Foundation"] = 10 })
            .AddParameter("TenantDataServer", new[] { "10.0.0.5" }).AddParameter("TenantDataCredential", new PSCredential("nb", password));

        PSObject[] output = await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("t-7", Assert.IsType<NetBrainTenant>(Assert.Single(output).BaseObject).Id);
        JsonElement data = JsonElement.Parse(server.Body("POST", "/V3/CMDB/Tenants")).GetProperty("advancedOptions").GetProperty("tenantConnSetting");
        Assert.Equal(("nb", "m0ngo"), (data.GetProperty("user").GetString(), data.GetProperty("password").GetString()));
    }

    [Fact]
    public async Task WhatIf_deletes_no_tenant_and_lists_none()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Remove-NBTenant", await ConnectAsync(client));
        shell.AddParameter("Tenant", "Lab").AddParameter("WhatIf");

        await InvokeAsync(shell);

        Assert.DoesNotContain(server.Requests, r => r.Path.StartsWith("/V1/CMDB/Tenants", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task A_domain_licence_template_is_asked_for_by_the_named_tenant_s_id()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Tenants", Tenants);
        server.Answer("GET", "/V3/CMDB/Domains/LicenseTemplate/t-2", "\"licenseInfo\":{\"modules\":[{\"name\":\"Foundation\",\"amount\":0}]}");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R11);
        using SmaPowerShell shell = Command("Get-NBLicenseTemplate", await ConnectAsync(client));
        shell.AddParameter("Tenant", "Prod");

        PSObject[] output = await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("Foundation", Assert.Single(Assert.IsType<NetBrainLicenseInfo>(Assert.Single(output).BaseObject).Modules).Name);
    }

    [Fact]
    public async Task On_8x_the_system_licence_is_the_licence_nodes_shown_per_tenant_and_domain()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/System/nodeinfo", """
            "totalMaximumNodes":5000,"totalFreeNodes":1000,"totalUsedNodes":4000,
            "tenants":[{"tenantId":"t-1","tenantName":"Lab","tenantMaximumNodes":4000,"tenantFreeNodes":3000,"tenantUsedNodes":1000,
                        "domains":[{"domainId":"d-1","domainName":"Core","domainMaximumNodes":1000,"domainFreeNodes":919,"domainUsedNodes":81}]}]
            """);
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = Command("Get-NBSystemLicense", connection);
        using SmaPowerShell shown = Command("Get-NBSystemLicense", connection);
        shown.AddCommand("Out-String");

        PSObject[] output = await InvokeAsync(shell);
        string text = string.Concat((await InvokeAsync(shown)).Select(o => o.ToString()));

        Assert.False(shell.HadErrors || shown.HadErrors, string.Join("; ", shell.Streams.Error.Concat(shown.Streams.Error)));
        NetBrainLicenseNodes nodes = Assert.IsType<NetBrainLicenseNodes>(Assert.Single(output).BaseObject);
        Assert.Equal(4000, nodes.TotalUsedNodes);
        Assert.Contains("Lab 1000 of 4000", text, StringComparison.Ordinal);
        Assert.Contains("Lab/Core 81 of 1000", text, StringComparison.Ordinal);
        Assert.DoesNotContain("d-1", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Licence_usage_before_R12_is_one_version_error_and_nothing_is_sent()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R11);
        using SmaPowerShell shell = Command("Get-NBDomainLicenseUsage", await ConnectAsync(client));

        await InvokeAsync(shell);

        Assert.IsType<NetBrainVersionException>(Assert.Single(shell.Streams.Error).Exception);
        Assert.Empty(server.Requests);
    }

    [Fact]
    public async Task Automation_resources_are_shared_without_overwriting_when_asked_and_each_status_is_written()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/CMDB/Tenants/AutomationResources", "\"resources\":[{\"sourcePath\":\"Shared Parsers in Tenant/system\",\"tenants\":{\"Prod\":\"Success\"}}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Copy-NBAutomationResource", await ConnectAsync(client));
        shell.AddParameter("Path", "Shared Parsers in Tenant/system").AddParameter("Type", "Parser").AddParameter("TargetTenant", new[] { "Prod" }).AddParameter("NoOverwrite");

        PSObject[] output = await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("Success", Assert.IsType<NetBrainSharedAutomationResource>(Assert.Single(output).BaseObject).Tenants["Prod"]);
        Assert.Equal("{\"resources\":[{\"type\":\"Parser\",\"sourcePath\":\"Shared Parsers in Tenant/system\",\"overwrite\":false}],\"tenants\":[\"Prod\"]}",
            server.Body("POST", "/V1/CMDB/Tenants/AutomationResources"));
    }
}
