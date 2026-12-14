// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Benchmark;

/// <summary>Which devices of a benchmark run's result to list. Leave a property unset for all.</summary>
/// <example>
/// <code>
/// var failed = await r11.Benchmark.ListResultDevicesAsync("Basic System Benchmark",
///     new() { Filter = NetBrainBenchmarkResultFilter.RetrievalFailed, ExcludeDeviceGroup = "Public/Lab" });
/// </code>
/// </example>
public sealed record NetBrainBenchmarkResultQuery
{
    /// <summary>Gets the run; the task's last run when <see langword="null"/>.</summary>
    public string? RunId { get; init; }

    /// <summary>Gets which devices; all of the run's devices by default.</summary>
    public NetBrainBenchmarkResultFilter Filter { get; init; } = NetBrainBenchmarkResultFilter.AllDevices;

    /// <summary>Gets a device group (its full path) to keep to; not with <see cref="ExcludeDeviceGroup"/>.</summary>
    public string? IncludeDeviceGroup { get; init; }

    /// <summary>Gets a device group (its full path) to leave out; not with <see cref="IncludeDeviceGroup"/>.</summary>
    public string? ExcludeDeviceGroup { get; init; }
}
