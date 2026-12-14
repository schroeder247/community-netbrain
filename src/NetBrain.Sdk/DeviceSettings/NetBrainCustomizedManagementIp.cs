// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.DeviceSettings;

/// <summary>
/// Represents the other management IP a device's SNMP is polled on, when NetBrain uses one. The community strings are
/// secrets: never printed (<see cref="ToString"/> leaves them out).
/// </summary>
public sealed record NetBrainCustomizedManagementIp
{
    /// <summary>Gets the management IP address; read as <see langword="null"/> when the server sent none or not an address.</summary>
    [JsonPropertyName("ManageIp")]
    [JsonConverter(typeof(AddressConverter))]
    public IPAddress? ManagementIp { get; init; }

    /// <summary>Gets the SNMP version on that IP, as NetBrain writes it.</summary>
    public string? SnmpVersion { get; init; }

    /// <summary>Gets the live status on that IP.</summary>
    [JsonPropertyName("LiveStatus")]
    public int? LiveStatus { get; init; }

    /// <summary>Gets the read community string; a secret.</summary>
    [JsonPropertyName("ro")]
    public string? ReadCommunity { get; init; }

    /// <summary>Gets the write community string; a secret.</summary>
    [JsonPropertyName("rw")]
    public string? WriteCommunity { get; init; }

    /// <summary>Gets the alias of the SNMPv3 credential used.</summary>
    [JsonPropertyName("v3")]
    public string? V3Credential { get; init; }

    /// <summary>Gets the OID CPU use is read from.</summary>
    [JsonPropertyName("retrieve_CPU")]
    public string? RetrieveCpuOid { get; init; }

    /// <summary>Gets the OID memory use is read from.</summary>
    [JsonPropertyName("retrieve_memory")]
    public string? RetrieveMemoryOid { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }

    // The compiler's ToString calls this in place of its own, which would print the community strings.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("ManagementIp = ").Append(ManagementIp).Append(", SnmpVersion = ").Append(SnmpVersion).Append(", V3Credential = ").Append(V3Credential);
        return true;
    }
}
