// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Aam;

/// <summary>An application path to add or update: its name, source and destination, and how to calculate it.</summary>
public sealed record NetBrainAamPathDefinition
{
    /// <summary>Gets the path's name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the source: a device or an address.</summary>
    public required string Source { get; init; }

    /// <summary>Gets the destination: a device or an address (<c>dest</c>).</summary>
    [JsonPropertyName("dest")]
    public required string Destination { get; init; }

    /// <summary>Gets the source port, needed for TCP and UDP.</summary>
    [JsonConverter(typeof(TextOrNumberConverter))]
    public string? SourcePort { get; init; }

    /// <summary>Gets the destination port (<c>destPort</c>).</summary>
    [JsonPropertyName("destPort")]
    [JsonConverter(typeof(TextOrNumberConverter))]
    public string? DestinationPort { get; init; }

    /// <summary>Gets the protocol, such as <c>IPv4</c>; NetBrain's default (<c>IP</c>) when <see langword="null"/> (<c>protocolKeyWord</c>).</summary>
    [JsonPropertyName("protocolKeyWord")]
    public string? ProtocolKeyword { get; init; }

    /// <summary>Gets how the path is routed; unicast when <see langword="null"/>.</summary>
    public NetBrainAamRoutingScheme? RoutingScheme { get; init; }

    /// <summary>Gets the multicast group, for a multicast path.</summary>
    public string? Group { get; init; }

    /// <summary>Gets whether live calculation uses the baseline configuration (<c>isLiveUseBaseLineConfig</c>, sent by the examples only).</summary>
    [JsonPropertyName("isLiveUseBaseLineConfig")]
    public bool? LiveUsesBaselineConfig { get; init; }

    /// <summary>Gets the advanced options (<c>advancedOption</c>).</summary>
    [JsonPropertyName("advancedOption")]
    public NetBrainAamPathOptions? Options { get; init; }
}
