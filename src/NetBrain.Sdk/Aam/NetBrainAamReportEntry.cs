// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Aam;

/// <summary>Represents a row of the AAM report: a path of an application and how its last verification went.</summary>
public sealed record NetBrainAamReportEntry
{
    /// <summary>Gets the application's name.</summary>
    public string? ApplicationName { get; init; }

    /// <summary>Gets the path's name.</summary>
    public string? PathName { get; init; }

    /// <summary>Gets the last verification's result, a number NetBrain's page leaves unexplained.</summary>
    public int? LastVerifiedResult { get; init; }

    /// <summary>Gets how the last verification compared with the one before.</summary>
    public bool? PreviousCompareResult { get; init; }

    /// <summary>Gets when the path was last verified.</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? LastVerifiedTime { get; init; }

    /// <summary>Gets the task that verified it.</summary>
    public string? TaskName { get; init; }

    /// <summary>Gets the kind of that task, such as <c>Benchmark Verify</c>.</summary>
    public string? TaskTypeDisplay { get; init; }

    /// <summary>Gets the path's Network Intent status detail (<c>pathNIStatusDetail</c>).</summary>
    [JsonPropertyName("pathNIStatusDetail")]
    public string? PathIntentStatusDetail { get; init; }

    /// <summary>Gets the source's address, or a device's name, as NetBrain writes it.</summary>
    /// <remarks>Text, not an address: NetBrain's example answers devices' names in <c>sourceIp</c> and <c>desIp</c> (R13/AAM (Application Assurance Module)/Get AAM Report.md:108).</remarks>
    public string? SourceIp { get; init; }

    /// <summary>Gets the source port, as text whatever NetBrain sends.</summary>
    [JsonConverter(typeof(TextOrNumberConverter))]
    public string? SourcePort { get; init; }

    /// <summary>Gets the source device.</summary>
    public string? SourceDevice { get; init; }

    /// <summary>Gets the destination's address, or a device's name, as NetBrain writes it (<c>desIp</c>).</summary>
    [JsonPropertyName("desIp")]
    public string? DestinationIp { get; init; }

    /// <summary>Gets the destination port (<c>desPort</c>), as text whatever NetBrain sends.</summary>
    [JsonPropertyName("desPort")]
    [JsonConverter(typeof(TextOrNumberConverter))]
    public string? DestinationPort { get; init; }

    /// <summary>Gets the destination device (<c>desDevice</c>).</summary>
    [JsonPropertyName("desDevice")]
    public string? DestinationDevice { get; init; }

    /// <summary>Gets how the path is routed.</summary>
    public NetBrainAamRoutingScheme? RoutingScheme { get; init; }

    /// <summary>Gets the multicast group, if any.</summary>
    public string? Group { get; init; }

    /// <summary>Gets the protocol (<c>protocolKeyWord</c>).</summary>
    [JsonPropertyName("protocolKeyWord")]
    public string? ProtocolKeyword { get; init; }

    /// <summary>Gets the protocol, as text whatever NetBrain sends (the table calls it a number, the examples answer <c>IPv4</c>).</summary>
    [JsonConverter(typeof(TextOrNumberConverter))]
    public string? Protocol { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
