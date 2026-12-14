// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Benchmark;

/// <summary>The benchmark calls of R10.1 and later: the core's, with the results of a run device by device. R10.0a documents those too, as part of the 8.x family: reach them there with
/// <see cref="Services.NetBrainService.SendAsync"/>.</summary>
public class NetBrainR11BenchmarkClient : NetBrainBenchmarkClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR11BenchmarkClient()
    {
    }

    internal NetBrainR11BenchmarkClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <summary>Gets a handle on the benchmark task named <paramref name="task"/>, with its run results; no call is made until one of its methods is.</summary>
    /// <param name="task">The task's name.</param>
    /// <returns>The handle.</returns>
    public override NetBrainR11BenchmarkTaskClient this[string task]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(task);
            return new NetBrainR11BenchmarkTaskClient(this, task);
        }
    }

    /// <summary>Answers the devices of a run's result that a filter selects (<c>POST /V1/CMDB/Benchmark/Result/DeviceList</c>).</summary>
    /// <param name="task">The task's name.</param>
    /// <param name="runId">The run, or <see langword="null"/> for the task's last run.</param>
    /// <param name="filter">Which devices.</param>
    /// <param name="includeDeviceGroup">Only the devices of this group (its full path).</param>
    /// <param name="excludeDeviceGroup">Not the devices of this group (its full path); not with <paramref name="includeDeviceGroup"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The devices' hostnames.</returns>
    public virtual Task<IReadOnlyList<string>> GetResultDevicesAsync(string task, string? runId = null, NetBrainBenchmarkResultFilter filter = NetBrainBenchmarkResultFilter.AllDevices,
        string? includeDeviceGroup = null, string? excludeDeviceGroup = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        if (!string.IsNullOrWhiteSpace(includeDeviceGroup) && !string.IsNullOrWhiteSpace(excludeDeviceGroup))
            throw new ArgumentException("NetBrain takes a group to include or a group to exclude, not both.", nameof(excludeDeviceGroup));
        BenchmarkDeviceListRequest body = new(task, Blank(runId), (int)filter, Blank(includeDeviceGroup), Blank(excludeDeviceGroup));
        return Transport.SendAsync(NetBrainRequest.Post("/V1/CMDB/Benchmark/Result/DeviceList").Body(body, DeviceDataJsonContext.Default.BenchmarkDeviceListRequest),
            DeviceDataJsonContext.Default.BenchmarkDeviceListEnvelope, static reply => (IReadOnlyList<string>)(reply.Devices ?? []), cancellationToken);
    }

    /// <summary>Answers how a run went for each of some devices (<c>POST /V1/CMDB/Benchmark/Result/DeviceInfo</c>).</summary>
    /// <param name="task">The task's name.</param>
    /// <param name="devices">The devices' hostnames, as <see cref="GetResultDevicesAsync"/> answers them.</param>
    /// <param name="runId">The run, or <see langword="null"/> for the task's last run.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One result per device.</returns>
    public virtual Task<IReadOnlyList<NetBrainBenchmarkDeviceResult>> GetResultDetailsAsync(string task, IReadOnlyList<string> devices, string? runId = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        ArgumentNullException.ThrowIfNull(devices);
        if (devices.Count == 0) throw new ArgumentException("Name at least one device.", nameof(devices));
        BenchmarkDeviceInfoRequest body = new(task, Blank(runId), devices);
        return Transport.SendAsync(NetBrainRequest.Post("/V1/CMDB/Benchmark/Result/DeviceInfo").Body(body, DeviceDataJsonContext.Default.BenchmarkDeviceInfoRequest),
            DeviceDataJsonContext.Default.BenchmarkDeviceInfoEnvelope, static reply => (IReadOnlyList<NetBrainBenchmarkDeviceResult>)(reply.DeviceInfos ?? []), cancellationToken);
    }

    private static string? Blank(string? text) => string.IsNullOrWhiteSpace(text) ? null : text;
}
