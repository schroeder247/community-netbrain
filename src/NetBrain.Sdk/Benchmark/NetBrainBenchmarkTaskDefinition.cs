// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Discovery;

namespace Community.NetBrain.Benchmark;

/// <summary>
/// Represents a benchmark task to create or change. Creating one needs <see cref="Schedule"/> and <see cref="Scope"/>;
/// a change sends only what is set and NetBrain keeps the rest (R10.1 and later; 8.x needs the start date, the schedule
/// and the scope on every change). Every member left <see langword="null"/> is not sent.
/// </summary>
public sealed record NetBrainBenchmarkTaskDefinition
{
    /// <summary>Gets the task name, unique system-wide.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the first day it may run; NetBrain takes today when <see langword="null"/>.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets when it runs: the same schedule a discovery task takes, in the server's time zone.</summary>
    public NetBrainDiscoverySchedule? Schedule { get; init; }

    /// <summary>Gets the devices it covers.</summary>
    public NetBrainBenchmarkScope? Scope { get; init; }

    /// <summary>Gets how long it may retrieve data before it stops (sent in whole minutes).</summary>
    public TimeSpan? TimeLimit { get; init; }

    /// <summary>Gets customized CLI commands whose output it retrieves, such as <c>show version</c>.</summary>
    public IReadOnlyList<string>? CliCommands { get; init; }

    /// <summary>Gets whether it builds the IPv4 layer 3 topology.</summary>
    public bool? BuildIpv4Layer3Topology { get; init; }

    /// <summary>Gets whether it builds the IPv6 layer 3 topology.</summary>
    public bool? BuildIpv6Layer3Topology { get; init; }

    /// <summary>Gets whether it builds the layer 2 topology.</summary>
    public bool? BuildLayer2Topology { get; init; }

    /// <summary>Gets whether it builds the IPsec VPN topology.</summary>
    public bool? BuildIpsecVpnTopology { get; init; }

    /// <summary>Gets whether it recalculates dynamic device groups.</summary>
    public bool? RecalculateDynamicDeviceGroups { get; init; }

    /// <summary>Gets whether it rebuilds sites.</summary>
    public bool? RecalculateSites { get; init; }

    /// <summary>Gets whether it recalculates MPLS virtual route tables.</summary>
    public bool? RecalculateMplsVirtualRouteTables { get; init; }

    /// <summary>Gets whether it builds the default device data view.</summary>
    public bool? BuildDefaultDeviceDataView { get; init; }

    /// <summary>Gets whether the task is enabled; NetBrain enables a new task when <see langword="null"/>.</summary>
    public bool? Enabled { get; init; }

    /// <summary>
    /// Gets the built-in live data it retrieves (R13), such as <c>config</c>, <c>routingTable</c>, <c>arpTable</c>,
    /// <c>macTable</c>, <c>cdpTable</c>, <c>stpTable</c>, <c>inventoryInfo</c> or an NCT table's name. NetBrain does not check
    /// the names; a change replaces the task's whole selection, so list <c>config</c> to keep the configuration file.
    /// </summary>
    public IReadOnlyList<string>? RetrieveData { get; init; }

    /// <summary>Gets the Analysis Plugins it runs, by stage (R13); a change replaces the task's whole plugin set.</summary>
    public IReadOnlyList<NetBrainBenchmarkPluginStage>? PluginStages { get; init; }
}
