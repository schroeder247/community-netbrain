// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Events;

/// <summary>Represents an Event Console event.</summary>
public sealed record NetBrainEvent
{
    /// <summary>Gets the event's id, which acknowledging, closing and deleting it take.</summary>
    public string EventId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the device's name or address.</summary>
    public string? Device { get; init; }

    /// <summary>Gets what happened.</summary>
    public string? Description { get; init; }

    /// <summary>Gets when it first happened.</summary>
    public DateTimeOffset? FirstTime { get; init; }

    /// <summary>Gets when it last happened.</summary>
    public DateTimeOffset? LastTime { get; init; }

    /// <summary>Gets how many times it happened.</summary>
    public int? Count { get; init; }

    /// <summary>Gets whether it has been acknowledged.</summary>
    public bool? Acknowledged { get; init; }

    /// <summary>Gets whether it is still open (<see langword="false"/> once closed).</summary>
    public bool? Open { get; init; }

    /// <summary>Gets who ran the task it came from.</summary>
    public string? ExecutedBy { get; init; }

    /// <summary>Gets the task it came from.</summary>
    public string? FromTask { get; init; }

    /// <summary>Gets the kind of task it came from.</summary>
    public NetBrainEventTaskType? TaskType { get; init; }

    /// <summary>
    /// Gets the event's level, when it is known: NetBrain's reply does not carry it, so it is set when the call asked for a
    /// single level, as <see cref="NetBrainEventConsoleClient.WatchAsync"/> always does.
    /// </summary>
    [JsonIgnore]
    public NetBrainEventLevel? Level { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
