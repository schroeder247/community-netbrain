// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Text.Json;
using Community.NetBrain.ChangeManagement;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class ChangeManagementCommandTests
{
    [Fact]
    public async Task A_ticket_is_bound_and_approved_and_the_runbook_s_URL_written()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/CM/Binding", "\"runbookUrl\":\"http://nb.example/map.html?rba=r-1\"");
        server.Answer("POST", "/V1/CM/Approval/State", "\"runbookUrl\":\"\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell bind = Command("Connect-NBChangeTicket", connection);
        bind.AddParameter("RunbookId", "r-1").AddParameter("TicketId", "00008").AddParameter("Vendor", "serviceNow").AddParameter("TicketName", "CHG0030015");
        using SmaPowerShell approve = Command("Set-NBChangeApproval", connection);
        approve.AddParameter("RunbookId", "r-1").AddParameter("TicketId", "00008").AddParameter("Vendor", "serviceNow").AddParameter("State", "Approved");

        PSObject[] url = await InvokeAsync(bind);
        PSObject[] none = await InvokeAsync(approve);

        Assert.Equal("http://nb.example/map.html?rba=r-1", ((Uri)Assert.Single(url).BaseObject).OriginalString);
        Assert.Empty(none);
        Assert.Equal(2, JsonElement.Parse(server.Body("POST", "/V1/CM/Approval/State")).GetProperty("state").GetInt32());
    }

    [Fact]
    public async Task A_schedule_is_made_by_ticket_in_UTC_and_its_id_written()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/CM/Tasks/ScheduleTask", "\"scheduled_task_id\":\"st-1\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("New-NBChangeSchedule", await ConnectAsync(client));
        DateTime start = new(2027, 1, 17, 20, 6, 0, DateTimeKind.Utc);
        shell.AddParameter("TicketId", "CHG0030015").AddParameter("ExecutionTime", start).AddParameter("DoNotExecuteAfter", start.AddHours(1));

        PSObject[] output = await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("st-1", Assert.Single(output).BaseObject);
        Assert.Equal("{\"ticket_id\":\"CHG0030015\",\"execution_time\":\"2027-01-17T20:06:00.000Z\",\"do_not_execute_after\":\"2027-01-17T21:06:00.000Z\"}",
            server.Body("POST", "/V1/CM/Tasks/ScheduleTask"));
    }

    [Fact]
    public async Task A_task_is_created_on_R13_with_its_variables_and_refused_before_R12_with_nothing_sent()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V3/CM", "\"runbookId\":\"cc87\",\"runbookUrl\":\"http://nb.example/map.html?rba=cc87\"");
        await using NetBrainClient r13 = Client(server, NetBrainServiceVersion.R13);
        await using NetBrainClient r11 = Client(server, NetBrainServiceVersion.R11);
        using SmaPowerShell create = Command("New-NBChangeTask", await ConnectAsync(r13));
        create.AddParameter("Name", "shut-e0").AddParameter("Device", new[] { "ASA" }).AddParameter("Configlet", "conf t")
            .AddParameter("Variable", new Hashtable { ["vlans"] = new[] { "10", "20" } });
        using SmaPowerShell tooOld = Command("New-NBChangeTask", await ConnectAsync(r11));
        tooOld.AddParameter("Name", "x").AddParameter("Device", new[] { "ASA" });

        PSObject[] output = await InvokeAsync(create);
        await InvokeAsync(tooOld);

        Assert.Equal("cc87", ((NetBrainChangeTaskCreated)Assert.Single(output).BaseObject).RunbookId);
        JsonElement body = JsonElement.Parse(server.Body("POST", "/V3/CM"));
        Assert.Equal(["10", "20"], body.GetProperty("templateVars").GetProperty("singleVars")[0].GetProperty("values").EnumerateArray().Select(v => v.GetString()));
        Assert.IsType<NetBrainVersionException>(Assert.Single(tooOld.Streams.Error).Exception);
        Assert.Single(server.Calls("POST", "/V3/CM"));
    }

    [Fact]
    public async Task Starting_a_task_writes_its_execution_id_and_the_execution_is_read_through_the_pipeline()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V3/CM/Execute", "\"taskId\":\"ex-1\"");
        server.Answer("GET", "/V3/CM/Status/ex-1", "\"taskStatus\":3,\"executionStatus\":[{\"nodeName\":\"Execute\",\"status\":5,\"executionSummary\":{\"executed\":1,\"changesFailed\":0}}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell start = Command("Start-NBChangeTask", connection);
        start.AddParameter("RunbookId", "r-1").AddParameter("TimeToLiveMinutes", 30).AddParameter("Confirm", false);
        using SmaPowerShell read = Command("Get-NBChangeTaskExecution", connection);

        PSObject[] id = await InvokeAsync(start);
        PSObject[] execution = await InvokeAsync(read, [.. id.Select(o => o.BaseObject)]);

        Assert.Equal("ex-1", Assert.Single(id).BaseObject);
        Assert.Equal(30, JsonElement.Parse(server.Body("POST", "/V3/CM/Execute")).GetProperty("ttl-in-minutes").GetInt32());
        NetBrainChangeExecution state = (NetBrainChangeExecution)Assert.Single(execution).BaseObject;
        Assert.Equal((NetBrainChangeExecutionStatus.Finished, false), (state.Status, Assert.Single(state.Nodes).ChangesFailed));
    }

    [Theory]
    [InlineData("2h", 120)]
    [InlineData("90", 90)]
    [InlineData("01:30:00", 90)]
    public async Task A_time_to_live_is_a_duration_and_a_bare_number_is_minutes(string ttl, int minutes)
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V3/CM/Execute", "\"taskId\":\"ex-1\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        using SmaPowerShell start = Command("Start-NBChangeTask", await ConnectAsync(client));
        start.AddParameter("RunbookId", "r-1").AddParameter("TimeToLive", ttl).AddParameter("Confirm", false);

        await InvokeAsync(start);

        Assert.False(start.HadErrors, string.Join("; ", start.Streams.Error));
        Assert.Equal(minutes, JsonElement.Parse(server.Body("POST", "/V3/CM/Execute")).GetProperty("ttl-in-minutes").GetInt32());
    }

    [Fact]
    public async Task A_time_to_live_of_a_minute_or_less_is_refused_before_anything_is_sent()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        using SmaPowerShell start = Command("Start-NBChangeTask", await ConnectAsync(client));
        start.AddParameter("RunbookId", "r-1").AddParameter("TimeToLive", "45s").AddParameter("Confirm", false);

        await InvokeAsync(start);

        Assert.Equal("TimeToLiveTooShort,Community.NetBrain.PowerShell.Commands.StartNBChangeTaskCommand", Assert.Single(start.Streams.Error).FullyQualifiedErrorId);
        Assert.Empty(server.Calls("POST", "/V3/CM/Execute"));
    }

    [Fact]
    public async Task Deleting_a_schedule_or_a_task_asks_for_confirmation_at_high_impact()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Remove-NBChangeSchedule", await ConnectAsync(client));
        shell.AddParameter("RunbookId", "r-1").AddParameter("WhatIf");

        await InvokeAsync(shell);

        Assert.Empty(server.Requests);
        Assert.All(new[] { typeof(Commands.RemoveNBChangeScheduleCommand), typeof(Commands.RemoveNBChangeTaskCommand), typeof(Commands.StartNBChangeTaskCommand) },
            t => Assert.Equal(ConfirmImpact.High, ((CmdletAttribute)Attribute.GetCustomAttribute(t, typeof(CmdletAttribute))!).ConfirmImpact));
    }
}
