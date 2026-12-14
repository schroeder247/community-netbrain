// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.ChangeManagement;

namespace Community.NetBrain.Http.Wire;

/// <summary>Binding Runbook's and Change State's body; Binding has no state.</summary>
internal sealed record ChangeTicketRequest(string RunbookId, string TicketId, string Vendor, string? TicketName, string? TicketUrl, NetBrainChangeApprovalState? State);

internal sealed class RunbookUrlEnvelope : NetBrainEnvelope
{
    public string? RunbookUrl { get; set; }
}

/// <summary>Create and Update Scheduled Task's body: the runbook as <c>Runbook_id</c>, capitalized, as the table and examples write it.</summary>
internal sealed record ScheduleRequest(
    [property: JsonPropertyName("Runbook_id")] string? RunbookId,
    [property: JsonPropertyName("ticket_id")] string? TicketId,
    [property: JsonPropertyName("execution_time")] string ExecutionTime,
    [property: JsonPropertyName("do_not_execute_after")] string DoNotExecuteAfter);

internal sealed class ScheduleEnvelope : NetBrainEnvelope
{
    [JsonPropertyName("runbook_id")]
    public string? RunbookId { get; set; }

    [JsonPropertyName("scheduled_task_id")]
    public string? ScheduledTaskId { get; set; }

    public string? Scheduler { get; set; }

    [JsonPropertyName("scheduled_task_status")]
    public string? ScheduledTaskStatus { get; set; }

    [JsonPropertyName("execution_time")]
    public string? ExecutionTime { get; set; }

    [JsonPropertyName("do_not_execute_after")]
    public string? DoNotExecuteAfter { get; set; }

    public string? Status { get; set; }

    public NetBrainChangeSchedule ToSchedule() => new()
    {
        RunbookId = RunbookId,
        ScheduledTaskId = ScheduledTaskId,
        Scheduler = Scheduler,
        ScheduledTaskStatus = ScheduledTaskStatus,
        ExecutionTime = NetBrainValues.Moment(ExecutionTime),
        DoNotExecuteAfter = NetBrainValues.Moment(DoNotExecuteAfter),
        Status = Status,
        Extra = Rest,
    };
}

internal sealed record ChangeTaskRequest(
    string Name,
    string? RunbookTemplate,
    string? MapPath,
    bool? CreateIncident,
    IReadOnlyList<ChangeNodeRequest> DefineChangeNodes,
    TemplateVarsRequest? TemplateVars);

internal sealed record ChangeNodeRequest(string? NodeName, string? Configlet, string? ConfigletTemplate, string? Rollback, string? RollbackTemplate, IReadOnlyList<string> Devices);

internal sealed record TemplateVarsRequest(IReadOnlyList<NetBrainTemplateVariable>? SingleVars, IReadOnlyList<NetBrainTemplateTable>? TableVars);

internal sealed class ChangeTaskCreatedEnvelope : NetBrainEnvelope
{
    public string? RunbookId { get; set; }

    public string? RunbookUrl { get; set; }
}

/// <summary>Execute's body: the time to live as <c>ttl-in-minutes</c>, hyphenated, as NetBrain names it.</summary>
internal sealed record ExecuteChangeRequest(string RunbookId, [property: JsonPropertyName("ttl-in-minutes")] int? TtlInMinutes);

internal sealed class ExecuteChangeEnvelope : NetBrainEnvelope
{
    public string? TaskId { get; set; }
}

internal sealed class ChangeStatusEnvelope : NetBrainEnvelope
{
    public NetBrainChangeExecutionStatus? TaskStatus { get; set; }

    public List<NodeExecutionWire>? ExecutionStatus { get; set; }
}

internal sealed class NodeExecutionWire
{
    public string? NodeName { get; set; }

    public NetBrainChangeNodeStatus? Status { get; set; }

    /// <summary>An object of 0 and 1 in the example; the table calls it a list (docs/upstream-defects.md, NB-API-073).</summary>
    public JsonElement? ExecutionSummary { get; set; }

    public NetBrainChangeNodeExecution ToExecution()
    {
        JsonElement summary = ExecutionSummary is { ValueKind: JsonValueKind.Array } list && list.GetArrayLength() > 0 ? list[0] : ExecutionSummary ?? default;
        return new()
        {
            NodeName = NodeName ?? string.Empty,
            Status = Status,
            Executed = Flag(summary, "executed"),
            ChangesSucceeded = Flag(summary, "changesSucceeded"),
            ChangesFailed = Flag(summary, "changesFailed"),
            RollbacksSucceeded = Flag(summary, "rollbacksSucceeded"),
            RollbacksFailed = Flag(summary, "rollbacksFailed"),
        };
    }

    private static bool? Flag(JsonElement summary, string name)
    {
        if (summary.ValueKind != JsonValueKind.Object) return null;
        foreach (JsonProperty p in summary.EnumerateObject())
        {
            if (!string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)) continue;
            return p.Value.ValueKind switch
            {
                JsonValueKind.Number => p.Value.GetInt32() != 0,
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => null,
            };
        }
        return null;
    }
}

internal sealed class ChangeTaskEnvelope : NetBrainEnvelope
{
    public string? RunbookId { get; set; }

    public string? RunbookName { get; set; }

    public int? Status { get; set; }

    public string? Creator { get; set; }

    public string? Approver { get; set; }

    public string? Executor { get; set; }

    public string? TaskId { get; set; }

    public NetBrainChangeTask ToTask() => new()
    {
        RunbookId = RunbookId ?? string.Empty,
        RunbookName = RunbookName,
        Status = Status,
        Creator = Creator,
        Approver = Approver,
        Executor = Executor,
        TaskId = string.IsNullOrEmpty(TaskId) ? null : TaskId,
        Extra = Rest,
    };
}
