// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.AssessmentLibrary;
using Community.NetBrain.DownloadLibraries;
using Community.NetBrain.Plugins;
using Community.NetBrain.Services;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class R13AreasTests
{
    private const string Libraries = "/V1/NBDownload/Libraries";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<NetBrainR13Service> R13Async(NetBrainClient client) => await client.GetServiceAsync<NetBrainR13Service>(Ct);

    [Fact]
    public async Task A_library_is_found_by_name_installed_and_waited_for_until_idle_then_its_tasks_read()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> activity = new([1, 1, 0]);
        fake.On("GET", Libraries, _ => FakeNetBrain.Ok("\"libraries\":[{\"id\":\"5f1c\",\"name\":\"Cisco Assessment Library\",\"version\":\"13.0\",\"publishTime\":\"2026-09-30T08:00:00\"}]"));
        fake.On("POST", Libraries + "/5f1c/Install", _ => FakeNetBrain.Ok("\"libraryId\":\"5f1c\",\"taskIds\":[\"6a01\"]"));
        fake.On("GET", Libraries + "/5f1c/Status", _ =>
        {
            // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"libraryId\":\"5f1c\",\"activity\":" + activity.Dequeue());
        });
        fake.On("GET", Libraries + "/5f1c/Tasks", _ => FakeNetBrain.Ok("\"tasks\":[{\"id\":\"6a01\",\"name\":\"Golden Config Baseline\",\"folder\":\"IOS\",\"status\":2,\"deleted\":false,\"prerequisites\":[\"IOS/Common Variables\"]}]"));
        fake.On("POST", Libraries + "/5f1c/Uninstall", _ => FakeNetBrain.Ok("\"taskIds\":[\"6a01\"],\"ignoredTaskIds\":[\"6a02\"]"));
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainDownloadLibrariesClient libraries = (await R13Async(client)).DownloadLibraries;

        NetBrainDownloadLibrary library = Assert.Single(await libraries.GetLibrariesAsync("Cisco Assessment Library", Ct));
        IReadOnlyList<string> started = await libraries.InstallAsync(library.Id!, ["6a01", "6a01"], Ct);
        IReadOnlyList<NetBrainDownloadTask> tasks = await libraries.WaitAsync(library.Id!, cancellationToken: Ct);
        NetBrainDownloadUninstall uninstall = await libraries.UninstallAsync(library.Id!, cancellationToken: Ct);

        Assert.Equal(new DateTime(2026, 9, 30, 8, 0, 0), library.PublishTime);
        Assert.Equal("Cisco Assessment Library", fake.Calls("GET", Libraries).Single().QueryValues("name").Single());
        Assert.Equal(["6a01"], started);
        Assert.Equal("{\"taskIds\":[\"6a01\"]}", fake.Calls("POST", Libraries + "/5f1c/Install").Single().Body);
        Assert.Equal(3, fake.Calls("GET", Libraries + "/5f1c/Status").Count);
        NetBrainDownloadTask task = Assert.Single(tasks);
        Assert.Equal((NetBrainDownloadTaskStatus.Installed, "IOS/Common Variables"), (task.Status!.Value, task.Prerequisites.Single()));
        Assert.Equal("{}", fake.Calls("POST", Libraries + "/5f1c/Uninstall").Single().Body);
        Assert.Equal(["6a02"], uninstall.IgnoredTaskIds);
    }

    [Fact]
    public async Task Assessment_assets_are_listed_with_repeated_filters_generated_with_options_and_waited_for_through_the_first_791006s()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        int polls = 0;
        fake.On("GET", "/V1/GES/Assessment-Library/Assets", _ => FakeNetBrain.Ok("\"assets\":[{\"id\":\"af1\",\"name\":\"NTP\",\"type\":\"AF\",\"libraryVersion\":\"2.0\",\"localVersion\":\"1.0\",\"status\":\"ToBeUpdated\","
            + "\"relevantDeviceScope\":{\"type\":\"AllNetwork\"},\"relevantDeviceCount\":12,\"children\":[{\"id\":\"ar1\",\"type\":\"AR\",\"parentId\":\"af1\",\"relevantDeviceScope\":{\"id\":\"fd1\",\"type\":\"FeatureDefinition\"}}]}]"));
        fake.On("POST", "/V1/GES/Assessment-Library/Generate", _ => FakeNetBrain.Ok("\"taskId\":\"1f9e\""));
        fake.On("GET", "/V1/GES/Assessment-Library/Tasks/1f9e/Status", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(10));
            polls++;
            return polls == 1 ? FakeNetBrain.Refuse(791006, "Task 1f9e does not exist.") : FakeNetBrain.Ok("\"taskId\":\"1f9e\",\"status\":\"" + (polls == 2 ? "Running" : "CompletedWithWarning") + "\"");
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainAssessmentLibraryClient library = (await R13Async(client)).AssessmentLibrary;

        NetBrainAssessmentAsset af = Assert.Single(await library.GetAssetsAsync(new() { LibraryVersions = ["1.0", "2.0"] }, Ct));
        string taskId = await library.GenerateAsync(new() { Selection = new() { AfIds = ["af1"] }, RunMemberIntent = false, ImportAIInsight = true }, Ct);
        NetBrainAssessmentTask ended = await library.WaitAsync(taskId, cancellationToken: Ct);

        Assert.Equal(("NTP", "ToBeUpdated", 12, "AllNetwork", "FeatureDefinition"), (af.Name, af.Status, af.RelevantDeviceCount!.Value, af.RelevantDeviceScope!.Type, af.Children.Single().RelevantDeviceScope!.Type));
        Assert.Equal(["1.0", "2.0"], fake.Calls("GET", "/V1/GES/Assessment-Library/Assets").Single().QueryValues("libraryVersions"));
        Assert.Equal("{\"afIds\":[\"af1\"],\"runMemberIntent\":false,\"importAIInsight\":true}", fake.Calls("POST", "/V1/GES/Assessment-Library/Generate").Single().Body);
        Assert.Equal(("CompletedWithWarning", true), (ended.Status, ended.IsEnded));
        Assert.Equal(3, polls);
    }

    [Fact]
    public async Task Uninstalling_assessment_assets_needs_one_kind_of_version_or_an_AF_and_sends_nothing_otherwise()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/GES/Assessment-Library/Uninstall", _ => FakeNetBrain.Ok("\"taskId\":\"5e4d\""));
        fake.On("POST", "/V1/GES/Assessment-Library/Analyze", _ => FakeNetBrain.Refuse(794001, "An Analyze task is already running."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainAssessmentLibraryClient library = (await R13Async(client)).AssessmentLibrary;

        string taskId = await library.UninstallAsync(new() { LocalVersions = ["1.0"], AfIds = ["af1"] }, Ct);
        await Assert.ThrowsAsync<ArgumentException>(() => library.UninstallAsync(new(), Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => library.UninstallAsync(new() { LocalVersions = ["1.0"], LibraryVersions = ["2.0"] }, Ct));
        NetBrainApiException running = await Assert.ThrowsAsync<NetBrainApiException>(() => library.AnalyzeAsync(cancellationToken: Ct));

        Assert.Equal("5e4d", taskId);
        Assert.Equal("{\"afIds\":[\"af1\"],\"localVersions\":[\"1.0\"]}", fake.Calls("POST", "/V1/GES/Assessment-Library/Uninstall").Single().Body);
        Assert.Equal(794001, running.StatusCode);
        Assert.Equal("{}", fake.Calls("POST", "/V1/GES/Assessment-Library/Analyze").Single().Body);
    }

    [Fact]
    public async Task A_plugin_is_saved_with_its_files_run_once_and_waited_for_and_its_log_read()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> states = new([-1, 3, 5]);
        string plugin = "\"plugin\":{\"id\":\"6f1c\",\"name\":\"my_plugin\",\"path\":\"My Plugins/APIPlugins/my_plugin?domainId=d1\",\"description\":{\"content\":\"by API\"},"
            + "\"input\":{\"enabled\":true,\"sample\":\"x\"},\"files\":[{\"name\":\"main.py\",\"content\":\"def run(input): return True\"}],\"author\":\"admin\",\"createInfo\":{}}";
        fake.On("POST", "/V1/CMDB/Plugin", _ => FakeNetBrain.Ok(plugin));
        fake.On("GET", "/V1/CMDB/Plugin", _ => FakeNetBrain.Ok(plugin));
        fake.On("POST", "/V1/CMDB/Plugin/Run", _ => FakeNetBrain.Ok("\"executionId\":\"8565\",\"status\":0"));
        fake.On("GET", "/V1/CMDB/Plugin/Status/8565", _ =>
        {
            time.Advance(TimeSpan.FromSeconds(3));
            return FakeNetBrain.Ok("\"executionId\":\"8565\",\"status\":" + states.Dequeue());
        });
        fake.On("GET", "/V1/CMDB/Plugin/Log/8565", _ => FakeNetBrain.Ok("\"logs\":[{\"execId\":\"8565\",\"id\":\"l1\",\"level\":3,\"msg\":\"boom\",\"time\":\"2026-11-27T16:03:21.846Z\",\"errorDetails\":\"Traceback\"}]"));
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainPluginsClient plugins = (await R13Async(client)).Plugins;

        NetBrainPlugin saved = await plugins.SetPluginAsync(new("6f1c", "my_plugin")
        {
            ParentPath = "/My Plugins/APIPlugins",
            Description = "by API",
            InputEnabled = true,
            InputSample = "x",
            Files = [new("main.py", "def run(input): return True")]
        }, Ct);
        NetBrainPlugin read = await plugins.GetPluginByPathAsync(saved.Path!, Ct);
        (string executionId, NetBrainPluginRunStatus status) = await plugins.RunAndWaitAsync(read.Path!, "hello", cancellationToken: Ct);
        NetBrainPluginLogEntry entry = Assert.Single(await plugins.GetRunLogAsync(executionId, Ct));

        Assert.Equal("{\"parentPath\":\"/My Plugins/APIPlugins\",\"pluginInfo\":{\"id\":\"6f1c\",\"name\":\"my_plugin\",\"description\":{\"content\":\"by API\"},\"input\":{\"enabled\":true,\"sample\":\"x\"},"
            + "\"files\":[{\"name\":\"main.py\",\"content\":\"def run(input): return True\"}]}}", fake.Calls("POST", "/V1/CMDB/Plugin").Single().Body);
        Assert.Equal(("My Plugins/APIPlugins/my_plugin?domainId=d1", "by API", true, "admin"), (saved.Path, saved.Description, saved.InputEnabled!.Value, saved.Author));
        Assert.Equal("My Plugins/APIPlugins/my_plugin?domainId=d1", fake.Calls("GET", "/V1/CMDB/Plugin").Single().QueryValues("path").Single());
        Assert.Equal("{\"path\":\"My Plugins/APIPlugins/my_plugin?domainId=d1\",\"input\":\"hello\"}", fake.Calls("POST", "/V1/CMDB/Plugin/Run").Single().Body);
        Assert.Equal(("8565", NetBrainPluginRunStatus.CompletedWithError), (executionId, status));
        Assert.Equal((NetBrainPluginLogLevel.Error, "boom", "Traceback"), (entry.Level!.Value, entry.Message, entry.ErrorDetails));
        await Assert.ThrowsAsync<ArgumentException>(() => plugins.SetPluginAsync(new("x", "y") { Files = [new("a.py", "")] }, Ct));
    }

    [Fact]
    public async Task A_scheduled_task_is_written_with_type_and_its_one_member_and_read_back_typed()
    {
        using FakeNetBrain fake = new();
        string saved = "\"schedulePlugin\":{\"id\":\"43c5\",\"name\":\"Daily Health Check\",\"enabled\":true,\"schedule\":{\"startDate\":\"2026-10-20\",\"timeZone\":\"Eastern Standard Time\","
            + "\"start\":\"2026-10-20T04:00:00Z\",\"enableEnd\":false,\"frequency\":{\"type\":4,\"byWeek\":{\"interval\":1,\"day\":[1,3,5],\"timeRange\":[{\"startTime\":28800}]}}},"
            + "\"pluginGroup\":{\"isParallel\":false,\"plugins\":[{\"path\":\"My Plugins/my_plugin?domainId=d1\",\"input\":\"\",\"enabled\":true}]},\"lastExecId\":\"e1\"}";
        fake.On("POST", "/V1/CMDB/SchedulePlugin", _ => FakeNetBrain.Ok(saved));
        fake.On("GET", "/V1/CMDB/SchedulePlugin", _ => FakeNetBrain.Ok(saved));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainPluginsClient plugins = (await R13Async(client)).Plugins;
        NetBrainPluginSchedule schedule = new()
        {
            StartDate = "2026-10-20",
            TimeZone = "Eastern Standard Time",
            Start = new DateTimeOffset(2026, 10, 20, 4, 0, 0, TimeSpan.Zero),
            EnableEnd = false,
            Frequency = NetBrainPluginFrequency.Weekly(1, [DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday], TimeSpan.FromHours(8)),
        };

        await plugins.SetScheduleTaskAsync(new() { Id = "43c5", Name = "Daily Health Check", Schedule = schedule, PluginGroup = new() { Plugins = [new("My Plugins/my_plugin?domainId=d1") { Enabled = true }] } }, Ct);
        NetBrainSchedulePluginTask read = await plugins.GetScheduleTaskAsync("43c5", Ct);

        JsonElement body = JsonElement.Parse(fake.Calls("POST", "/V1/CMDB/SchedulePlugin").Single().Body);
        Assert.Equal("{\"type\":4,\"byWeek\":{\"interval\":1,\"day\":[1,3,5],\"timeRange\":[{\"startTime\":28800}]}}", body.GetProperty("schedule").GetProperty("frequency").GetRawText());
        Assert.True(body.GetProperty("enabled").GetBoolean());
        Assert.False(body.TryGetProperty("lastExecId", out _));
        Assert.Equal(("e1", NetBrainPluginFrequencyType.Weekly, TimeSpan.FromHours(8)), (read.LastExecId, read.Schedule!.Frequency!.Type, read.Schedule.Frequency.TimeRanges.Single().Start));
        Assert.Equal([DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday], read.Schedule.Frequency.WeekDays);
        Assert.Equal("{\"type\":5,\"byMonth\":{\"month\":[1,4,7,10],\"day\":15,\"timeRange\":[{\"startTime\":28800}]}}",
            JsonSerializer.Serialize(NetBrainPluginFrequency.Monthly([1, 4, 7, 10], 15, TimeSpan.FromHours(8)), typeof(NetBrainPluginFrequency), Http.PluginsJsonContext.Default));
    }

    [Fact]
    public void A_schedule_built_from_local_dates_starts_at_the_time_zone_s_midnight_in_UTC()
    {
        // The tests run with invariant globalization, where neither kind of id is turned into the other: Linux and macOS resolve
        // only the IANA id, Windows only its own. The overload that takes the zone works anywhere.
        TimeZoneInfo newYork = TimeZoneInfo.TryFindSystemTimeZoneById("America/New_York", out TimeZoneInfo? iana) ? iana
            : TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        NetBrainPluginSchedule schedule = NetBrainPluginSchedule.Starting(new DateOnly(2026, 1, 1), newYork, "Eastern Standard Time", NetBrainPluginFrequency.Daily(1, TimeSpan.FromHours(8)), new DateOnly(2026, 7, 1));

        Assert.Equal(("2026-01-01", "Eastern Standard Time", "2026-07-01", true), (schedule.StartDate, schedule.TimeZone, schedule.EndDate, schedule.EnableEnd!.Value));
        Assert.Equal(new DateTimeOffset(2026, 1, 1, 5, 0, 0, TimeSpan.Zero), schedule.Start);
        Assert.Equal(new DateTimeOffset(2026, 7, 1, 4, 0, 0, TimeSpan.Zero), schedule.End);
        Assert.Throws<ArgumentOutOfRangeException>(() => NetBrainPluginFrequency.Daily(0, TimeSpan.FromHours(8)));
    }

    [Fact]
    public async Task A_scheduled_plugin_task_without_its_own_id_is_refused_so_a_task_NetBrain_saves_anyway_can_be_found()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainPluginsClient plugins = (await R13Async(client)).Plugins;

        await Assert.ThrowsAnyAsync<ArgumentException>(async () => await plugins.SetScheduleTaskAsync(new() { Name = "Daily Health Check" }, Ct));

        Assert.Empty(fake.Calls("POST", "/V1/CMDB/SchedulePlugin"));
    }
}
