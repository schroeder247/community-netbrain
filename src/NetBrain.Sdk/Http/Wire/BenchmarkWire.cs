// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Benchmark;

namespace Community.NetBrain.Http.Wire;

internal sealed record BenchmarkScopeWire(string ScopeType, IReadOnlyList<string>? Scopes)
{
    public static BenchmarkScopeWire From(NetBrainBenchmarkScope scope) => scope.Type switch
    {
        NetBrainBenchmarkScopeType.AllDevices => new("all", null),
        NetBrainBenchmarkScopeType.DeviceGroups => new("deviceGroup", scope.Paths),
        NetBrainBenchmarkScopeType.Sites => new("site", scope.Paths),
        _ => throw new ArgumentOutOfRangeException(nameof(scope), scope.Type, "Not a benchmark scope."),
    };
}

internal sealed record BenchmarkPluginWire(string Path, string? Input, bool Enabled);

internal sealed record BenchmarkPluginStageWire(string ExecPoint, bool? IsParallel, IReadOnlyList<BenchmarkPluginWire> Plugins);

/// <summary>
/// A benchmark task as Add and Update Benchmark Task take it. The 8.x pages spell one flag <c>sRecalculateSite</c>; V8.02
/// and R10.1 onward spell it <c>isRecalculateSite</c>, which is sent to every family (docs/api-versions.md).
/// </summary>
internal sealed record BenchmarkTaskRequest(
    string TaskName,
    string? NewTaskName,
    string? Description,
    string? StartDate,
    ScheduleWire? Schedule,
    BenchmarkScopeWire? DeviceScope,
    string? LimitRunMins,
    IReadOnlyList<string>? CliCommands,
    IReadOnlyList<string>? RetrieveData,
    [property: JsonPropertyName("isBuildIPv4L3Topo")] bool? BuildIpv4Layer3Topology,
    [property: JsonPropertyName("isBuildIPv6L3Topo")] bool? BuildIpv6Layer3Topology,
    [property: JsonPropertyName("isBuildL2Topo")] bool? BuildLayer2Topology,
    [property: JsonPropertyName("isBuildIPsecVPNTopology")] bool? BuildIpsecVpnTopology,
    [property: JsonPropertyName("isRecalculateDynamicDeviceGroups")] bool? RecalculateDynamicDeviceGroups,
    [property: JsonPropertyName("isRecalculateSite")] bool? RecalculateSites,
    [property: JsonPropertyName("isRecalculateMPLSVirtualRouteTables")] bool? RecalculateMplsVirtualRouteTables,
    [property: JsonPropertyName("isbuildDefaultDeviceDataView")] bool? BuildDefaultDeviceDataView,
    [property: JsonPropertyName("isEnable")] bool? Enabled,
    IReadOnlyList<BenchmarkPluginStageWire>? PluginExecPoints)
{
    /// <summary>Writes <paramref name="task"/>; the R13 fields only when <paramref name="withR13Fields"/>.</summary>
    public static BenchmarkTaskRequest From(NetBrainBenchmarkTaskDefinition task, string? newName, bool withR13Fields)
    {
        if (withR13Fields && task.PluginStages is { } checkedStages)
        {
            foreach (NetBrainBenchmarkPluginStage? stage in checkedStages)
            {
                if (stage is null || string.IsNullOrWhiteSpace(stage.ExecutionPoint) || stage.Plugins is not { Count: > 0 })
                    throw new ArgumentException("Every plugin stage needs its ExecutionPoint and at least one plugin.", nameof(task));
                if (stage.Plugins.Any(static p => string.IsNullOrWhiteSpace(p?.Path)))
                    throw new ArgumentException("Every plugin of a stage needs its Path.", nameof(task));
            }
        }
        return Create(task, newName, withR13Fields);
    }

    private static BenchmarkTaskRequest Create(NetBrainBenchmarkTaskDefinition task, string? newName, bool withR13Fields) => new(
        task.Name,
        newName,
        task.Description,
        task.StartDate?.ToString("yyyy'-'MM'-'dd", CultureInfo.InvariantCulture),
        task.Schedule is null ? null : ScheduleWire.From(task.Schedule),
        task.Scope is null ? null : BenchmarkScopeWire.From(task.Scope),
        task.TimeLimit is { } limit ? NetBrainValues.WholeMinutes(limit).ToString(CultureInfo.InvariantCulture) : null,
        task.CliCommands,
        withR13Fields ? task.RetrieveData : null,
        task.BuildIpv4Layer3Topology,
        task.BuildIpv6Layer3Topology,
        task.BuildLayer2Topology,
        task.BuildIpsecVpnTopology,
        task.RecalculateDynamicDeviceGroups,
        task.RecalculateSites,
        task.RecalculateMplsVirtualRouteTables,
        task.BuildDefaultDeviceDataView,
        task.Enabled,
        withR13Fields && task.PluginStages is { } stages
            ? [.. stages.Select(s => new BenchmarkPluginStageWire(s.ExecutionPoint, s.RunInParallel, [.. s.Plugins.Select(p => new BenchmarkPluginWire(p.Path, p.Input, p.Enabled))]))]
            : null);
}

internal sealed class BenchmarkRunWire
{
    public string? RunId { get; set; }

    public string? StartTime { get; set; }

    public string? EndTime { get; set; }

    public int? Status { get; set; }

    public bool? IsFinished { get; set; }

    public bool? IsStopByUser { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Rest { get; set; }

    public NetBrainBenchmarkRun ToRun() => new()
    {
        RunId = RunId ?? string.Empty,
        StartTime = NetBrainValues.Moment(StartTime),
        EndTime = NetBrainValues.Moment(EndTime),
        Status = (NetBrainBenchmarkTaskStatus)(Status ?? -1),
        IsCompleted = IsFinished ?? false,
        IsStoppedByUser = IsStopByUser ?? false,
        Extra = Rest,
    };
}

internal sealed class BenchmarkRunsEnvelope : NetBrainEnvelope
{
    public List<BenchmarkRunWire>? Runs { get; set; }
}

/// <summary>The device list request; NetBrain's table spells the run <c>RunId</c>, its samples <c>runId</c>, which is sent.</summary>
internal sealed record BenchmarkDeviceListRequest(string Task, string? RunId, int FilterBy, string? IncludeDeviceGroup, string? ExcludeDeviceGroup);

internal sealed class BenchmarkDeviceListEnvelope : NetBrainEnvelope
{
    public List<string>? Devices { get; set; }
}

internal sealed record BenchmarkDeviceInfoRequest(string Task, string? RunId, IReadOnlyList<string> Devices);

internal sealed class BenchmarkDeviceInfoEnvelope : NetBrainEnvelope
{
    public List<NetBrainBenchmarkDeviceResult>? DeviceInfos { get; set; }
}
