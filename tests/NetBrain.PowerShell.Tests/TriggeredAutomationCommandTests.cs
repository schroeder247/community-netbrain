// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Text.Json;
using Community.NetBrain.TriggeredAutomation;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class TriggeredAutomationCommandTests
{
    [Fact]
    public async Task An_event_is_triggered_from_a_hashtable_and_waited_for_and_8_x_is_refused_with_nothing_sent()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/TAF/Auto", "\"incidentId\":\"100033\",\"incidentUrl\":\"i.html?id=100033\",\"taskId\":\"t-1\"");
        server.Answer("POST", "/V1/TAF/Result", "\"status\":2,\"statusDesc\":\"Finished\",\"NIResults\":[{\"id\":\"ni-1\",\"messages\":[{\"type\":2,\"message\":\"rebooted\"}]}]");
        await using NetBrainClient r13 = Client(server, NetBrainServiceVersion.R13);
        await using NetBrainClient v8 = Client(server, NetBrainServiceVersion.V8);
        using SmaPowerShell trigger = Command("Start-NBTriggeredDiagnosis", await ConnectAsync(r13));
        trigger.AddParameter("Data", new Hashtable { ["hostname"] = "US-BOS-R1" }).AddParameter("Scope", "Demo").AddParameter("Source", "https://src").AddParameter("Wait").AddParameter("Confirm", false);
        using SmaPowerShell tooOld = Command("Start-NBTriggeredDiagnosis", await ConnectAsync(v8));
        tooOld.AddParameter("Data", "{}").AddParameter("Confirm", false);

        PSObject[] output = await InvokeAsync(trigger);
        await InvokeAsync(tooOld);

        Assert.False(trigger.HadErrors, string.Join("; ", trigger.Streams.Error));
        NetBrainTafResult result = (NetBrainTafResult)Assert.Single(output).BaseObject;
        Assert.Equal(("t-1", NetBrainTafTaskStatus.Finished, "rebooted"), (result.TaskId, result.Status, result.IntentResults.Single().Messages.Single().Message));
        Assert.Equal("{\"specificData\":{\"hostname\":\"US-BOS-R1\"},\"option\":{\"scope\":\"Demo\",\"source\":\"https://src\"}}", server.Body("POST", "/V1/TAF/Auto"));
        Assert.IsType<NetBrainVersionException>(Assert.Single(tooOld.Streams.Error).Exception);
        Assert.Single(server.Calls("POST", "/V1/TAF/Auto"));
    }

    [Fact]
    public async Task A_definition_is_triggered_by_hand_with_its_parameters_and_naming_an_incident_type_too_is_refused()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/TAF/Manually", "\"incidentId\":\"100035\",\"taskId\":\"t-2\"");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R11);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell manual = Command("Start-NBTriggeredDiagnosis", connection);
        manual.AddParameter("Data", "{\"hostname\":\"R1\"}").AddParameter("Source", "https://src").AddParameter("DiagnosisId", "dg-1")
            .AddParameter("Parameter", new Hashtable { ["NIDevice"] = "R1" }).AddParameter("Confirm", false);
        using SmaPowerShell both = Command("Start-NBTriggeredDiagnosis", connection);
        both.AddParameter("Data", "{}").AddParameter("DiagnosisId", "dg-1").AddParameter("IncidentTypeName", "x").AddParameter("Confirm", false);

        PSObject[] incident = await InvokeAsync(manual);
        await Assert.ThrowsAnyAsync<RuntimeException>(() => InvokeAsync(both));

        Assert.Equal("t-2", ((NetBrainTafIncident)Assert.Single(incident).BaseObject).TaskId);
        JsonElement option = JsonElement.Parse(server.Body("POST", "/V1/TAF/Manually")).GetProperty("option");
        Assert.Equal(("dg-1", "NIDevice", "R1"), (option.GetProperty("diagnosisId").GetString(), option.GetProperty("manuallyParams")[0].GetProperty("key").GetString(), option.GetProperty("manuallyParams")[0].GetProperty("value").GetString()));
        Assert.Empty(server.Calls("POST", "/V1/TAF/Run"));
    }

    [Fact]
    public async Task Results_are_read_in_full_on_R12_and_first_results_on_R11_unless_asked()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/TAF/Result", "\"status\":1");
        server.Answer("POST", "/V1/TAF/ResultV2", "\"status\":2,\"currentTaskIds\":[\"t-1\"]");
        await using NetBrainClient r12 = Client(server, NetBrainServiceVersion.R12);
        await using NetBrainClient r11 = Client(server, NetBrainServiceVersion.R11);
        using SmaPowerShell full = Command("Get-NBTriggeredDiagnosisResult", await ConnectAsync(r12));
        full.AddParameter("TaskId", "t-1");
        NetBrainConnection old = await ConnectAsync(r11);
        using SmaPowerShell first = Command("Get-NBTriggeredDiagnosisResult", old);
        first.AddParameter("TaskId", "t-1");
        using SmaPowerShell asked = Command("Get-NBTriggeredDiagnosisResult", old);
        asked.AddParameter("TaskId", "t-1").AddParameter("ExcludeTaskId", new[] { "t-0" });

        PSObject[] v2 = await InvokeAsync(full);
        PSObject[] v1 = await InvokeAsync(first);
        await InvokeAsync(asked);

        Assert.Equal(NetBrainTafTaskStatus.Finished, ((NetBrainTafResult)Assert.Single(v2).BaseObject).Status);
        Assert.Equal(NetBrainTafTaskStatus.Running, ((NetBrainTafResult)Assert.Single(v1).BaseObject).Status);
        Assert.Single(server.Calls("POST", "/V1/TAF/Result"));
        Assert.Equal(2, server.Calls("POST", "/V1/TAF/ResultV2").Count);
        Assert.Contains("\"excludeTaskIds\":[\"t-0\"]", server.Calls("POST", "/V1/TAF/ResultV2")[1].Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_data_model_is_read_from_a_hashtable_of_categories_with_plain_and_mapped_fields()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        using SmaPowerShell shell = Command("Set-NBItSystemDataModel", await ConnectAsync(client));
        shell.AddParameter("Name", "API Sample").AddParameter("Source", "https://apisample.com").AddParameter("Confirm", false)
            .AddParameter("Category", new Hashtable { ["incident"] = new object[] { "description", new Hashtable { ["Name"] = "state", ["Mappings"] = new Hashtable { [0] = "New" } } } });

        await InvokeAsync(shell);

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("{\"name\":\"API Sample\",\"source\":\"https://apisample.com\",\"categories\":[{\"name\":\"incident\",\"fields\":[{\"name\":\"description\",\"label\":\"description\",\"mappings\":[]},"
            + "{\"name\":\"state\",\"label\":\"state\",\"mappings\":[{\"value\":0,\"label\":\"New\"}]}]}]}", server.Body("POST", "/V1/TAF/AutoMapping"));
    }

    [Fact]
    public async Task Privileges_a_portal_token_and_the_incident_report_are_read()
    {
        using ModuleServer server = new();
        server.Reply("POST", "/V1/CMDB/Users/checkPermission", "{\"privileges\":{\"systemAdmin\":true,\"domainAdmin\":false},\"statusCode\":0}");
        server.Reply("POST", "/V1/portal-auth-ticket", "{\"ticket\":\"8f24-secret\",\"statusCode\":0}");
        server.Reply("POST", "/V1/CMDB/Incident/list", "{\"StatusCode\":200,\"result\":{\"incidents\":[{\"id\":\"100001\",\"name\":\"Embedded\"}],\"statusCode\":0}}");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell test = Command("Test-NBPermission", connection);
        test.AddParameter("Permission", new[] { "systemAdmin", "domainAdmin" });
        using SmaPowerShell ticket = Command("Get-NBIncidentPortalTicket", connection);
        using SmaPowerShell report = Command("Get-NBIncidentReport", connection);

        PSObject[] rows = await InvokeAsync(test);
        PSObject[] token = await InvokeAsync(ticket, new NetBrainTafIncident { IncidentId = "10017G" });
        PSObject[] incidents = await InvokeAsync(report);

        Assert.Equal([("systemAdmin", true), ("domainAdmin", false)], rows.Select(r => ((string)r.Properties["Permission"].Value, (bool)r.Properties["Granted"].Value)));
        NetBrainPortalTicket portal = (NetBrainPortalTicket)Assert.Single(token).BaseObject;
        Assert.Equal(("10017G", "8f24-secret"), (portal.PortalId, portal.Ticket));
        Assert.DoesNotContain("secret", portal.ToString(), StringComparison.Ordinal);
        Assert.Equal("100001", ((NetBrainIncident)Assert.Single(incidents).BaseObject).Id);
        Assert.Equal("{}", server.Body("POST", "/V1/CMDB/Incident/list"));
    }
}
