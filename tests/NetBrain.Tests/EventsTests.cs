// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using Community.NetBrain.Events;
using Community.NetBrain.Services;
using Xunit;

namespace Community.NetBrain.Tests;

public sealed class EventsTests
{
    private const string Console = "/V1/CMDB/EventConsole";
    private const string Triggered = "/V1/CMDB/EventDriven/Events";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Events_are_asked_for_by_every_scope_and_level_comma_separated_and_read_with_either_spelling_of_acknowledged()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Console, _ => FakeNetBrain.Ok("\"content\":[{\"eventId\":\"e-1\",\"device\":\"NY-core\",\"event\":\"Interface is down.\",\"firstTime\":\"2019-07-11T17:37:25Z\","
            + "\"count\":3,\"acknowleged\":true,\"status\":false,\"taskType\":1,\"severity\":2},{\"eventId\":\"e-2\",\"acknowledged\":false,\"status\":true,\"firstTime\":\"7/11/2019 5:37:25 PM\",\"lastTime\":\"\"}]"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainEventConsoleClient console = (await client.GetServiceAsync(Ct)).EventConsole;

        IReadOnlyList<NetBrainEvent> events = await console.GetEventsAsync(cancellationToken: Ct);
        await console.GetEventsAsync(new() { Scopes = [NetBrainEventScope.Mine], Levels = [NetBrainEventLevel.Error], Start = new DateTimeOffset(2019, 5, 2, 6, 0, 0, TimeSpan.FromHours(2)) }, Ct);

        Assert.Equal(("e-1", "Interface is down.", true, false, NetBrainEventTaskType.RunQapp), (events[0].EventId, events[0].Description, events[0].Acknowledged, events[0].Open, events[0].TaskType));
        Assert.Equal(new DateTimeOffset(2019, 7, 11, 17, 37, 25, TimeSpan.Zero), events[0].FirstTime);
        Assert.Equal(2, events[0].AdditionalProperties["severity"].GetInt32());
        Assert.Equal((false, true, events[0].FirstTime), (events[1].Acknowledged, events[1].Open, events[1].FirstTime));
        Assert.Null(events[1].LastTime);
        FakeNetBrain.Recorded all = fake.Calls("GET", Console)[0], narrow = fake.Calls("GET", Console)[1];
        Assert.Equal(("1,2,3", "0,1,2"), (Assert.Single(all.QueryValues("eventType")), Assert.Single(all.QueryValues("eventLevel"))));
        Assert.Empty(all.QueryValues("startTime"));
        Assert.Equal(("1", "2", "2019-05-02T04:00:00.000Z"), (Assert.Single(narrow.QueryValues("eventType")), Assert.Single(narrow.QueryValues("eventLevel")), Assert.Single(narrow.QueryValues("startTime"))));
        await Assert.ThrowsAsync<ArgumentException>(() => console.GetEventsAsync(new() { Scopes = [NetBrainEventScope.None] }, Ct));
    }

