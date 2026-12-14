// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json.Serialization;
using Community.NetBrain.Discovery;

namespace Community.NetBrain.Http.Wire;

internal sealed class DiscoveryTasksEnvelope : NetBrainEnvelope
{
    public List<NetBrainDiscoveryTask>? Tasks { get; set; }
}

internal sealed record SeedsRequest(IReadOnlyList<SeedWire> Seeds);

/// <summary>
/// A seed as Add Seed IPs takes it. Up to R12.1 the front server is <c>frontServerOrGroupAlias</c>; R12.3 renamed it
/// <c>frontServerOrGroupId</c> (docs/upstream-defects.md, NB-API-085). The R12 family spans both, so it sends both.
/// </summary>
internal sealed record SeedWire(
    [property: JsonPropertyName("mgmtIP")] string ManagementIp,
    NetBrainCliType? CliType,
    [property: JsonPropertyName("username")] string? UserName,
    string? Password,
    [property: JsonPropertyName("privilegeUsername")] string? PrivilegeUserName,
    string? PrivilegePassword,
    bool? DesignatedCredentials,
    [property: JsonPropertyName("snmpCommunityString")] string? SnmpCommunity,
    [property: JsonPropertyName("frontServerOrGroupAlias")] string? FrontServerOrGroupAlias,
    [property: JsonPropertyName("frontServerOrGroupId")] string? FrontServerOrGroupId)
{
    public static SeedWire From(NetBrainDiscoverySeed seed, NetBrainServiceVersion? family) => new(
        seed.ManagementIp, seed.CliType, seed.UserName, seed.Password, seed.PrivilegeUserName, seed.PrivilegePassword,
        seed.DesignatedCredentials, seed.SnmpCommunity,
        family is NetBrainServiceVersion.R13 ? null : seed.FrontServerOrGroupId,
        family is NetBrainServiceVersion.V8 or NetBrainServiceVersion.R11 ? null : seed.FrontServerOrGroupId);
}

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
        schedule.Frequency.ToString(),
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
