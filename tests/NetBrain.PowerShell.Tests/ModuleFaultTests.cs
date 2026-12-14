// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Management.Automation.Runspaces;
using System.Runtime.CompilerServices;
using System.Security;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>How the module behaves at the edges: a stopped pipeline, an empty one, and values PowerShell hands it.</summary>
public sealed class ModuleFaultTests
{
    [Fact]
    public async Task A_pipeline_a_later_command_stops_stops_the_work_behind_it_too()
    {
        InitialSessionState state = InitialSessionState.CreateDefault2();
        if (OperatingSystem.IsWindows()) state.ExecutionPolicy = Microsoft.PowerShell.ExecutionPolicy.Bypass;   // only Windows has execution policies
        state.Commands.Add(new SessionStateCmdletEntry("Test-NBPipelineStop", typeof(TestNBPipelineStopCommand), null));
        using Runspace runspace = RunspaceFactory.CreateRunspace(state);
        runspace.Open();
        using SmaPowerShell shell = SmaPowerShell.Create(runspace);
        shell.AddCommand("Test-NBPipelineStop").AddCommand("Select-Object").AddParameter("First", 1);

        PSDataCollection<PSObject> output = await shell.InvokeAsync();

        Assert.Single(output);
        Assert.True(TestNBPipelineStopCommand.Cancelled.Task.IsCompletedSuccessfully, "the work went on after Select-Object -First stopped the pipeline");
    }

    [Fact]
    public async Task Tuning_an_empty_pipeline_tunes_nothing_rather_than_every_device()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/Devices", "\"devices\":[]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell shell = ModuleHarness.Shell();
        shell.AddCommand("Import-Module").AddParameter("Name", Path.Combine(Path.GetDirectoryName(typeof(NetBrainCmdlet).Assembly.Location)!, "Community.NetBrain.psd1"));
        await shell.InvokeAsync();
        shell.Commands.Clear();
        // A search that finds nothing, piped on: an empty pipeline in a real one.
        shell.AddScript("param($c) Get-NBDevice -Filter @{ vendor = 'no such vendor' } -Connection $c | Start-NBDeviceTune -Connection $c").AddArgument(connection);

        await shell.InvokeAsync();

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Single(server.Calls("GET", "/V1/CMDB/Devices"));
        Assert.Empty(server.Calls("POST", "/V1/CMDB/TuneDevices"));
    }

    [Fact]
    public async Task Removing_every_seed_shows_itself_under_WhatIf_and_runs_unasked_with_Force()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell preview = Command("Remove-NBDiscoverySeed", connection);
        preview.AddParameter("Task", "nightly").AddParameter("WhatIf");
        using SmaPowerShell forced = Command("Remove-NBDiscoverySeed", connection);
        forced.AddParameter("Task", "nightly").AddParameter("Force").AddParameter("Confirm", false);

        await InvokeAsync(preview);
        Assert.Empty(server.Calls("DELETE", "/V1/CMDB/Discovery/Tasks/nightly/Seeds"));
        await InvokeAsync(forced);

        Assert.False(preview.HadErrors || forced.HadErrors, string.Join("; ", preview.Streams.Error.Concat(forced.Streams.Error)));
        Assert.DoesNotContain("ips", Assert.Single(server.Calls("DELETE", "/V1/CMDB/Discovery/Tasks/nightly/Seeds")).Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_domain_without_its_tenant_is_refused_before_anything_is_sent()
    {
        using SmaPowerShell shell = ModuleHarness.Shell();
        shell.AddCommand("Import-Module").AddParameter("Name", Path.Combine(Path.GetDirectoryName(typeof(NetBrainCmdlet).Assembly.Location)!, "Community.NetBrain.psd1"));
        await shell.InvokeAsync();
        shell.Commands.Clear();
        using SecureString token = new();
        token.AppendChar('t');
        shell.AddCommand("Connect-NBServer").AddParameter("Server", "netbrain.test").AddParameter("TokenUser", token).AddParameter("Domain", "Lab");

        RuntimeException refused = await Assert.ThrowsAnyAsync<RuntimeException>(async () => await shell.InvokeAsync());

        Assert.Equal("DomainWithoutTenant", refused.ErrorRecord.FullyQualifiedErrorId.Split(',')[0]);
    }

    [Fact]
    public void Dates_and_unsigned_numbers_go_into_a_body_as_JSON_has_them_not_as_this_machine_writes_them()
    {
        string json = NetBrainPowerShellJson.ToJson(new Hashtable
        {
            ["opened"] = new DateTime(2026, 12, 12, 10, 0, 0, DateTimeKind.Utc),
            ["changed"] = new DateTimeOffset(2026, 12, 12, 10, 30, 0, TimeSpan.FromHours(1)),
            ["count"] = 7u,
            ["large"] = ulong.MaxValue,
        });

        Assert.Contains("\"opened\":\"2026-12-12T10:00:00Z\"", json, StringComparison.Ordinal);
        Assert.Contains("\"changed\":\"2026-12-12T10:30:00+01:00\"", json, StringComparison.Ordinal);
        Assert.Contains("\"count\":7", json, StringComparison.Ordinal);
        Assert.Contains("\"large\":18446744073709551615", json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task On_R12_before_R12_3_the_settings_are_the_Telnet_SSH_logins_NetBrain_has()
    {
        using ModuleServer server = new();
        server.NotServed("GET", "/V1/CMDB/NetworkSettings/All");
        server.Answer("GET", "/V1/CMDB/NetworkSettings", "\"telnetInfo\":[{\"alias\":\"lab-ssh\",\"userName\":\"netops\",\"cliMode\":0}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        using SmaPowerShell shell = Command("Get-NBNetworkSetting", await ConnectAsync(client));

        PSObject[] output = await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("lab-ssh", Assert.IsType<NetworkSettings.NetBrainNetworkSetting>(Assert.Single(output).BaseObject).Alias);
    }

    [Fact]
    public void Removing_the_module_from_a_runspace_forgets_that_runspace_s_connections()
    {
        NetBrainContext context = NetBrainContext.Of(null);
        NetBrainConnection connection = new("lab", NetBrainClient.CreateBuilder().WithEndpoint("https://netbrain.test").WithTokenUser("t").Build(), null!, "token user", sessionPerCommand: false);
        context.Add(connection, makeCurrent: true);

        IReadOnlyList<NetBrainConnection> removed = context.RemoveAll();

        Assert.Same(connection, Assert.Single(removed));
        Assert.Empty(context.Connections);
        Assert.Null(context.Current);
        Assert.DoesNotContain(connection, NetBrainContext.Live);
        connection.Client.Dispose();
    }
}

/// <summary>Writes two items, then waits until its work is cancelled, which it records.</summary>
[Cmdlet(VerbsDiagnostic.Test, "NBPipelineStop")]
public sealed class TestNBPipelineStopCommand : NetBrainCmdlet
{
    internal static TaskCompletionSource Cancelled { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryStream(Items);

    private static async IAsyncEnumerable<int> Items([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        yield return 1;
        yield return 2;
        TaskCompletionSource never = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using (cancellationToken.Register(() =>
        {
            Cancelled.TrySetResult();
            never.TrySetCanceled(cancellationToken);
        }))
        {
            await never.Task.ConfigureAwait(false);
        }
    }
}
