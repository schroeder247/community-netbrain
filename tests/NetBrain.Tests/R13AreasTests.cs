// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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
        int before = fake.Requests.Count;
        NetBrainDownloadLibraryClient handle = libraries[library.Id!];
        Assert.Equal((before, "5f1c"), (fake.Requests.Count, handle.ToString()));
        IReadOnlyList<string> started = await handle.InstallAsync(["6a01", "6a01"], Ct);
        IReadOnlyList<NetBrainDownloadTask> tasks = await handle.WaitAsync(cancellationToken: Ct);
        NetBrainDownloadUninstallResult uninstall = await handle.UninstallAsync(cancellationToken: Ct);

        Assert.Equal(new DateTimeOffset(2026, 9, 30, 8, 0, 0, TimeSpan.Zero), library.PublishTime);
        Assert.Throws<ArgumentException>(() => libraries[" "]);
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

        Assert.Equal(("NTP", NetBrainAssessmentAssetType.AssessmentFeature, NetBrainAssessmentAssetStatus.ToBeUpdated, 12), (af.Name, af.Type, af.Status, af.RelevantDeviceCount!.Value));
        Assert.Equal((NetBrainAssessmentScopeType.AllNetwork, NetBrainAssessmentScopeType.FeatureDefinition), (af.RelevantDeviceScope!.Type, af.Children.Single().RelevantDeviceScope!.Type));
        Assert.Equal(["1.0", "2.0"], fake.Calls("GET", "/V1/GES/Assessment-Library/Assets").Single().QueryValues("libraryVersions"));
        Assert.Equal("{\"afIds\":[\"af1\"],\"runMemberIntent\":false,\"importAIInsight\":true}", fake.Calls("POST", "/V1/GES/Assessment-Library/Generate").Single().Body);
        Assert.Equal((NetBrainAssessmentTaskStatus.CompletedWithWarning, true), (ended.Status, ended.IsCompleted));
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

        NetBrainPlugin saved = await plugins.SetPluginAsync(new()
        {
            Id = "6f1c",
            Name = "my_plugin",
            ParentPath = "/My Plugins/APIPlugins",
            Description = "by API",
            InputEnabled = true,
            InputSample = "x",
            Files = [new() { Name = "main.py", Content = "def run(input): return True" }],
        }, Ct);
        NetBrainPluginClient handle = plugins[saved.Path!];
        NetBrainPlugin read = await handle.GetAsync(Ct);
        (string executionId, NetBrainPluginRunStatus status) = await handle.RunAndWaitAsync("hello", cancellationToken: Ct);
        NetBrainPluginLogEntry entry = Assert.Single(await plugins.GetRunLogAsync(executionId, Ct));

        Assert.Equal("{\"parentPath\":\"/My Plugins/APIPlugins\",\"pluginInfo\":{\"id\":\"6f1c\",\"name\":\"my_plugin\",\"description\":{\"content\":\"by API\"},\"input\":{\"enabled\":true,\"sample\":\"x\"},"
            + "\"files\":[{\"name\":\"main.py\",\"content\":\"def run(input): return True\"}]}}", fake.Calls("POST", "/V1/CMDB/Plugin").Single().Body);
        Assert.Equal(("My Plugins/APIPlugins/my_plugin?domainId=d1", "by API", true, "admin"), (saved.Path, saved.Description, saved.InputEnabled!.Value, saved.Author));
        Assert.Equal("My Plugins/APIPlugins/my_plugin?domainId=d1", fake.Calls("GET", "/V1/CMDB/Plugin").Single().QueryValues("path").Single());
        Assert.Equal("{\"path\":\"My Plugins/APIPlugins/my_plugin?domainId=d1\",\"input\":\"hello\"}", fake.Calls("POST", "/V1/CMDB/Plugin/Run").Single().Body);
        Assert.Equal(("8565", NetBrainPluginRunStatus.CompletedWithError), (executionId, status));
        Assert.Equal((NetBrainPluginLogLevel.Error, "boom", "Traceback"), (entry.Level!.Value, entry.Message, entry.ErrorDetails));
        await Assert.ThrowsAsync<ArgumentException>(() => plugins.SetPluginAsync(new() { Id = "x", Name = "y", Files = [new() { Name = "a.py" }] }, Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => plugins.SetPluginAsync(new() { Id = "x", Name = "y", ParentPath = "/My Plugins", Files = [new() { Content = "x" }] }, Ct));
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
            StartDate = new DateOnly(2026, 10, 20),
            TimeZone = "Eastern Standard Time",
            Start = new DateTimeOffset(2026, 10, 20, 4, 0, 0, TimeSpan.Zero),
            HasEndDate = false,
            Frequency = NetBrainPluginFrequency.Weekly(1, [DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday], new TimeOnly(8, 0)),
        };

        await plugins.SetScheduleTaskAsync(new()
        {
            Id = "43c5",
            Name = "Daily Health Check",
            Schedule = schedule,
            PluginGroup = new() { Plugins = [new() { Path = "My Plugins/my_plugin?domainId=d1", Enabled = true }] },
        }, Ct);
        NetBrainSchedulePluginTask read = await plugins.GetScheduleTaskAsync("43c5", Ct);

        JsonElement body = JsonElement.Parse(fake.Calls("POST", "/V1/CMDB/SchedulePlugin").Single().Body);
        Assert.Equal("{\"type\":4,\"byWeek\":{\"interval\":1,\"day\":[1,3,5],\"timeRange\":[{\"startTime\":28800}]}}", body.GetProperty("schedule").GetProperty("frequency").GetRawText());
        Assert.True(body.GetProperty("enabled").GetBoolean());
        Assert.Equal(("2026-10-20", "2026-10-20T04:00:00Z"), (body.GetProperty("schedule").GetProperty("startDate").GetString(), body.GetProperty("schedule").GetProperty("start").GetString()));
        Assert.False(body.GetProperty("schedule").TryGetProperty("endDate", out _) || body.GetProperty("schedule").TryGetProperty("end", out _));
        Assert.False(body.TryGetProperty("lastExecId", out _));
        Assert.Equal(("e1", NetBrainPluginFrequencyType.Weekly, new TimeOnly(8, 0)), (read.LastExecId, read.Schedule!.Frequency!.Type, read.Schedule.Frequency.TimeRanges.Single().Start));
        Assert.Equal([DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday], read.Schedule.Frequency.WeekDays);
        Assert.Equal("{\"type\":5,\"byMonth\":{\"month\":[1,4,7,10],\"day\":15,\"timeRange\":[{\"startTime\":28800}]}}",
            JsonSerializer.Serialize(NetBrainPluginFrequency.Monthly(15, [1, 4, 7, 10], new TimeOnly(8, 0)), typeof(NetBrainPluginFrequency), Http.PluginsJsonContext.Default));
    }

    [Fact]
    public void A_schedule_built_from_local_dates_starts_at_the_time_zone_s_midnight_in_UTC()
    {
        // The tests run with invariant globalization, where neither kind of id is turned into the other: Linux and macOS resolve
        // only the IANA id, Windows only its own. The overload that takes the zone works anywhere.
        TimeZoneInfo newYork = TimeZoneInfo.TryFindSystemTimeZoneById("America/New_York", out TimeZoneInfo? iana) ? iana
            : TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        NetBrainPluginSchedule schedule = NetBrainPluginSchedule.Starting(new DateOnly(2026, 1, 1), newYork, "Eastern Standard Time", NetBrainPluginFrequency.Daily(1, new TimeOnly(8, 0)), new DateOnly(2026, 7, 1));

        Assert.Equal((new DateOnly(2026, 1, 1), "Eastern Standard Time", new DateOnly(2026, 7, 1), true), (schedule.StartDate, schedule.TimeZone, schedule.EndDate, schedule.HasEndDate!.Value));
        Assert.Equal(new DateTimeOffset(2026, 1, 1, 5, 0, 0, TimeSpan.Zero), schedule.Start);
        Assert.Equal(new DateTimeOffset(2026, 7, 1, 4, 0, 0, TimeSpan.Zero), schedule.End);
        Assert.Throws<ArgumentOutOfRangeException>(() => NetBrainPluginFrequency.Daily(0, new TimeOnly(8, 0)));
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

    [Fact]
    public async Task A_plugin_or_a_scheduled_task_NetBrain_says_it_has_not_is_null_to_Find_and_an_error_to_Get()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/Plugin", _ => FakeNetBrain.Refuse(791006, "Plugin does not exist."));
        fake.On("GET", "/V1/CMDB/SchedulePlugin", _ => FakeNetBrain.Refuse(791006, "SchedulePlugin does not exist."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainPluginsClient plugins = (await R13Async(client)).Plugins;
        int before = fake.Requests.Count;

        NetBrainPluginClient ghost = plugins["My Plugins/ghost?domainId=d1"];

        Assert.Equal((before, "My Plugins/ghost?domainId=d1"), (fake.Requests.Count, ghost.ToString()));
        Assert.Throws<ArgumentException>(() => plugins[""]);
        Assert.Null(await ghost.FindAsync(Ct));
        Assert.Null(await plugins.FindPluginAsync("p-0", Ct));
        Assert.Null(await plugins.FindScheduleTaskAsync("st-0", Ct));
        NetBrainApiException refused = await Assert.ThrowsAsync<NetBrainApiException>(() => ghost.GetAsync(Ct));
        Assert.Equal(NetBrainApiErrorKind.NotFound, refused.Kind);
        Assert.Equal(["My Plugins/ghost?domainId=d1"], fake.Calls("GET", "/V1/CMDB/Plugin")[0].QueryValues("path"));
        Assert.Equal(["p-0"], fake.Calls("GET", "/V1/CMDB/Plugin")[1].QueryValues("id"));
    }

    [Fact]
    public async Task An_assessment_task_NetBrain_does_not_show_is_null_to_Find_and_an_unknown_state_is_kept()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/GES/Assessment-Library/Tasks/gone/Status", _ => FakeNetBrain.Refuse(791006, "Task gone does not exist."));
        fake.On("GET", "/V1/GES/Assessment-Library/Tasks/t-1/Status", _ => FakeNetBrain.Ok("\"taskId\":\"t-1\",\"status\":\"Paused\""));
        fake.On("GET", "/V1/GES/Assessment-Library/Tasks/t-2/Status", _ => FakeNetBrain.Ok("\"taskId\":\"t-2\",\"status\":\"\""));
        fake.On("GET", "/V1/GES/Assessment-Library/Assets", _ => FakeNetBrain.Ok("\"assets\":[{\"id\":\"af2\",\"type\":\"af\",\"status\":\"Retired\",\"relevantDeviceScope\":{}}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainAssessmentLibraryClient library = (await R13Async(client)).AssessmentLibrary;

        Assert.Null(await library.FindTaskAsync("gone", Ct));
        await Assert.ThrowsAsync<NetBrainApiException>(() => library.GetTaskAsync("gone", Ct));
        NetBrainAssessmentTask paused = await library.GetTaskAsync("t-1", Ct);
        NetBrainAssessmentTask none = await library.GetTaskAsync("t-2", Ct);
        NetBrainAssessmentAsset asset = Assert.Single(await library.GetAssetsAsync(cancellationToken: Ct));

        Assert.Equal(("Paused", true), (paused.Status.ToString(), paused.IsCompleted));
        Assert.Equal((default, false), (none.Status, none.IsCompleted));
        Assert.Equal((NetBrainAssessmentAssetType.AssessmentFeature, "af"), (asset.Type, asset.Type.ToString()));
        Assert.Equal(("Retired", default), (asset.Status.ToString(), asset.RelevantDeviceScope!.Type));
    }

    [Fact]
    public async Task A_plugin_schedule_s_days_and_moments_and_a_log_s_and_library_s_times_are_read_leniently()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V1/CMDB/SchedulePlugin", _ => FakeNetBrain.Ok("\"schedulePlugin\":{\"id\":\"st-1\",\"schedule\":{\"startDate\":\"2026-1-1\",\"timeZone\":\"Eastern Standard Time\","
            + "\"start\":\"2026-01-01T05:00:00Z\",\"enableEnd\":true,\"endDate\":\"\",\"end\":\"\"}}"));
        fake.On("GET", "/V1/CMDB/Plugin/Log/e-1", _ => FakeNetBrain.Ok("\"logs\":[{\"id\":\"l1\",\"level\":1,\"time\":\"2026-11-27T16:03:21.846Z\"},{\"id\":\"l2\",\"level\":9,\"time\":\"\"}]"));
        fake.On("GET", Libraries, _ => FakeNetBrain.Ok("\"libraries\":[{\"id\":\"l-1\",\"publishTime\":\"\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainR13Service r13 = await R13Async(client);

        NetBrainPluginSchedule schedule = (await r13.Plugins.GetScheduleTaskAsync("st-1", Ct)).Schedule!;
        IReadOnlyList<NetBrainPluginLogEntry> log = await r13.Plugins.GetRunLogAsync("e-1", Ct);
        NetBrainDownloadLibrary library = Assert.Single(await r13.DownloadLibraries.GetLibrariesAsync(cancellationToken: Ct));

        Assert.Equal((new DateOnly(2026, 1, 1), new DateTimeOffset(2026, 1, 1, 5, 0, 0, TimeSpan.Zero)), (schedule.StartDate, schedule.Start));
        Assert.Null(schedule.EndDate);
        Assert.Null(schedule.End);
        Assert.Equal(new DateTimeOffset(2026, 11, 27, 16, 3, 21, 846, TimeSpan.Zero), log[0].Time);
        Assert.Null(log[1].Time);
        Assert.Equal((NetBrainPluginLogLevel)9, log[1].Level);
        Assert.Null(library.PublishTime);
    }
}
