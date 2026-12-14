// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.ChangeManagement;

/// <summary>
/// Represents a Change Management runbook's scheduled task. Its times are read in any form NetBrain's examples answer,
/// ISO 8601 or <c>2020/01/15</c>; one without a zone is UTC.
/// </summary>
public sealed record NetBrainChangeSchedule
{
    /// <summary>Gets the runbook's id.</summary>
    [JsonPropertyName("runbook_id")]
    public string? RunbookId { get; init; }

    /// <summary>Gets the scheduled task's id.</summary>
    [JsonPropertyName("scheduled_task_id")]
    public string? ScheduledTaskId { get; init; }

    /// <summary>Gets the user who scheduled it.</summary>
    public string? Scheduler { get; init; }

    /// <summary>Gets the scheduled task's status, as NetBrain words it.</summary>
    [JsonPropertyName("scheduled_task_status")]
    public string? ScheduledTaskStatus { get; init; }

    /// <summary>Gets when it starts, or <see langword="null"/> when NetBrain sent none or not a time.</summary>
    [JsonPropertyName("execution_time")]
    public DateTimeOffset? ExecutionTime { get; init; }

    /// <summary>Gets after when it may no longer start, or <see langword="null"/> when NetBrain sent none or not a time.</summary>
    [JsonPropertyName("do_not_execute_after")]
    public DateTimeOffset? DoNotExecuteAfter { get; init; }

    /// <summary>Gets the status, as NetBrain words it.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
