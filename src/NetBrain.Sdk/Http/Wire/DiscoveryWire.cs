// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json.Serialization;
using Community.NetBrain.Discovery;

namespace Community.NetBrain.Http.Wire;

internal sealed class DiscoveryTasksEnvelope : NetBrainEnvelope
{
    public List<NetBrainDiscoveryTask>? Tasks { get; set; }
}

internal sealed record SeedsRequest(IReadOnlyList<NetBrainDiscoverySeed> Seeds);

internal sealed class SeedsEnvelope : NetBrainEnvelope
{
    [JsonPropertyName("IPs")]
    public List<string>? Ips { get; set; }
}

internal sealed class TaskStatusEnvelope : NetBrainEnvelope
{
    public int? TaskStatus { get; set; }
}

internal sealed class DiscoveryResultsEnvelope : NetBrainEnvelope
{
    public List<NetBrainDiscoveryResult>? Devices { get; set; }
}

internal sealed class LiveLogsEnvelope : NetBrainEnvelope
{
    public List<NetBrainDiscoveryLiveLog>? LiveLogs { get; set; }
}

internal sealed class TaskCreatedEnvelope : NetBrainEnvelope
{
    [JsonPropertyName("taskID")]
    public string? TaskId { get; set; }
}

/// <summary>A schedule as NetBrain's examples write it: every key present, empty where it does not apply.</summary>
internal sealed record ScheduleWire(
    string Frequency,
    string Interval,
    IReadOnlyList<string> StartTime,
    IReadOnlyList<int> Weekday,
    string DayOfMonth,
    IReadOnlyList<int> Months)
{
    public static ScheduleWire From(NetBrainDiscoverySchedule schedule) => new(
        schedule.Frequency switch
        {
            NetBrainDiscoveryFrequency.Once => "once",
            NetBrainDiscoveryFrequency.Hourly => "hourly",
            NetBrainDiscoveryFrequency.Daily => "daily",
            NetBrainDiscoveryFrequency.Weekly => "weekly",
            NetBrainDiscoveryFrequency.Monthly => "monthly",
            _ => throw new ArgumentOutOfRangeException(nameof(schedule), schedule.Frequency, "Not a discovery frequency."),
        },
        schedule.Interval?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
        [.. schedule.StartTimes.Select(t => t.ToString("HH':'mm':'ss", CultureInfo.InvariantCulture))],
        [.. schedule.Weekdays.Select(d => (int)d)],
        schedule.DayOfMonth?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
        schedule.Months);
}

internal sealed record DiscoveryTaskRequest(
    string TaskName,
    string? NewTaskName,
    string? Description,
    string StartDate,
    string EndDate,
    ScheduleWire Schedule,
    bool? IsEnable,
    [property: JsonPropertyName("fsOrFSGNames")] IReadOnlyList<string>? FrontServers)
{
    public static DiscoveryTaskRequest From(NetBrainDiscoveryTaskDefinition task, string? newName) => new(
        task.Name,
        newName,
        task.Description,
        task.StartDate.ToString("yyyy'-'MM'-'dd", CultureInfo.InvariantCulture),
        task.EndDate.ToString("yyyy'-'MM'-'dd", CultureInfo.InvariantCulture),
        ScheduleWire.From(task.Schedule),
        task.Enabled,
        task.FrontServers);
}
