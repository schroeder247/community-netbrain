// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Benchmark;
using Community.NetBrain.Discovery;
using Community.NetBrain.Sites;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// The parameters New-NBBenchmarkTask and Set-NBBenchmarkTask share. A switch counts only when given, so
/// <c>-BuildL2Topology:$false</c> turns a setting off and leaving it out keeps NetBrain's value.
/// </summary>
public abstract class NetBrainBenchmarkTaskCmdlet : NetBrainServerCmdlet
{
    private protected NetBrainBenchmarkTaskCmdlet()
    {
    }

    /// <summary><para type="description">The task name.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("Task", "TaskName")]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The first day it may run.</para></summary>
    [Parameter]
    public DateTime? StartDate { get; set; }

    /// <summary><para type="description">The description.</para></summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary><para type="description">Covers these device groups (full paths starting Public/, Private/ or System/).</para></summary>
    [Parameter]
    public string[]? DeviceGroup { get; set; }

    /// <summary><para type="description">Covers these sites (full paths).</para></summary>
    [Parameter]
    public NetBrainSitePath[]? Site { get; set; }

    /// <summary><para type="description">How long it may retrieve data before it stops: 90m, 2h or 01:30:00, or a number of minutes; sent in whole minutes.</para></summary>
    [Parameter]
    [Alias("TimeLimitMinutes")]
    [NetBrainDurationTransformation(60)]
    [NetBrainDurationRange(1, 31536000)]
    public TimeSpan? TimeLimit { get; set; }

    /// <summary><para type="description">Customized CLI commands whose output it retrieves.</para></summary>
    [Parameter]
    public string[]? CliCommand { get; set; }

    /// <summary><para type="description">Builds the IPv4 layer 3 topology.</para></summary>
    [Parameter]
    public SwitchParameter BuildIpv4L3Topology { get; set; }

    /// <summary><para type="description">Builds the IPv6 layer 3 topology.</para></summary>
    [Parameter]
    public SwitchParameter BuildIpv6L3Topology { get; set; }

    /// <summary><para type="description">Builds the layer 2 topology.</para></summary>
    [Parameter]
    public SwitchParameter BuildL2Topology { get; set; }

    /// <summary><para type="description">Builds the IPsec VPN topology.</para></summary>
    [Parameter]
    public SwitchParameter BuildIpsecVpnTopology { get; set; }

    /// <summary><para type="description">Recalculates dynamic device groups.</para></summary>
    [Parameter]
    public SwitchParameter RecalculateDynamicDeviceGroup { get; set; }

    /// <summary><para type="description">Rebuilds sites.</para></summary>
    [Parameter]
    public SwitchParameter RecalculateSite { get; set; }

    /// <summary><para type="description">Recalculates MPLS virtual route tables.</para></summary>
    [Parameter]
    public SwitchParameter RecalculateMplsVirtualRouteTable { get; set; }

    /// <summary><para type="description">Builds the default device data view.</para></summary>
    [Parameter]
    public SwitchParameter BuildDefaultDeviceDataView { get; set; }

    /// <summary><para type="description">Enables the task; -Enabled:$false disables it.</para></summary>
    [Parameter]
    public SwitchParameter Enabled { get; set; }

    /// <summary><para type="description">The built-in live data it retrieves, such as config, routingTable, arpTable (R13); list config to keep the configuration file.</para></summary>
    [Parameter]
    public string[]? RetrieveData { get; set; }

    /// <summary><para type="description">The Analysis Plugins it runs, by stage (R13): [Community.NetBrain.Benchmark.NetBrainBenchmarkPluginStage] objects.</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainBenchmarkPluginStage))]
    public NetBrainBenchmarkPluginStage[]? PluginStage { get; set; }

    /// <summary>Answers the task the parameters describe, with <paramref name="schedule"/>.</summary>
    private protected NetBrainBenchmarkTaskDefinition Definition(NetBrainDiscoverySchedule? schedule) => new()
    {
        Name = Name,
        Description = Description,
        StartDate = StartDate is { } start ? DateOnly.FromDateTime(start) : null,
        Schedule = schedule,
        Scope = Scope(),
        TimeLimit = TimeLimit,
        CliCommands = CliCommand,
        BuildIpv4Layer3Topology = Flag(nameof(BuildIpv4L3Topology), BuildIpv4L3Topology),
        BuildIpv6Layer3Topology = Flag(nameof(BuildIpv6L3Topology), BuildIpv6L3Topology),
        BuildLayer2Topology = Flag(nameof(BuildL2Topology), BuildL2Topology),
        BuildIpsecVpnTopology = Flag(nameof(BuildIpsecVpnTopology), BuildIpsecVpnTopology),
        RecalculateDynamicDeviceGroups = Flag(nameof(RecalculateDynamicDeviceGroup), RecalculateDynamicDeviceGroup),
        RecalculateSites = Flag(nameof(RecalculateSite), RecalculateSite),
        RecalculateMplsVirtualRouteTables = Flag(nameof(RecalculateMplsVirtualRouteTable), RecalculateMplsVirtualRouteTable),
        BuildDefaultDeviceDataView = Flag(nameof(BuildDefaultDeviceDataView), BuildDefaultDeviceDataView),
        Enabled = Flag(nameof(Enabled), Enabled),
        RetrieveData = RetrieveData,
        PluginStages = PluginStage,
    };

    /// <summary>Answers the scope the parameters name: groups, sites, or <see langword="null"/> when neither is given.</summary>
    private protected virtual NetBrainBenchmarkScope? Scope() => (DeviceGroup, Site) switch
    {
        ({ Length: > 0 }, { Length: > 0 }) => throw new PSArgumentException("A benchmark task covers device groups or sites, not both."),
        ({ Length: > 0 } groups, _) => NetBrainBenchmarkScope.DeviceGroups(groups),
        (_, { Length: > 0 } sites) => NetBrainBenchmarkScope.Sites(sites),
        _ => null,
    };

    private bool? Flag(string parameter, SwitchParameter value) => MyInvocation.BoundParameters.ContainsKey(parameter) ? value.IsPresent : null;
}
