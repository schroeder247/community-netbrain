// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Events;

/// <summary>Represents how NetBrain handled an event a third-party system sent it (Event Driven Trigger, 8.02 and later).</summary>
public sealed record NetBrainTriggeredEvent
{
    /// <summary>Gets the event's id (<c>nbEventId</c>).</summary>
    public string EventId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets how NetBrain read the event against its event templates, a number NetBrain's page leaves unexplained (2 in its success example, 21 for no matching template).</summary>
    public int? TranslationStatus { get; init; }

    /// <summary>Gets NetBrain's words for <see cref="TranslationStatus"/>.</summary>
    public string? TranslationDescription { get; init; }

    /// <summary>Gets the state of the task the event started, a number NetBrain's page leaves unexplained (1 for finished, 0 for failed in its examples).</summary>
    public int? TaskStatus { get; init; }

    /// <summary>Gets NetBrain's words for <see cref="TaskStatus"/>.</summary>
    public string? TaskDescription { get; init; }

    /// <summary>Gets the id of the task the event started.</summary>
    public string? TaskId { get; init; }

    /// <summary>Gets the id of the map the event made, if any.</summary>
    public string? MapId { get; init; }

    /// <summary>Gets the name of the map the event made, if any.</summary>
    public string? MapName { get; init; }

    /// <summary>Gets the map's type, as NetBrain sent it (a string in the table, a number in the example).</summary>
    public string? MapType { get; init; }

    /// <summary>Gets the map's URL, if any.</summary>
    public Uri? MapUrl { get; init; }

    /// <summary>Gets the id of the path application the event ran, if any.</summary>
    public string? PathAppId { get; init; }

    /// <summary>Gets the id of the runbook the event ran, if any (<c>rbaId</c>).</summary>
    public string? RunbookId { get; init; }

    /// <summary>Gets the task's error, if any.</summary>
    public string? Error { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