    [Fact]
    public async Task Events_are_acknowledged_and_closed_in_one_call_and_a_partial_success_is_an_answer_with_NetBrain_s_words()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", Console, _ => (HttpStatusCode.OK, "{\"statusCode\":790210,\"statusDescription\":\"Warning: acknowledge/close partially successed! Reason: [e-9] not found.\"}"));
        fake.On("DELETE", Console, _ => FakeNetBrain.Ok());
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainEventConsoleClient console = (await client.GetServiceAsync(Ct)).EventConsole;

        NetBrainEventChangeResult changed = await console.UpdateAsync(["e-1", "e-9", "e-1"], NetBrainEventChange.Acknowledge | NetBrainEventChange.Close, Ct);
        NetBrainEventChangeResult deleted = await console.DeleteAsync(["e-1"], Ct);

        Assert.False(changed.Complete);
        Assert.Contains("[e-9] not found", changed.Warning, StringComparison.Ordinal);
        Assert.Equal("{\"eventIDs\":[{\"eventID\":\"e-1\",\"eventStatus\":[1,2]},{\"eventID\":\"e-9\",\"eventStatus\":[1,2]}]}", fake.Calls("PUT", Console).Single().Body);
        Assert.Equal(new NetBrainEventChangeResult { Complete = true, Warning = null }, deleted);
        Assert.Equal("{\"eventIDs\":[{\"eventID\":\"e-1\"}]}", fake.Calls("DELETE", Console).Single().Body);
    }

    [Fact]
    public async Task Any_other_refusal_still_throws_and_nothing_is_sent_without_an_event_or_a_change()
    {
        using FakeNetBrain fake = new();
        fake.On("PUT", Console, _ => FakeNetBrain.Refuse(794011, "Operation failed. Reason: No valid event ID."));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R12).Build();
        NetBrainEventConsoleClient console = (await client.GetServiceAsync(Ct)).EventConsole;

        NetBrainApiException refusal = await Assert.ThrowsAsync<NetBrainApiException>(() => console.UpdateAsync(["nope"], NetBrainEventChange.Close, Ct));
        await Assert.ThrowsAsync<ArgumentException>(() => console.DeleteAsync([], Ct));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => console.UpdateAsync(["e-1"], NetBrainEventChange.None, Ct));

        Assert.Equal(794011, refusal.StatusCode);
        Assert.Single(fake.Calls("PUT", Console));
        Assert.Empty(fake.Calls("DELETE", Console));
    }

    [Fact]
    public async Task A_ticket_is_sent_as_the_body_itself_and_its_event_s_handling_read_with_the_map_type_as_text()
    {
        using FakeNetBrain fake = new();
        fake.On("POST", Triggered, _ => FakeNetBrain.Ok("\"nbEventId\":\"4a19_202001\""));
        fake.On("GET", Triggered + "/4a19_202001", _ => FakeNetBrain.Ok("\"task\":{\"translationStatus\":21,\"translationDescription\":\"No matched event template.\",\"taskStatus\":0,"
            + "\"taskDescription\":\"Failed\",\"mapType\":0,\"mapUrl\":\"\",\"taskId\":\"4a19_202001\",\"rbaId\":\"\"}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.V8).Build();
        NetBrainTriggeredEventsClient events = (await client.GetServiceAsync(Ct)).TriggeredEvents;
        using JsonDocument ticket = JsonDocument.Parse("{\"number\":\"INC0011879\",\"opened_by\":{\"value\":\"232s\"},\"state\":\"2\"}");

        string id = await events.CreateAsync(ticket.RootElement, Ct);
        NetBrainTriggeredEvent handled = await events.GetAsync(id, Ct);

        Assert.Equal("{\"number\":\"INC0011879\",\"opened_by\":{\"value\":\"232s\"},\"state\":\"2\"}", fake.Calls("POST", Triggered).Single().Body);
        Assert.Equal(("4a19_202001", 21, 0, "0", "4a19_202001"), (handled.EventId, handled.TranslationStatus, handled.TaskStatus, handled.MapType, handled.TaskId));
        Assert.Equal((null, null), (handled.MapUrl, handled.RunbookId));
        using JsonDocument list = JsonDocument.Parse("[1]");
        await Assert.ThrowsAsync<ArgumentException>(() => events.CreateAsync(list.RootElement, Ct));
    }

    [Fact]
    public async Task An_event_NetBrain_has_not_is_null_to_Find_and_an_error_to_Get()
    {
        using FakeNetBrain fake = new();
        fake.On("GET", Triggered + "/gone", _ => FakeNetBrain.Refuse(791006, "The event does not exist."));
        fake.On("GET", Triggered + "/blank", _ => FakeNetBrain.Ok());
        fake.On("GET", Triggered + "/e-1", _ => FakeNetBrain.Ok("\"task\":{\"translationStatus\":2,\"taskStatus\":1}"));
        await using NetBrainClient client = fake.Builder().WithServiceVersion(NetBrainServiceVersion.R13).Build();
        NetBrainTriggeredEventsClient events = (await client.GetServiceAsync(Ct)).TriggeredEvents;

        Assert.Null(await events.FindAsync("gone", Ct));
        Assert.Null(await events.FindAsync("blank", Ct));
        Assert.Equal(("e-1", 1), ((await events.FindAsync("e-1", Ct))!.EventId, (await events.FindAsync("e-1", Ct))!.TaskStatus));
        NetBrainNotFoundException missing = await Assert.ThrowsAsync<NetBrainNotFoundException>(() => events.GetAsync("blank", Ct));
        Assert.Contains("blank", missing.Message, StringComparison.Ordinal);
        Assert.Equal(NetBrainApiErrorKind.NotFound, (await Assert.ThrowsAsync<NetBrainApiException>(() => events.GetAsync("gone", Ct))).Kind);
    }

    [Fact]
    public async Task Every_family_has_the_event_clients()
    {
        foreach (NetBrainServiceVersion version in Enum.GetValues<NetBrainServiceVersion>())
        {
            using FakeNetBrain fake = new();
            await using NetBrainClient client = fake.Builder().WithServiceVersion(version).Build();
            NetBrainService service = await client.GetServiceAsync(Ct);
            Assert.NotNull(service.EventConsole);
            Assert.NotNull(service.TriggeredEvents);
        }
    }
}
