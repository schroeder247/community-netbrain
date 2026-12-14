// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using Community.NetBrain.Devices;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>PowerShell idioms: names with wildcards, rows piped from Import-Csv, and Tab completing what NetBrain names.</summary>
public sealed class PipelineIdiomTests
{
    [Fact]
    public async Task Get_NBDevice_matches_a_hostname_pattern_on_what_NetBrain_lists_and_sends_no_hostname()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Devices",
            "\"devices\":[{\"id\":\"1\",\"hostname\":\"CORE1\",\"mgmtIP\":\"10.0.0.1\"},{\"id\":\"2\",\"hostname\":\"edge1\",\"mgmtIP\":\"10.0.0.2\"},"
            + "{\"id\":\"3\",\"hostname\":\"core2\",\"mgmtIP\":\"10.0.0.3\"},{\"id\":\"4\",\"hostname\":\"lab9\",\"mgmtIP\":\"10.0.0.4\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = ModuleHarness.Shell();
        shell.AddCommand("Import-Module").AddParameter("Name", Path.Combine(Path.GetDirectoryName(typeof(NetBrainCmdlet).Assembly.Location)!, "Community.NetBrain.psd1"));
        await shell.InvokeAsync();
        shell.Commands.Clear();
        shell.AddScript("param($c) Get-NBDevice core*, LAB9 -Connection $c").AddArgument(connection);

        PSDataCollection<PSObject> found = await shell.InvokeAsync();

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal(["CORE1", "core2", "lab9"], found.Select(o => ((NetBrainDevice)o.BaseObject).Hostname));
        Assert.DoesNotContain("hostname=", Assert.Single(server.Calls("GET", "/V1/CMDB/Devices")).Query, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task New_NBUser_creates_one_user_per_row_piped_from_a_CSV()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/CMDB/Users", "\"statusDescription\":\"Success.\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = ModuleHarness.Shell();
        shell.AddCommand("Import-Module").AddParameter("Name", Path.Combine(Path.GetDirectoryName(typeof(NetBrainCmdlet).Assembly.Location)!, "Community.NetBrain.psd1"));
        await shell.InvokeAsync();
        shell.Commands.Clear();
        shell.AddScript("""
            param($c)
            "UserName,Email,FirstName,LastName,Department`nalice,alice@example.com,Alice,Ng,NetOps`nbob,bob@example.com,Bob,Li,NetOps" |
                ConvertFrom-Csv | New-NBUser -Connection $c
            """).AddArgument(connection);

        await shell.InvokeAsync();

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        IReadOnlyList<ModuleCall> created = server.Calls("POST", "/V1/CMDB/Users");
        Assert.Equal(2, created.Count);
        Assert.Contains("\"alice@example.com\"", created[0].Body, StringComparison.Ordinal);
        Assert.Contains("\"NetOps\"", created[1].Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Tab_completes_tenant_names_once_a_minute_and_domains_of_the_tenant_typed()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Tenants", "\"tenants\":[{\"tenantId\":\"t-1\",\"tenantName\":\"Initial Tenant\"},{\"tenantId\":\"t-2\",\"tenantName\":\"Prod\"}]");
        server.Answer("GET", "/V1/CMDB/Domains", "\"domains\":[{\"domainId\":\"d-1\",\"domainName\":\"Production\",\"tenantId\":\"t-2\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        Hashtable bound = new() { ["Connection"] = await ConnectAsync(client) };

        string[] tenants = [.. new NetBrainTenantCompleter().CompleteArgument("Set-NBTenant", "Tenant", "", null!, bound).Select(c => c.CompletionText)];
        int asked = server.Calls("GET", "/V1/CMDB/Tenants").Count;
        string[] again = [.. new NetBrainTenantCompleter().CompleteArgument("Set-NBTenant", "Tenant", "p", null!, bound).Select(c => c.CompletionText)];
        bound["Tenant"] = "Prod";
        string[] domains = [.. new NetBrainDomainCompleter().CompleteArgument("Remove-NBDomain", "Domain", "Pro", null!, bound).Select(c => c.CompletionText)];

        Assert.Equal(["'Initial Tenant'", "Prod"], tenants);
        Assert.Equal(["Prod"], again);
        Assert.Equal(asked + 1, server.Calls("GET", "/V1/CMDB/Tenants").Count); // the second Tab was answered from the cache; the domains' tenant lookup asked once
        Assert.Equal(["Production"], domains);
        Assert.Contains("tenantId=t-2", Assert.Single(server.Calls("GET", "/V1/CMDB/Domains")).Query, StringComparison.Ordinal);
    }
}
