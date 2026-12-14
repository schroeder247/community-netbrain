// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using Community.NetBrain.Services;
using Community.NetBrain.TriggeredAutomation;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class TriggeredAutomationTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static JsonElement Data(string json = "{\"hostname\":\"US-BOS-R1\",\"status\":\"rebooted\"}")
    {
        using JsonDocument document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static async Task<NetBrainTriggeredAutomationClient> TafAsync(NetBrainClient client) =>
        (await client.GetServiceAsync<NetBrainR11Service>(Ct)).TriggeredAutomation;

    [Fact]
    public async Task An_event_is_triggered_with_option_singular_and_only_what_is_given_and_its_incident_s_relative_URLs_read()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/TAF/Auto", _ => FakeNetBrain.Ok("\"incidentId\":\"100033\",\"incidentUrl\":\"i.html?id=100033\",\"incidentPortalUrl\":\"i/100033\",\"taskId\":\"5c89\",\"priority\":\"P1\""));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainTafIncident incident = await (await TafAsync(client)).TriggerAsync(new()
        {
            SpecificData = Data(),
            Domain = new() { Scope = "Demo" },
            Source = "https://notapplicable.com",
            Category = "Event",
            AccessCode = "abc",
        }, Ct);

        Assert.Equal("{\"specificData\":{\"hostname\":\"US-BOS-R1\",\"status\":\"rebooted\"},\"option\":{\"scope\":\"Demo\",\"source\":\"https://notapplicable.com\",\"category\":\"Event\",\"accessCode\":\"abc\"}}",
            fake.Calls("POST", "/V1/TAF/Auto").Single().Body);
        Assert.Equal(("100033", "5c89", "i.html?id=100033", "i/100033"), (incident.IncidentId, incident.TaskId, incident.IncidentUrl?.OriginalString, incident.IncidentPortalUrl?.OriginalString));
        Assert.False(incident.IncidentUrl!.IsAbsoluteUri);
        Assert.Equal("P1", incident.AdditionalProperties["priority"].GetString());
    }

    [Fact]
    public async Task Full_results_are_read_with_repeat_runs_runbooks_and_the_AI_summary_leaving_out_tasks_already_read()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/TAF/ResultV2", _ => FakeNetBrain.Ok("\"tenantId\":\"t\",\"domainId\":\"d\",\"status\":2,\"startTime\":\"2026-06-04T12:00:00Z\",\"isAITriggered\":false,"
            + "\"currentTaskIds\":[\"5c89\"],\"NIResults\":[{\"id\":\"ni-1\",\"name\":\"Device Reboot\",\"isHomeNI\":true,\"currentTimes\":1,\"diagnosisType\":1,\"niResultTime\":\"2026-06-04T12:01:10Z\","
            + "\"niResultId\":\"r-1\",\"messages\":[{\"type\":2,\"message\":\"rebooted recently\"}],\"cmResults\":[{\"logs\":[],\"runbookInfos\":[{\"runbookId\":\"rb-1\","
            + "\"runbookUrl\":\"https://nb.example/runbook/rb-1\",\"deviceNames\":[\"US-BOS-R1\"],\"isPreApproved\":true}]}]}],"
            + "\"insightMessage\":{\"conclusion\":\"No sustained high CPU.\",\"keyFindings\":[\"CPU ~8%\"],\"diagnosticCheckpoints\":[{\"step\":1,\"description\":\"Resolve target device\"}],"
            + "\"viewFullDiagnosis\":\"http://nb.example/i.html?id=100006\"},\"insightMap\":{\"mapId\":\"m-1\",\"mapName\":\"Insight\",\"mapType\":3}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();

        NetBrainTafResult result = await (await TafAsync(client)).GetResultV2Async("5c89", ["old-1"], new() { TenantId = "t", DomainId = "d" }, Ct);

        Assert.Equal("{\"option\":{\"tenantId\":\"t\",\"domainId\":\"d\",\"taskId\":\"5c89\",\"excludeTaskIds\":[\"old-1\"]}}", fake.Calls("POST", "/V1/TAF/ResultV2").Single().Body);
        Assert.Equal(("5c89", NetBrainTafTaskStatus.Finished, false), (result.TaskId, result.Status, result.IsAITriggered));
        Assert.Equal(["5c89"], result.CurrentTaskIds);
        NetBrainTafIntentResult intent = Assert.Single(result.IntentResults);
        Assert.Equal(("ni-1", "r-1", true, 1, NetBrainTafDiagnosisType.FollowUp), (intent.Id, intent.ResultId, intent.IsHomeIntent, intent.RunCount, intent.DiagnosisType));
        Assert.Equal(new NetBrainTafMessage { Type = NetBrainTafMessageType.Error, Message = "rebooted recently" }, Assert.Single(intent.Messages));
        NetBrainTafRunbook runbook = Assert.Single(Assert.Single(intent.ChangeResults).Runbooks);
        Assert.Equal(("rb-1", "https://nb.example/runbook/rb-1", true), (runbook.RunbookId, runbook.RunbookUrl?.AbsoluteUri, runbook.IsPreApproved));
        Assert.Equal(("No sustained high CPU.", 1, "http://nb.example/i.html?id=100006"), (result.Insight?.Conclusion, result.Insight?.Checkpoints.Single().Step, result.Insight?.FullDiagnosisUrl?.AbsoluteUri));
        Assert.Equal(new NetBrainTafInsightMap { MapId = "m-1", MapName = "Insight", MapType = 3 }, result.InsightMap);
    }

    [Fact]
    public async Task A_repeat_interval_is_read_as_minutes_and_the_times_leniently()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/TAF/ResultV2", _ => FakeNetBrain.Ok("\"status\":1,\"startTime\":\"6/4/2026 12:00:00 PM\",\"endTime\":\"\",\"NIResults\":["
            + "{\"id\":\"a\",\"isRepeat\":true,\"repeatInterval\":15,\"niResultTime\":\"2026-06-04T12:01:10Z\"},"
            + "{\"id\":\"b\",\"isRepeat\":true,\"repeatInterval\":\"30\",\"niResultTime\":\"\"},"
            + "{\"id\":\"c\",\"repeatInterval\":0},{\"id\":\"d\",\"repeatInterval\":\"\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        NetBrainTafResult result = await (await TafAsync(client)).GetResultV2Async("t-1", cancellationToken: Ct);

        IReadOnlyList<NetBrainTafIntentResult> intents = result.IntentResults;
        Assert.Equal([TimeSpan.FromMinutes(15), TimeSpan.FromMinutes(30), TimeSpan.Zero, null], intents.Select(i => i.RepeatInterval));
        Assert.Equal(new DateTimeOffset(2026, 6, 4, 12, 1, 10, TimeSpan.Zero), intents[0].ResultTime);
        Assert.Null(intents[1].ResultTime);
        Assert.Equal(new DateTimeOffset(2026, 6, 4, 12, 0, 0, TimeSpan.Zero), result.StartTime);
        Assert.Null(result.EndTime);
    }

    [Fact]
    public async Task Waiting_asks_for_the_first_results_until_the_task_stops_running()
    {
        FakeTimeProvider time = new();
        using FakeNetBrain fake = new();
        Queue<int> states = new([0, 1, 3]);
        fake.On("POST", "/V1/TAF/Result", _ =>
        {
            // The client's pause for this poll is already running: moving the clock ends it, so no test waits for time.
            time.Advance(TimeSpan.FromSeconds(5));
            return FakeNetBrain.Ok("\"status\":" + states.Dequeue() + ",\"statusDesc\":\"x\",\"NIResults\":[]");
        });
        await using NetBrainClient client = fake.Builder().UseTimeProvider(time).WithServiceVersion(NetBrainServiceVersion.R11).Build();

        NetBrainTafResult result = await (await TafAsync(client)).WaitAsync("t-1", cancellationToken: Ct);

        Assert.Equal(NetBrainTafTaskStatus.Failed, result.Status);
        Assert.Equal(3, fake.Calls("POST", "/V1/TAF/Result").Count);
        Assert.Equal("{\"option\":{\"taskId\":\"t-1\"}}", fake.Calls("POST", "/V1/TAF/Result")[0].Body);
    }

    [Fact]
    public async Task Definitions_are_listed_and_triggered_by_hand_with_their_parameters_and_each_call_sends_only_what_it_takes()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/TAF/ManuallyDiagnosis", _ => FakeNetBrain.Ok("\"diagnosises\":[{\"id\":\"dg-1\",\"name\":\"Verify MTU\",\"params\":[{\"name\":\"NIDevice\",\"prompt\":\"Device\",\"isMandatory\":true,\"dataScope\":[]}]}]"));
        fake.On("POST", "/V1/TAF/Manually", _ => FakeNetBrain.Ok("\"incidentId\":\"100035\",\"taskId\":\"t-2\""));
        fake.On("POST", "/V1/TAF/Run", _ => FakeNetBrain.Ok("\"incidentId\":\"10017G\",\"taskId\":\"t-3\""));
        fake.On("POST", "/V1/TAF/Updated", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTriggeredAutomationClient taf = await TafAsync(client);
        NetBrainTafRequest request = new() { SpecificData = Data(), Domain = new() { Scope = "Demo" }, Source = "https://src", Category = "Event", IncidentId = "100155", TaskId = "t-0" };

        NetBrainTafDiagnosis diagnosis = Assert.Single(await taf.GetDiagnosesAsync(NetBrainTafManualKind.Map, cancellationToken: Ct));
        await taf.TriggerManuallyAsync(request, diagnosis.Id!, new Dictionary<string, string> { ["NIDevice"] = "US-BOS-R1" }, Ct);
        await taf.RunDiagnosisAsync(request, "Python Sample", Ct);
        await taf.UpdateIncidentAsync(request with { TaskId = null }, Ct);

        Assert.Equal(("dg-1", "NIDevice", true), (diagnosis.Id, diagnosis.Parameters.Single().Name, diagnosis.Parameters.Single().IsMandatory));
        Assert.Equal("{\"type\":1,\"option\":{}}", fake.Calls("POST", "/V1/TAF/ManuallyDiagnosis").Single().Body);
        JsonElement manual = JsonElement.Parse(fake.Calls("POST", "/V1/TAF/Manually").Single().Body).GetProperty("option");
        Assert.Equal(("dg-1", "NIDevice", "US-BOS-R1", "t-0"), (manual.GetProperty("diagnosisId").GetString(), manual.GetProperty("manuallyParams")[0].GetProperty("key").GetString(),
            manual.GetProperty("manuallyParams")[0].GetProperty("value").GetString(), manual.GetProperty("taskId").GetString()));
        Assert.Equal("{\"scope\":\"Demo\",\"nbIncidentId\":\"100155\",\"incidentTypeName\":\"Python Sample\"}",
            JsonElement.Parse(fake.Calls("POST", "/V1/TAF/Run").Single().Body).GetProperty("option").GetRawText());
        Assert.Equal("{\"scope\":\"Demo\",\"source\":\"https://src\",\"category\":\"Event\",\"nbIncidentId\":\"100155\"}",
            JsonElement.Parse(fake.Calls("POST", "/V1/TAF/Updated").Single().Body).GetProperty("option").GetRawText());
        await Assert.ThrowsAsync<ArgumentException>(() => taf.TriggerManuallyAsync(request with { Source = null }, "dg-1", cancellationToken: Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => taf.UpdateIncidentAsync(request with { IncidentId = null, TaskId = null }, Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => taf.TriggerAsync(new() { SpecificData = Data("[1]") }, Ct));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => taf.GetDiagnosesAsync(NetBrainTafManualKind.None, cancellationToken: Ct));
    }

    [Fact]
    public async Task A_portal_token_and_privileges_are_read_from_replies_with_status_code_0_and_the_token_is_never_printed()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/portal-auth-ticket", _ => (HttpStatusCode.OK, "{\"ticket\":\"8f249cbd-secret\",\"statusCode\":0}"));
        fake.On("POST", "/V1/CMDB/Users/checkPermission", _ => (HttpStatusCode.OK, "{\"privileges\":{\"systemAdmin\":true,\"domainAdmin\":false},\"statusCode\":0}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R11).Build();
        NetBrainTriggeredAutomationClient taf = await TafAsync(client);

        NetBrainPortalTicket ticket = await taf.GetPortalTicketAsync("10017G", Ct);
        IReadOnlyDictionary<string, bool> privileges = await taf.CheckPermissionsAsync(["systemAdmin", "domainAdmin"], "t", "d", Ct);

        Assert.Equal("8f249cbd-secret", ticket.Ticket);
        Assert.DoesNotContain("secret", ticket.ToString(), StringComparison.Ordinal);
        Assert.Equal("{\"portalId\":\"10017G\"}", fake.Calls("POST", "/V1/portal-auth-ticket").Single().Body);
        Assert.Equal((true, false), (privileges["systemAdmin"], privileges["domainAdmin"]));
        Assert.Equal("{\"tenantId\":\"t\",\"domainId\":\"d\",\"permissions\":[\"systemAdmin\",\"domainAdmin\"]}", fake.Calls("POST", "/V1/CMDB/Users/checkPermission").Single().Body);
    }

    [Fact]
    public async Task The_incident_report_is_read_from_result_incidents_under_a_reply_without_790200_and_asked_for_in_UTC()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/CMDB/Incident/list", _ => (HttpStatusCode.OK, "{\"StatusCode\":200,\"MainUrl\":\"API/v1/CMDB/Incident/list\",\"result\":{\"incidents\":[{\"alias\":\"100001\","
            + "\"source\":{\"occurredTime\":\"2024-03-26T01:39:29.791Z\",\"templateName\":\"Embedded\",\"taskId\":\"46b4\"},\"status\":0,\"type\":2,\"deviceCount\":1,\"enablePortal\":true,"
            + "\"id\":\"100001\",\"name\":\"Embedded\",\"invitees\":[]}],\"statusCode\":0}}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainTriggeredAutomationClient taf = await TafAsync(client);

        NetBrainIncident incident = Assert.Single(await taf.GetIncidentReportAsync(new DateTimeOffset(2024, 3, 24, 3, 57, 0, TimeSpan.FromHours(2)), cancellationToken: Ct));
        await taf.GetIncidentReportAsync(cancellationToken: Ct);

        Assert.Equal(("100001", "Embedded", 1, true, "46b4"), (incident.Id, incident.Name, incident.DeviceCount, incident.EnablePortal, incident.Source?.TaskId));
        Assert.Equal(new DateTimeOffset(2024, 3, 26, 1, 39, 29, 791, TimeSpan.Zero), incident.Source?.OccurredTime);
        Assert.True(incident.AdditionalProperties.ContainsKey("invitees"));
        Assert.Equal("{\"timeRange\":{\"from\":\"2024-03-24T01:57:00.000Z\"}}", fake.Calls("POST", "/V1/CMDB/Incident/list")[0].Body);
        Assert.Equal("{}", fake.Calls("POST", "/V1/CMDB/Incident/list")[1].Body);
    }

    [Fact]
    public async Task A_data_model_is_sent_with_its_categories_fields_and_value_mappings()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", "/V1/TAF/AutoMapping", _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        await (await TafAsync(client)).SetDataModelAsync(new()
        {
            Name = "API Sample",
            Source = "https://apisample.com",
            Description = "sample",
            Categories =
            [
                new()
                {
                    Name = "incident",
                    Fields = [new() { Name = "description", Label = "description" }, new() { Name = "state", Label = "state", Mappings = [new() { Value = 0, Label = "New" }] }],
                },
            ],
        }, Ct);

        Assert.Equal("{\"name\":\"API Sample\",\"source\":\"https://apisample.com\",\"description\":\"sample\",\"categories\":[{\"name\":\"incident\",\"fields\":[{\"name\":\"description\",\"label\":\"description\",\"mappings\":[]},"
            + "{\"name\":\"state\",\"label\":\"state\",\"mappings\":[{\"value\":0,\"label\":\"New\"}]}]}]}", fake.Calls("POST", "/V1/TAF/AutoMapping").Single().Body);
    }

    [Fact]
    public async Task The_R11_and_later_families_have_TAF_and_8_x_does_not()
    {
        using FakeNetBrain fake = new();
        await using NetBrainClient v8 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        await using NetBrainClient r13 = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();

        await Assert.ThrowsAsync<NetBrainVersionException>(() => v8.GetServiceAsync<NetBrainR11Service>(Ct));
        Assert.NotNull((await r13.GetServiceAsync<NetBrainR11Service>(Ct)).TriggeredAutomation);
    }
}
