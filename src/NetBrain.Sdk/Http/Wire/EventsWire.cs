// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Events;

namespace Community.NetBrain.Http.Wire;

internal sealed class EventListEnvelope : NetBrainEnvelope
{
    public List<EventWire>? Content { get; set; }
}

internal sealed class EventWire
{
    public string? EventId { get; set; }

    public string? Device { get; set; }

    public string? Event { get; set; }

    public string? FirstTime { get; set; }

    public string? LastTime { get; set; }

    public int? Count { get; set; }

    public bool? Acknowledged { get; set; }

    /// <summary>The spelling the table and the example reply use (docs/upstream-defects.md, NB-API-074).</summary>
    public bool? Acknowleged { get; set; }

    public bool? Status { get; set; }

    public string? ExecutedBy { get; set; }

    public string? FromTask { get; set; }

    public int? TaskType { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Rest { get; set; }

    public NetBrainEvent ToEvent() => new()
    {
        EventId = EventId ?? string.Empty,
        Device = Device,
        Description = Event,
        FirstTime = Time(FirstTime),
        LastTime = Time(LastTime),
        Count = Count,
        Acknowledged = Acknowledged ?? Acknowleged,
        Open = Status,
        ExecutedBy = ExecutedBy,
        FromTask = FromTask,
        TaskType = (NetBrainEventTaskType?)TaskType,
        Extra = Rest,
    };

    private static DateTimeOffset? Time(string? text) =>
        DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset time) ? time : null;
}

/// <summary>Acknowledge, Close and Delete Event Alert's body: <c>eventIDs</c>, each an <c>eventID</c> with, to change it, its <c>eventStatus</c>.</summary>
internal sealed record EventChangeRequest([property: JsonPropertyName("eventIDs")] IReadOnlyList<EventChangeItem> EventIds);

internal sealed record EventChangeItem([property: JsonPropertyName("eventID")] string EventId, IReadOnlyList<int>? EventStatus);

internal sealed class TriggeredEventCreatedEnvelope : NetBrainEnvelope
{
    public string? NbEventId { get; set; }
}

internal sealed class TriggeredEventEnvelope : NetBrainEnvelope
{
    public TriggeredEventWire? Task { get; set; }
}

internal sealed class TriggeredEventWire
{
    public int? TranslationStatus { get; set; }

    public string? TranslationDescription { get; set; }

    public int? TaskStatus { get; set; }

    public string? TaskDescription { get; set; }

    public string? TaskId { get; set; }

    public string? MapId { get; set; }

    public string? MapName { get; set; }

    /// <summary>A string in the table, a number in the example (docs/upstream-defects.md, NB-API-075).</summary>
    public JsonElement? MapType { get; set; }

    public string? MapUrl { get; set; }

    public string? PathAppId { get; set; }

    public string? RbaId { get; set; }

    public string? Error { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Rest { get; set; }

    public NetBrainTriggeredEvent ToEvent(string eventId) => new()
    {
        EventId = eventId,
        TranslationStatus = TranslationStatus,
        TranslationDescription = TranslationDescription,
        TaskStatus = TaskStatus,
        TaskDescription = TaskDescription,
        TaskId = Text(TaskId),
        MapId = Text(MapId),
        MapName = Text(MapName),
        MapType = MapType switch
        {
            { ValueKind: JsonValueKind.String } s => Text(s.GetString()),
            { ValueKind: JsonValueKind.Number } n => n.GetRawText(),
            _ => null,
        },
        MapUrl = Uri.TryCreate(Text(MapUrl), UriKind.RelativeOrAbsolute, out Uri? url) ? url : null,
        PathAppId = Text(PathAppId),
        RunbookId = Text(RbaId),
        Error = Text(Error),
        Extra = Rest,
    };

    private static string? Text(string? value) => string.IsNullOrEmpty(value) ? null : value;
}
