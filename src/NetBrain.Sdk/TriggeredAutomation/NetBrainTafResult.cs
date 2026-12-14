// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>
/// Represents a TAF task's state and its Network Intents' results. <see cref="StartTime"/> and the fields after it come
/// from Get Trigger Result V2 only (R11.1b and later).
/// </summary>
public sealed record NetBrainTafResult
{
    /// <summary>Gets the task's id.</summary>
    public string TaskId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the tenant the task runs in.</summary>
    public string? TenantId { get; init; }

    /// <summary>Gets the domain the task runs in.</summary>
    public string? DomainId { get; init; }

    /// <summary>Gets the task's state.</summary>
    public NetBrainTafTaskStatus? Status { get; init; }

    /// <summary>Gets NetBrain's words for the state (<c>statusDesc</c>).</summary>
    public string? StatusText { get; init; }

    /// <summary>Gets each Network Intent's results (<c>NIResults</c>).</summary>
    public IReadOnlyList<NetBrainTafIntentResult> IntentResults { get; init => field = value ?? []; } = [];

    /// <summary>Gets when the trigger started.</summary>
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>Gets when the trigger ended.</summary>
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>Gets whether NetBrain's AI triggered it.</summary>
    public bool? IsAITriggered { get; init; }

    /// <summary>Gets the ids of the tasks this answer covers: pass them back as the ids to leave out, to read only what is new.</summary>
    public IReadOnlyList<string> CurrentTaskIds { get; init => field = value ?? []; } = [];

    /// <summary>Gets NetBrain's AI-written summary of the diagnosis, if any.</summary>
    public NetBrainTafInsight? Insight { get; init; }

    /// <summary>Gets the map NetBrain's AI diagnosis drew, if any.</summary>
    public NetBrainTafInsightMap? InsightMap { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
