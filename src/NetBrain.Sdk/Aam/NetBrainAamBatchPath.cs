// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Aam;

/// <summary>Represents a path a batch added, with its application; golden path and verification state stay in <see cref="AdditionalProperties"/>.</summary>
public sealed record NetBrainAamBatchPath
{
    /// <summary>Gets the application's name (<c>aamName</c>).</summary>
    [JsonPropertyName("aamName")]
    public string? ApplicationName { get; init; }

    /// <summary>Gets the application's id (<c>aamId</c>).</summary>
    [JsonPropertyName("aamId")]
    public string? ApplicationId { get; init; }

    /// <summary>Gets the path's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the path's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the source's address.</summary>
    public string? SourceIp { get; init; }

    /// <summary>Gets the source's name.</summary>
    public string? SourceName { get; init; }

    /// <summary>Gets the destination's address (<c>destIp</c>).</summary>
    [JsonPropertyName("destIp")]
    public string? DestinationIp { get; init; }

    /// <summary>Gets the destination's name (<c>destName</c>).</summary>
    [JsonPropertyName("destName")]
    public string? DestinationName { get; init; }

    /// <summary>Gets the protocol (<c>protocolKeyWord</c>).</summary>
    [JsonPropertyName("protocolKeyWord")]
    public string? ProtocolKeyword { get; init; }

    /// <summary>Gets how the path is routed.</summary>
    public NetBrainAamRoutingScheme? RoutingScheme { get; init; }

    /// <summary>Gets the multicast group, if any.</summary>
    public string? Group { get; init; }

    /// <summary>Gets the path's advanced calculation options (<c>advancedOption</c>), R12.1 and later.</summary>
    [JsonPropertyName("advancedOption")]
    public NetBrainAamPathOptions? Options { get; init; }

    /// <summary>Gets how many times the path has been applied before (<c>historyApplicationCount</c>), R12.1 and later.</summary>
    public int? HistoryApplicationCount { get; init; }

    /// <summary>Gets NetBrain's golden path type code (<c>goldenPathType</c>; 0 in the examples, which NetBrain leaves unexplained), R12.1 and later.</summary>
    public int? GoldenPathType { get; init; }

    /// <summary>Gets the progress of setting the golden path automatically (<c>autoSetGolden</c>), R12.1 and later.</summary>
    public NetBrainAamAutoSetGolden? AutoSetGolden { get; init; }

    /// <summary>
    /// Gets the path's latest application: its verification and its comparison with the golden and previous paths
    /// (<c>latestPathApplication</c>), as NetBrain sent it; R12.1 and later.
    /// </summary>
    public JsonElement? LatestPathApplication { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
