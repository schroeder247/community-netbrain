// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Net.Sockets;
using Community.NetBrain.Http.Wire;
using Community.NetBrain.Paths;

namespace Community.NetBrain.Triggers;

/// <summary>Represents a map of the path between two devices (mode 3, <c>map_path_para</c>).</summary>
/// <remarks>
/// NetBrain's tables call the ports strings and the protocol a string or an integer (R13/Trigger Diagnosis API/Trigger
/// Diagnosis API.md:56 and :63, Trigger Map API -- Open Path Map.md:49); its examples send numbers (Trigger Diagnosis
/// API.md:237 and :242), and so does this type.
/// </remarks>
public sealed record NetBrainTriggerPathMap : NetBrainTriggerMap
{
    /// <summary>Gets the source: a device's name or an address.</summary>
    public required string Source { get; init => field = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Name the source.", nameof(Source)); }

    /// <summary>Gets the destination: a device's name or an address.</summary>
    public required string Destination { get; init => field = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Name the destination.", nameof(Destination)); }

    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.Path;

    /// <summary>Gets the address of the source's gateway interface, as in R13/Trigger Diagnosis API/Trigger Diagnosis API.md:756.</summary>
    public IPAddress? SourceGateway { get; init; }

    /// <summary>Gets the source's gateway device.</summary>
    public string? SourceGatewayDevice { get; init; }

    /// <summary>Gets the source's gateway interface.</summary>
    public string? SourceGatewayInterface { get; init; }

    /// <summary>Gets the source port.</summary>
    public int? SourcePort { get; init; }

    /// <summary>Gets the address of the destination's gateway interface.</summary>
    public IPAddress? DestinationGateway { get; init; }

    /// <summary>Gets the destination's gateway device.</summary>
    public string? DestinationGatewayDevice { get; init; }

    /// <summary>Gets the destination's gateway interface.</summary>
    public string? DestinationGatewayInterface { get; init; }

    /// <summary>Gets the destination port.</summary>
    public int? DestinationPort { get; init; }

    /// <summary>Gets which way the path is followed; NetBrain needs one, so it is one way unless set.</summary>
    public NetBrainTriggerPathDirection Direction { get; init; } = NetBrainTriggerPathDirection.OneWay;

    /// <summary>Gets the IP protocol; NetBrain needs one, so it is <see cref="ProtocolType.IPv4"/> (4) unless set.</summary>
    public ProtocolType Protocol { get; init; } = ProtocolType.IPv4;

    /// <summary>Gets the protocol's name, as NetBrain lists it.</summary>
    public string? ProtocolName { get; init; }

    /// <summary>Gets the id of the path analysis set.</summary>
    public string? PathAnalysisSet { get; init; }

    /// <summary>Gets the name of the path analysis set.</summary>
    public string? PathAnalysisSetName { get; init; }

    /// <summary>Gets NetBrain's <c>isLiveUseBaseLineConfig</c>, which its pages describe only as choosing between live and baseline data.</summary>
    public bool? LiveUsesBaselineConfig { get; init; }

    /// <summary>Gets the routing scheme.</summary>
    public NetBrainRoutingScheme? RoutingScheme { get; init; }

    /// <summary>Gets the group the path is for.</summary>
    public string? Group { get; init; }

    /// <summary>Gets the advanced path settings (<c>advancedOption</c>).</summary>
    public NetBrainPathOptions? Options { get; init; }

    /// <summary>Gets which data the path runs on.</summary>
    public NetBrainTriggerDataSource? DataSource { get; init; }

    internal override TriggerMapWire ToWire()
    {
        NetBrainPathsClient.CheckPort(SourcePort, nameof(SourcePort));
        NetBrainPathsClient.CheckPort(DestinationPort, nameof(DestinationPort));
        if (Direction is NetBrainTriggerPathDirection.None) throw new ArgumentOutOfRangeException(nameof(Direction), Direction, "NetBrain needs a direction.");
        return new()
        {
            MapCreateMode = (int)Mode,
            PathPara = new TriggerPathParaWire(TriggerRunRequest.Named(Source, nameof(Source)), TriggerRunRequest.Named(Destination, nameof(Destination)))
            {
                SourceGateway = SourceGateway?.ToString(),
                SourceGatewayDevice = SourceGatewayDevice,
                SourceGatewayInterface = SourceGatewayInterface,
                SourcePort = SourcePort,
                DestinationGateway = DestinationGateway?.ToString(),
                DestinationGatewayDevice = DestinationGatewayDevice,
                DestinationGatewayInterface = DestinationGatewayInterface,
                DestinationPort = DestinationPort,
                Direction = (int)Direction,
                Protocol = (int)Protocol,
                ProtocolName = ProtocolName,
                PathAnalysisSet = PathAnalysisSet,
                PathAnalysisSetName = PathAnalysisSetName,
                IsLiveUseBaseLineConfig = LiveUsesBaselineConfig,
                RoutingScheme = (int?)RoutingScheme,
                Group = Group,
                AdvancedOption = Options,
                DataSource = DataSource is null ? null : TriggerDataSourceWire.From(DataSource),
            },
        };
    }
}
