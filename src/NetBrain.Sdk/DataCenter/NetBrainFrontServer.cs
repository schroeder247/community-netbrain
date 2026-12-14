// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.DataCenter;

/// <summary>Represents a Front Server: whether it is registered and connected, and its tenant.</summary>
public sealed record NetBrainFrontServer
{
    /// <summary>Gets the Front Server's id, its name.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the Front Server's IP address, or <see langword="null"/> when the server sent none or not an address.</summary>
    [JsonConverter(typeof(AddressConverter))]
    public IPAddress? Ip { get; init; }

    /// <summary>Gets the Front Server's host name.</summary>
    public string? Alias { get; init; }

    /// <summary>Gets whether it is registered.</summary>
    public bool? Registered { get; init; }

    /// <summary>Gets when it was registered, or <see langword="null"/> when the server sent none or not a time.</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? RegisteredTime { get; init; }

    /// <summary>Gets its tenant (<c>tenantInfo</c>).</summary>
    [JsonPropertyName("tenantInfo")]
    public NetBrainFscTenant? Tenant { get; init; }

    /// <summary>Gets whether it is connected.</summary>
    public bool? Connected { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
