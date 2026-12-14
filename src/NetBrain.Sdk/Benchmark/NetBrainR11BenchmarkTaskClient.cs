// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Benchmark;

/// <summary>
/// One benchmark task of R10.1 and later: what <see cref="NetBrainR11BenchmarkClient"/>'s indexer answers, with the
/// results of a run device by device.
/// </summary>
/// <example>
/// <code>
/// NetBrainR11BenchmarkTaskClient nightly = r11.Benchmark["Nightly"];
/// IReadOnlyList&lt;string&gt; failed = await nightly.GetResultDevicesAsync(filter: NetBrainBenchmarkResultFilter.RetrievalFailed);
/// </code>
/// </example>
public class NetBrainR11BenchmarkTaskClient : NetBrainBenchmarkTaskClient
{
    private readonly NetBrainR11BenchmarkClient? _benchmark;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainR11BenchmarkTaskClient()
    {
    }

    internal NetBrainR11BenchmarkTaskClient(NetBrainR11BenchmarkClient benchmark, string name)
        : base(benchmark, name)
    {
        _benchmark = benchmark;
    }

    private NetBrainR11BenchmarkClient Benchmark =>
        _benchmark ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    /// <summary>Answers the devices of a run's result that a filter selects.</summary>
    /// <param name="runId">The run, or <see langword="null"/> for the task's last run.</param>
    /// <param name="filter">Which devices.</param>
    /// <param name="includeDeviceGroup">Only the devices of this group (its full path).</param>
    /// <param name="excludeDeviceGroup">Not the devices of this group (its full path); not with <paramref name="includeDeviceGroup"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The devices' hostnames.</returns>
    public virtual Task<IReadOnlyList<string>> GetResultDevicesAsync(string? runId = null, NetBrainBenchmarkResultFilter filter = NetBrainBenchmarkResultFilter.AllDevices,
        string? includeDeviceGroup = null, string? excludeDeviceGroup = null, CancellationToken cancellationToken = default) =>
        Benchmark.GetResultDevicesAsync(Name, runId, filter, includeDeviceGroup, excludeDeviceGroup, cancellationToken);

    /// <summary>Answers how a run went for each of some devices.</summary>
    /// <param name="devices">The devices' hostnames, as <see cref="GetResultDevicesAsync"/> answers them.</param>
    /// <param name="runId">The run, or <see langword="null"/> for the task's last run.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One result per device.</returns>
    public virtual Task<IReadOnlyList<NetBrainBenchmarkDeviceResult>> GetResultDetailsAsync(IReadOnlyList<string> devices, string? runId = null, CancellationToken cancellationToken = default) =>
        Benchmark.GetResultDetailsAsync(Name, devices, runId, cancellationToken);
}
