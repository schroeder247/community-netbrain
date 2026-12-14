// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.AssessmentLibrary;
using Community.NetBrain.DownloadLibraries;
using Community.NetBrain.Plugins;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class R13AreaCommandTests
{
    private const string Libraries = "/V1/NBDownload/Libraries";

    [Fact]
    public async Task A_library_is_piped_to_Install_which_writes_the_task_ids_and_R12_is_refused()
    {
        using ModuleServer server = new();
        server.Answer("GET", Libraries, "\"libraries\":[{\"id\":\"5f1c\",\"name\":\"Cisco Assessment Library\"}]");
        server.Answer("POST", Libraries + "/5f1c/Install", "\"libraryId\":\"5f1c\",\"taskIds\":[\"6a01\",\"6a02\"]");
        await using NetBrainClient r13 = Client(server, NetBrainServiceVersion.R13);
        await using NetBrainClient r12 = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(r13);
        using SmaPowerShell list = Command("Get-NBDownloadLibrary", connection);
        list.AddParameter("Name", "Cisco Assessment Library");
        using SmaPowerShell install = Command("Install-NBDownloadLibrary", connection);
        install.AddParameter("Confirm", false);
        using SmaPowerShell uninstall = Command("Uninstall-NBDownloadLibrary", connection);
        uninstall.AddParameter("LibraryId", "5f1c").AddParameter("WhatIf");
        using SmaPowerShell old = Command("Get-NBDownloadLibrary", await ConnectAsync(r12));

        PSObject[] libraries = await InvokeAsync(list);
        PSObject[] started = await InvokeAsync(install, [.. libraries.Select(l => l.BaseObject)]);
        await InvokeAsync(uninstall);
        await InvokeAsync(old);

        Assert.Equal("5f1c", ((NetBrainDownloadLibrary)Assert.Single(libraries).BaseObject).Id);
        Assert.Equal(["6a01", "6a02"], started.Select(s => (string)s.BaseObject));
        Assert.Equal("{}", server.Body("POST", Libraries + "/5f1c/Install"));
        Assert.Empty(server.Calls("POST", Libraries + "/5f1c/Uninstall"));
        Assert.IsType<NetBrainVersionException>(Assert.Single(old.Streams.Error).Exception);
    }

    [Fact]
    public async Task Assets_are_listed_generation_started_with_its_switches_and_an_uninstall_without_a_selector_refused()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/GES/Assessment-Library/Assets", "\"assets\":[{\"id\":\"af1\",\"name\":\"NTP\",\"type\":\"AF\"}]");
        server.Answer("POST", "/V1/GES/Assessment-Library/Generate", "\"taskId\":\"1f9e\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell assets = Command("Get-NBAssessmentAsset", connection);
        assets.AddParameter("LibraryVersion", new[] { "2.0" });
        using SmaPowerShell generate = Command("Start-NBAssessmentGeneration", connection);
        generate.AddParameter("AfId", new[] { "af1" }).AddParameter("SkipMemberIntent").AddParameter("IncludeIrrelevant").AddParameter("Confirm", false);
        using SmaPowerShell uninstall = Command("Uninstall-NBAssessmentAsset", connection);
        uninstall.AddParameter("Confirm", false);

        PSObject[] listed = await InvokeAsync(assets);
        PSObject[] taskId = await InvokeAsync(generate);
        await InvokeAsync(uninstall);

        Assert.Equal("NTP", ((NetBrainAssessmentAsset)Assert.Single(listed).BaseObject).Name);
        Assert.Contains("libraryVersions=2.0", Assert.Single(server.Calls("GET", "/V1/GES/Assessment-Library/Assets")).Query, StringComparison.Ordinal);
        Assert.Equal("1f9e", Assert.Single(taskId).BaseObject);
        Assert.Equal("{\"afIds\":[\"af1\"],\"requireRelevantDevice\":false,\"runMemberIntent\":false}", server.Body("POST", "/V1/GES/Assessment-Library/Generate"));
        Assert.Equal("BadSelection", Assert.Single(uninstall.Streams.Error).FullyQualifiedErrorId.Split(',')[0]);
        Assert.Empty(server.Calls("POST", "/V1/GES/Assessment-Library/Uninstall"));
    }

    [Fact]
    public async Task A_plugin_is_saved_from_a_local_file_piped_to_Start_NBPlugin_and_waited_for_and_its_log_read()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/CMDB/Plugin", "\"plugin\":{\"id\":\"6f1c\",\"name\":\"my_plugin\",\"path\":\"My Plugins/my_plugin?domainId=d1\"}");
        server.Answer("POST", "/V1/CMDB/Plugin/Run", "\"executionId\":\"8565\",\"status\":0");
        server.Answer("GET", "/V1/CMDB/Plugin/Status/8565", "\"executionId\":\"8565\",\"status\":4");
        server.Answer("GET", "/V1/CMDB/Plugin/Log/8565", "\"logs\":[{\"level\":1,\"msg\":\"hello\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        string folder = Directory.CreateTempSubdirectory("nb-plugin-").FullName;
        try
        {
            string script = Path.Combine(folder, "main.py");
            await File.WriteAllTextAsync(script, "def run(input):\n    return True\n", Ct);
            using SmaPowerShell save = Command("Set-NBPlugin", connection);
            save.AddParameter("Id", "6f1c").AddParameter("Name", "my_plugin").AddParameter("FilePath", new[] { script }).AddParameter("ParentPath", "/My Plugins").AddParameter("Confirm", false);
            using SmaPowerShell start = Command("Start-NBPlugin", connection);
            start.AddParameter("Input", "hello").AddParameter("Wait").AddParameter("PollIntervalSec", 1).AddParameter("Confirm", false);
            using SmaPowerShell log = Command("Get-NBPluginLog", connection);

            PSObject[] plugin = await InvokeAsync(save);
            PSObject[] run = await InvokeAsync(start, [.. plugin.Select(p => p.BaseObject)]);
            PSObject[] entries = await InvokeAsync(log, [.. run]);

            Assert.False(start.HadErrors, string.Join("; ", start.Streams.Error));
            Assert.Equal("{\"parentPath\":\"/My Plugins\",\"pluginInfo\":{\"id\":\"6f1c\",\"name\":\"my_plugin\",\"files\":[{\"name\":\"main.py\",\"content\":\"def run(input):\\n    return True\\n\"}]}}", server.Body("POST", "/V1/CMDB/Plugin"));
            PSObject result = Assert.Single(run);
            Assert.Equal(("8565", NetBrainPluginRunStatus.CompletedNormally), ((string)result.Properties["ExecutionId"].Value, (NetBrainPluginRunStatus)result.Properties["Status"].Value));
            Assert.Equal("{\"path\":\"My Plugins/my_plugin?domainId=d1\",\"input\":\"hello\"}", server.Body("POST", "/V1/CMDB/Plugin/Run"));
            Assert.Equal("hello", ((NetBrainPluginLogEntry)Assert.Single(entries).BaseObject).Message);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task A_schedule_with_a_missing_frequency_part_or_an_unresolvable_time_zone_is_an_error_with_nothing_sent()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell weekly = Command("Set-NBPluginSchedule", connection);
        weekly.AddParameter("Name", "Health").AddParameter("PluginPath", new[] { "My Plugins/p?domainId=d1" }).AddParameter("TimeZone", "UTC")
            .AddParameter("StartDate", new DateTime(2026, 1, 1)).AddParameter("Frequency", "Weekly").AddParameter("At", new[] { "08:00" }).AddParameter("Confirm", false);
        using SmaPowerShell zone = Command("Set-NBPluginSchedule", connection);
        zone.AddParameter("Name", "Health").AddParameter("PluginPath", new[] { "My Plugins/p?domainId=d1" }).AddParameter("TimeZone", "No Such Standard Time")
            .AddParameter("StartDate", new DateTime(2026, 1, 1)).AddParameter("Frequency", "Daily").AddParameter("At", new[] { "08:00" }).AddParameter("Confirm", false);

        await InvokeAsync(weekly);
        await InvokeAsync(zone);

        Assert.Contains("-DayOfWeek", Assert.Single(weekly.Streams.Error).Exception.Message, StringComparison.Ordinal);
        Assert.Equal("BadSchedule", Assert.Single(zone.Streams.Error).FullyQualifiedErrorId.Split(',')[0]);
        Assert.Empty(server.Calls("POST", "/V1/CMDB/SchedulePlugin"));
    }
}
