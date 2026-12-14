// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using Community.NetBrain.ChangeManagement;
using Community.NetBrain.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class ChangeManagementTests
{
    private const string Schedule = "/V1/CM/Tasks/ScheduleTask";
    private const string HeadingSchedule = "/V1/CMDB/CM/Tasks/ScheduledTask";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static (HttpStatusCode, string) NotServed(FakeNetBrain.Recorded _) => (HttpStatusCode.NotFound, "<html>Not Found</html>");

    [Fact]
    public async Task A_ticket_is_bound_and_its_state_passed_on_answering_the_runbook_s_URL_whichever_success_code()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CM/Binding", _ => (HttpStatusCode.OK, "{\"statusCode\":0,\"statusDescription\":\"Success.\",\"runbookUrl\":\"\"}"));
        fake.On("POST", "/V1/CM/Approval/State", _ => FakeNetBrain.Ok("\"runbookUrl\":\"http://nb.example/map.html?t=1&rba=r-1\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainChangeManagementClient cm = (await client.GetServiceAsync(Ct)).ChangeManagement;
        NetBrainChangeTicket ticket = new()
        {
            RunbookId = "r-1",
            TicketId = "00008",
            Vendor = "serviceNow",
            TicketUrl = new Uri("https://dev.service-now.com/nav_to.do?uri=%2Fincident.do"),
        };

        Uri? bound = await cm.BindTicketAsync(ticket, Ct);
        Uri? approved = await cm.SetApprovalStateAsync(ticket, NetBrainChangeApprovalState.Approved, Ct);

        Assert.Null(bound);
        Assert.Equal("http://nb.example/map.html?t=1&rba=r-1", approved?.OriginalString);
        Assert.Equal("{\"runbookId\":\"r-1\",\"ticketId\":\"00008\",\"vendor\":\"serviceNow\",\"ticketUrl\":\"https://dev.service-now.com/nav_to.do?uri=%2Fincident.do\"}",
            fake.Calls("POST", "/V1/CM/Binding").Single().Body);
        Assert.EndsWith(",\"state\":2}", fake.Calls("POST", "/V1/CM/Approval/State").Single().Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_runbook_is_scheduled_on_the_examples_path_in_UTC_to_the_millisecond()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Schedule, _ => FakeNetBrain.Ok("\"scheduled_task_id\":\"st-1\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        DateTimeOffset start = new(2027, 1, 17, 15, 6, 0, TimeSpan.FromHours(-5));

        string? id = await (await client.GetServiceAsync(Ct)).ChangeManagement.ScheduleAsync(NetBrainChangeRunbookKey.ByRunbook("r-1"), start, start.AddHours(1), Ct);

        Assert.Equal("st-1", id);
        Assert.Equal("{\"Runbook_id\":\"r-1\",\"execution_time\":\"2027-01-17T20:06:00.000Z\",\"do_not_execute_after\":\"2027-01-17T21:06:00.000Z\"}",
            fake.Calls("POST", Schedule).Single().Body);
        Assert.Empty(fake.Calls("POST", HeadingSchedule));
    }

    [Fact]
    public async Task A_404_on_the_examples_path_reads_the_schedule_once_more_on_the_headings_path_and_logs_it()
    {
        FakeLogCollector collector = new();
        using ILoggerFactory logging = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(new FakeLoggerProvider(collector)));
        using FakeNetBrain fake = new();
        fake.On("GET", Schedule, NotServed);
        fake.On("GET", HeadingSchedule, _ => FakeNetBrain.Ok("""
            "runbook_id":"r-1","scheduled_task_id":"st-1","scheduler":"admin","scheduled_task_status":"pending","execution_time":"2020/01/15","do_not_execute_after":"2020/01/16","status":"pending"
            """));
        await using NetBrainClient client = fake.Builder(logging).WithServiceVersion(NetBrainServiceVersion.R11).Build();

        NetBrainChangeSchedule schedule = await (await client.GetServiceAsync(Ct)).ChangeManagement.GetScheduleAsync(NetBrainChangeRunbookKey.ByRunbook("r-1"), Ct);

        Assert.Equal(("st-1", "admin", "pending"), (schedule.ScheduledTaskId, schedule.Scheduler, schedule.ScheduledTaskStatus));
        Assert.Equal((new DateTimeOffset(2020, 1, 15, 0, 0, 0, TimeSpan.Zero), new DateTimeOffset(2020, 1, 16, 0, 0, 0, TimeSpan.Zero)), (schedule.ExecutionTime, schedule.DoNotExecuteAfter));
        Assert.Equal(["r-1"], fake.Calls("GET", HeadingSchedule).Single().QueryValues("runbook_Id"));
        Assert.Contains(collector.GetSnapshot(), r => r.Id.Id == 1800);
        Assert.False(schedule.AdditionalProperties.ContainsKey("statusCode"));
    }

    [Fact]
    public async Task A_schedule_is_deleted_by_its_ticket_and_a_window_that_ends_before_it_starts_is_refused()
    {
        using FakeNetBrain fake = new();
        fake.On("DELETE", Schedule, _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainChangeManagementClient cm = (await client.GetServiceAsync(Ct)).ChangeManagement;

        await cm.DeleteScheduleAsync(NetBrainChangeRunbookKey.ByTicket("CHG0030015"), Ct);

        FakeNetBrain.Recorded call = fake.Calls("DELETE", Schedule).Single();
        Assert.Equal(["CHG0030015"], call.QueryValues("ticket_id"));
        Assert.Empty(call.QueryValues("runbook_Id"));
        DateTimeOffset now = DateTimeOffset.UtcNow;
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => cm.UpdateScheduleAsync(NetBrainChangeRunbookKey.ByRunbook("r-1"), now, now, Ct));
    }

    [Fact]
    public async Task A_Change_Management_task_is_created_with_its_nodes_scripts_as_strings_and_template_variables()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V3/CM", _ => FakeNetBrain.Ok("\"runbookId\":\"cc87\",\"runbookUrl\":\"http://nb.example/map.html?rba=cc87\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainR12ChangeManagementClient cm = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ChangeManagement;
        NetBrainChangeTaskDefinition task = new()
        {
            Name = "API_TEST_CHANGE_TASK",
            CreateIncident = true,
            ChangeNodes = [new() { Devices = ["ASA"], Configlet = "conf t\n shutdown", Rollback = "conf t\n no shutdown" }],
            SingleVariables = [new() { Name = "_TargetDevices", Values = ["US-R1"] }],
            TableVariables = [new() { TableName = "tableVar", Columns = [new() { Name = "col1", Type = NetBrainTemplateColumnType.WholeNumber, Values = ["2"] }] }],
        };

        NetBrainChangeTaskCreated created = await cm.CreateTaskAsync(task, Ct);

        Assert.Equal(("cc87", "http://nb.example/map.html?rba=cc87"), (created.RunbookId, created.RunbookUrl?.OriginalString));
        Assert.Equal("{\"name\":\"API_TEST_CHANGE_TASK\",\"createIncident\":true,\"defineChangeNodes\":[{\"configlet\":\"conf t\\n shutdown\",\"rollback\":\"conf t\\n no shutdown\",\"devices\":[\"ASA\"]}],"
            + "\"templateVars\":{\"singleVars\":[{\"name\":\"_TargetDevices\",\"values\":[\"US-R1\"]}],\"tableVars\":[{\"tableName\":\"tableVar\",\"columns\":[{\"name\":\"col1\",\"type\":\"int\",\"values\":[\"2\"]}]}]}}",
            fake.Calls("POST", "/V3/CM").Single().Body);
        await Assert.ThrowsAsync<ArgumentException>(() => cm.CreateTaskAsync(new() { Name = "empty", ChangeNodes = [new() { Configlet = "x" }] }, Ct));
    }

    [Fact]
    public async Task ExecuteAndWait_runs_the_task_with_its_time_to_live_and_answers_each_node_s_outcome_once_finished()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> states = new([0, 1, 3]);
        fake.On("POST", "/V3/CM/Execute", _ => FakeNetBrain.Ok("\"taskId\":\"ex-1\""));
        fake.On("GET", "/V3/CM/Status/ex-1", _ =>
        {
            // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
            time.Advance(TimeSpan.FromSeconds(10));
            return FakeNetBrain.Ok("\"taskStatus\":" + states.Dequeue() + ",\"executionStatus\":[{\"nodeName\":\"Execute\",\"status\":5,"
                + "\"executionSummary\":{\"executed\":1,\"changesSucceeded\":0,\"changesFailed\":1,\"rollbacksSucceeded\":0,\"rollbacksFailed\":0}}]");
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainR12ChangeManagementClient cm = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ChangeManagement;

        NetBrainChangeExecution execution = await cm.RunAndWaitAsync("r-1", TimeSpan.FromMinutes(5), cancellationToken: Ct);

        Assert.Equal(("ex-1", NetBrainChangeExecutionStatus.Finished), (execution.TaskId, execution.Status));
        NetBrainChangeNodeExecution node = Assert.Single(execution.Nodes);
        Assert.Equal(("Execute", NetBrainChangeNodeStatus.Executed, true, false, true), (node.NodeName, node.Status, node.Executed, node.ChangesSucceeded, node.ChangesFailed));
        Assert.Equal("{\"runbookId\":\"r-1\",\"ttl-in-minutes\":5}", fake.Calls("POST", "/V3/CM/Execute").Single().Body);
        Assert.Equal(3, fake.Calls("GET", "/V3/CM/Status/ex-1").Count);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => cm.StartAsync("r-1", TimeSpan.FromMinutes(1), Ct));
    }

    [Fact]
    public async Task A_task_is_read_and_deleted_by_its_runbook_id()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V3/CM/r-1", _ => FakeNetBrain.Ok("\"runbookId\":\"r-1\",\"runbookName\":\"API_TEST\",\"status\":0,\"creator\":\"admin\",\"approver\":\"Not Approved\",\"executor\":\"Not Executed\",\"taskId\":\"\""));
        fake.On("DELETE", "/V3/CM/r-1", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainR12ChangeManagementClient cm = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ChangeManagement;

        NetBrainChangeTask task = await cm.GetTaskAsync("r-1", Ct);
        await cm.DeleteTaskAsync("r-1", Ct);

        Assert.Equal(("API_TEST", "admin", "Not Approved", null), (task.RunbookName, task.Creator, task.Approver, task.TaskId));
        Assert.Single(fake.Calls("DELETE", "/V3/CM/r-1"));
    }

    [Fact]
    public async Task R12_and_later_answer_the_R12_client_and_earlier_families_the_core_one()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient v8 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        await using NetBrainClient r11 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        await using NetBrainClient r13 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        Assert.IsType<NetBrainChangeManagementClient>((await v8.GetServiceAsync(Ct)).ChangeManagement);
        Assert.IsType<NetBrainChangeManagementClient>((await r11.GetServiceAsync(Ct)).ChangeManagement);
        Assert.IsType<NetBrainR12ChangeManagementClient>((await r13.GetServiceAsync(Ct)).ChangeManagement);
    }

    [Fact]
    public async Task A_task_handle_makes_no_call_until_asked_and_then_names_its_runbook_to_each_call()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V3/CM/rb-1", _ => FakeNetBrain.Ok("\"runbookId\":\"rb-1\",\"runbookName\":\"Change\",\"status\":0"));
        fake.On("POST", "/V3/CM/Execute", _ => FakeNetBrain.Ok("\"taskId\":\"ex-1\""));
        fake.On("DELETE", "/V3/CM/rb-1", _ => FakeNetBrain.Ok());
        fake.On("POST", Schedule, _ => FakeNetBrain.Ok("\"scheduled_task_id\":\"st-1\""));
        fake.On("GET", Schedule, _ => FakeNetBrain.Ok("\"runbook_id\":\"rb-1\",\"execution_time\":\"2020-01-17T20:06:00Z\",\"do_not_execute_after\":\"\""));
        fake.On("DELETE", Schedule, _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainR12ChangeManagementClient cm = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ChangeManagement;
        int before = fake.Requests.Count;
        DateTimeOffset at = new(2020, 1, 17, 20, 6, 0, TimeSpan.Zero);

        NetBrainChangeTaskClient change = cm["rb-1"];

        Assert.Equal((before, "rb-1"), (fake.Requests.Count, change.ToString()));
        Assert.Throws<ArgumentException>(() => cm[""]);
        Assert.Equal("Change", (await change.GetAsync(Ct)).RunbookName);
        Assert.Equal("ex-1", await change.StartAsync(TimeSpan.FromHours(2), Ct));
        Assert.Equal("st-1", await change.ScheduleAsync(at, at.AddHours(1), Ct));
        NetBrainChangeSchedule schedule = await change.GetScheduleAsync(Ct);
        await change.DeleteScheduleAsync(Ct);
        await change.DeleteAsync(Ct);

        Assert.Equal("{\"runbookId\":\"rb-1\",\"ttl-in-minutes\":120}", fake.Calls("POST", "/V3/CM/Execute").Single().Body);
        Assert.StartsWith("{\"Runbook_id\":\"rb-1\",", fake.Calls("POST", Schedule).Single().Body, StringComparison.Ordinal);
        Assert.Equal(["rb-1"], fake.Calls("GET", Schedule).Single().QueryValues("runbook_Id"));
        Assert.Equal(["rb-1"], fake.Calls("DELETE", Schedule).Single().QueryValues("runbook_Id"));
        Assert.Single(fake.Calls("DELETE", "/V3/CM/rb-1"));
        Assert.Equal(at, schedule.ExecutionTime);
        Assert.Null(schedule.DoNotExecuteAfter);
    }

    [Fact]
    public async Task A_task_or_a_schedule_NetBrain_says_it_has_not_is_null_to_Find_and_an_error_to_Get()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", "/V3/CM/ghost", _ => FakeNetBrain.Refuse(791006, "Runbook does not exist."));
        fake.On("GET", Schedule, _ => FakeNetBrain.Refuse(791006, "Scheduled task does not exist."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainR12ChangeManagementClient cm = (await client.GetServiceAsync<NetBrainR12Service>(Ct)).ChangeManagement;

        Assert.Null(await cm["ghost"].FindAsync(Ct));
        Assert.Null(await cm["ghost"].FindScheduleAsync(Ct));
        Assert.Null(await cm.FindScheduleAsync(NetBrainChangeRunbookKey.ByTicket("CHG1"), Ct));
        NetBrainApiException refused = await Assert.ThrowsAsync<NetBrainApiException>(() => cm.GetTaskAsync("ghost", Ct));
        Assert.Equal(NetBrainApiErrorKind.NotFound, refused.Kind);
    }
}
