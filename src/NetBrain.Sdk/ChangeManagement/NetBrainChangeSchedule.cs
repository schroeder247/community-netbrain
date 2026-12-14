// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.ChangeManagement;

/// <summary>
/// Represents a Change Management runbook's scheduled task. Its times are kept as NetBrain writes them: its examples
/// take ISO 8601 UTC and answer <c>2020/01/15</c>.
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

    /// <summary>Gets when it starts, as NetBrain writes it.</summary>
    [JsonPropertyName("execution_time")]
    public string? ExecutionTime { get; init; }

    /// <summary>Gets after when it may no longer start, as NetBrain writes it.</summary>
    [JsonPropertyName("do_not_execute_after")]
    public string? DoNotExecuteAfter { get; init; }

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
