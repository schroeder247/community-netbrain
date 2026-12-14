// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Discovery;

/// <summary>Represents what discovery found at one address (<c>GET /V1/CMDB/Discovery/Tasks/{task}/Results</c>).</summary>
public sealed record NetBrainDiscoveryResult
{
    /// <summary>Gets the device's management IP address, or <see langword="null"/> when the server sent none or not an address.</summary>
    [JsonPropertyName("mgmtIP")]
    [JsonConverter(typeof(AddressConverter))]
    public IPAddress? ManagementIp { get; init; }

    /// <summary>Gets the domain the device belongs to.</summary>
    public string? DomainId { get; init; }

    /// <summary>Gets where the device was discovered from, as NetBrain words it, such as <c>Scan 10.1.1.1/32</c>.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the hostname.</summary>
    public string? Hostname { get; init; }

    /// <summary>Gets the front server or front server group that discovered the device.</summary>
    /// <remarks>NetBrain's table names the field <c>frontServer</c>; its replies use <c>frontServerOrGroupId</c> (docs/upstream-defects.md).</remarks>
    [JsonPropertyName("frontServerOrGroupId")]
    public string? FrontServer { get; init; }

    /// <summary>Gets whether the device answered ping.</summary>
    public string? Ping { get; init; }

    /// <summary>Gets the SNMP outcome.</summary>
    [JsonPropertyName("SNMP")]
    public string? Snmp { get; init; }

    /// <summary>Gets the vendor.</summary>
    public string? Vendor { get; init; }

    /// <summary>Gets the SNMP object id.</summary>
    public string? Oid { get; init; }

    /// <summary>Gets the device type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets whether the configuration was retrieved.</summary>
    public string? Config { get; init; }

    /// <summary>Gets whether Telnet or SSH access succeeded.</summary>
    /// <remarks>NetBrain's table spells the field <c>telenetSSH</c>; its replies use <c>telnetSSH</c> (docs/upstream-defects.md).</remarks>
    [JsonPropertyName("telnetSSH")]
    public string? TelnetSsh { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
