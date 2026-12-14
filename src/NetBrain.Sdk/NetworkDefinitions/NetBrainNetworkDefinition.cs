// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.NetworkDefinitions;

/// <summary>Represents a Network Definition: the device type and driver NetBrain gives the devices in an address range.</summary>
public sealed record NetBrainNetworkDefinition
{
    /// <summary>Gets the definition's id (<c>ID</c>).</summary>
    [JsonPropertyName("ID")]
    public string? Id { get; init; }

    /// <summary>Gets the address range, such as <c>172.24.31.0-172.24.32.0</c> (<c>ipAddrRange</c>).</summary>
    /// <remarks>
    /// Text, not an <see cref="System.Net.IPNetwork"/>: NetBrain's examples write an address or a range of two addresses,
    /// and <see cref="IsRegex"/> marks a regular expression (R12.3a/Network Definition/Create Network Definition.md:71, :97).
    /// </remarks>
    [JsonPropertyName("ipAddrRange")]
    public string? IpAddressRange { get; init; }

    /// <summary>Gets whether the range is matched as a regular expression (<c>isRegx</c>).</summary>
    [JsonPropertyName("isRegx")]
    public bool? IsRegex { get; init; }

    /// <summary>Gets the device name expression, if any (<c>devNameExp</c>).</summary>
    [JsonPropertyName("devNameExp")]
    public string? DeviceNameExpression { get; init; }

    /// <summary>Gets the device type's name (<c>devSubTypeName</c>).</summary>
    [JsonPropertyName("devSubTypeName")]
    public string? DeviceTypeName { get; init; }

    /// <summary>Gets the device type's code, as text (<c>devSubType</c>; a string in the table, a number in the example).</summary>
    [JsonPropertyName("devSubType")]
    [JsonConverter(typeof(TextOrNumberConverter))]
    public string? DeviceType { get; init; }

    /// <summary>Gets the driver's name (<c>devDriverName</c>).</summary>
    [JsonPropertyName("devDriverName")]
    public string? DriverName { get; init; }

    /// <summary>Gets the driver's id.</summary>
    public string? DriverId { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
