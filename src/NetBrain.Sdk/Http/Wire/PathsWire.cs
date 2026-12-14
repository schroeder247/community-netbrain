// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Paths;

namespace Community.NetBrain.Http.Wire;

internal sealed class GatewaysEnvelope : NetBrainEnvelope
{
    public List<NetBrainPathGateway>? GatewayList { get; set; }
}

internal sealed class PathTaskEnvelope : NetBrainEnvelope
{
    [JsonPropertyName("taskID")]
    public string? TaskId { get; set; }
}

internal sealed class PathStatusEnvelope : NetBrainEnvelope
{
    public PathStatusWire? Result { get; set; }
}

internal sealed class PathStatusWire
{
    public int? ResultCode { get; set; }

    public string? ResultDescription { get; set; }
}

internal sealed class PathResultEnvelope : NetBrainEnvelope
{
    public List<NetBrainPathHop>? HopList { get; set; }
}

internal sealed class PathOverviewEnvelope : NetBrainEnvelope
{
    [JsonPropertyName("path_overview")]
    public List<NetBrainPathOverview>? PathOverview { get; set; }
}

internal sealed class PathStopEnvelope : NetBrainEnvelope
{
    public bool? Result { get; set; }
}

internal sealed class SavedPathsEnvelope : NetBrainEnvelope
{
    public List<NetBrainSavedPath>? Paths { get; set; }
}

/// <summary>Calculate Path's body from R10.1: the gateway goes back as the server resolved it.</summary>
internal sealed record CalculatePathRequest(
    [property: JsonPropertyName("sourceIP")] string SourceIp,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.Never)] int? SourcePort,
    NetBrainPathGateway SourceGateway,
    [property: JsonPropertyName("destIP")] string DestinationIp,
    [property: JsonPropertyName("destPort"), JsonIgnore(Condition = JsonIgnoreCondition.Never)] int? DestinationPort,
    int Protocol,
    bool IsLive,
    NetBrainPathOptions? Advanced,
    int? RoutingScheme,
    string? Group);

/// <summary>Calculate Path's body in NetBrain 7.x and 8.x: the gateway as three flat fields, and the path type.</summary>
internal sealed record CalculatePathV8Request(
    [property: JsonPropertyName("sourceIP")] string SourceIp,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.Never)] int? SourcePort,
    [property: JsonPropertyName("sourceGwIP")] string SourceGatewayIp,
    [property: JsonPropertyName("sourceGwDev")] string SourceGatewayDevice,
    [property: JsonPropertyName("sourceGwIntf")] string SourceGatewayInterface,
    [property: JsonPropertyName("destIP")] string DestinationIp,
    [property: JsonPropertyName("destPort"), JsonIgnore(Condition = JsonIgnoreCondition.Never)] int? DestinationPort,
    int PathAnalysisSet,
    int Protocol,
    int IsLive);
