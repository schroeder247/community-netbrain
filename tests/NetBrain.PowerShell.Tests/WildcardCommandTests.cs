// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Devices;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>Names with wildcards, matched as PowerShell matches them: without regard to case.</summary>
public sealed class WildcardCommandTests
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
}
