// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using Community.NetBrain.Events;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class EventCommandTests
{
    private const string Console = "/V1/CMDB/EventConsole";

    [Fact]
    public async Task Events_are_read_narrowed_and_piped_to_Set_NBEvent_in_one_call_with_a_partial_success_as_a_warning()
    {
        using ModuleServer server = new();
        server.Answer("GET", Console, "\"content\":[{\"eventId\":\"e-1\",\"acknowleged\":false,\"status\":true},{\"eventId\":\"e-2\",\"status\":true}]");
        server.Reply("PUT", Console, "{\"statusCode\":790210,\"statusDescription\":\"Warning: acknowledge/close partially successed! Reason: [e-2] not found.\"}");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell read = Command("Get-NBEvent", connection);
        read.AddParameter("Scope", new[] { "Mine" }).AddParameter("Level", new[] { "Warning", "Error" });
        using SmaPowerShell set = Command("Set-NBEvent", connection);
        set.AddParameter("Acknowledge").AddParameter("Close").AddParameter("Confirm", false);

        PSObject[] events = await InvokeAsync(read);
        PSObject[] none = await InvokeAsync(set, [.. events.Select(e => e.BaseObject)]);

        Assert.Equal(["e-1", "e-2"], events.Select(e => ((NetBrainEvent)e.BaseObject).EventId));
        Assert.Contains("eventType=1&eventLevel=1%2C2", Assert.Single(server.Calls("GET", Console)).Query, StringComparison.Ordinal);
        Assert.Empty(none);
        Assert.False(set.HadErrors, string.Join("; ", set.Streams.Error));
        Assert.Contains("[e-2] not found", Assert.Single(set.Streams.Warning).Message, StringComparison.Ordinal);
        Assert.Equal("{\"eventIDs\":[{\"eventID\":\"e-1\",\"eventStatus\":[1,2]},{\"eventID\":\"e-2\",\"eventStatus\":[1,2]}]}", server.Body("PUT", Console));
    }

    [Fact]
    public async Task Set_NBEvent_needs_a_change_and_Remove_NBEvent_asks_at_high_impact()
    {
        using ModuleServer server = new();
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell set = Command("Set-NBEvent", connection);
        set.AddParameter("EventId", new[] { "e-1" });
        using SmaPowerShell remove = Command("Remove-NBEvent", connection);
        remove.AddParameter("EventId", new[] { "e-1" }).AddParameter("WhatIf");

        await Assert.ThrowsAnyAsync<RuntimeException>(() => InvokeAsync(set));
        await InvokeAsync(remove);

        Assert.Empty(server.Requests);
        Assert.Equal(ConfirmImpact.High, ((CmdletAttribute)Attribute.GetCustomAttribute(typeof(Commands.RemoveNBEventCommand), typeof(CmdletAttribute))!).ConfirmImpact);
    }

    [Fact]
    public async Task A_hashtable_ticket_is_sent_as_the_body_and_its_event_read_through_the_pipeline()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/CMDB/EventDriven/Events", "\"nbEventId\":\"ev_202001\"");
        server.Answer("GET", "/V1/CMDB/EventDriven/Events/ev_202001", "\"task\":{\"translationStatus\":2,\"taskStatus\":1,\"taskDescription\":\"Finished\",\"rbaId\":\"rb-1\"}");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R11);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell create = Command("New-NBTriggeredEvent", connection);
        create.AddParameter("Ticket", new Hashtable { ["number"] = "INC0011879" }).AddParameter("Confirm", false);
        using SmaPowerShell read = Command("Get-NBTriggeredEvent", connection);
        using SmaPowerShell bad = Command("New-NBTriggeredEvent", connection);
        bad.AddParameter("Ticket", "[1,2]").AddParameter("Confirm", false);

        PSObject[] id = await InvokeAsync(create);
        PSObject[] handled = await InvokeAsync(read, [.. id.Select(o => o.BaseObject)]);
        await InvokeAsync(bad);

        Assert.Equal("{\"number\":\"INC0011879\"}", server.Body("POST", "/V1/CMDB/EventDriven/Events"));
        NetBrainTriggeredEvent state = (NetBrainTriggeredEvent)Assert.Single(handled).BaseObject;
        Assert.Equal(("ev_202001", 1, "rb-1"), (state.EventId, state.TaskStatus, state.RunbookId));
        Assert.Equal("TicketNotObject", Assert.Single(bad.Streams.Error).FullyQualifiedErrorId.Split(',')[0]);
        Assert.Single(server.Calls("POST", "/V1/CMDB/EventDriven/Events"));
    }
}
