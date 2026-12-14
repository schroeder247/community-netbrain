// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.DeviceSettings;

/// <summary>
/// Represents a device's SNMP settings, as read and as changed (<c>PUT /V1/CMDB/SharedDeviceSettings/SNMPSetting</c>):
/// in a change, what is <see langword="null"/> is not sent. The community strings are secrets, which NetBrain answers
/// in clear: never printed (<see cref="ToString"/> leaves them out).
/// </summary>
/// <remarks>
/// The SNMPv3 credential is its alias, a string, as every example of these pages gives it; one table describes
/// <c>v3</c> as an object of v3 fields. The CPU and memory OIDs are <c>retrieve_CPU</c> and <c>retrieve_memory</c>, as
/// the examples write them, where the update table says <c>retrieve_CPU_OID</c> (docs/upstream-defects.md, NB-API-068).
/// </remarks>
public sealed record NetBrainSnmpSettings
{
    /// <summary>Gets the read community string; a secret.</summary>
    [JsonPropertyName("roString")]
    public string? ReadCommunity { get; init; }

    /// <summary>Gets the write community string; a secret.</summary>
    [JsonPropertyName("rwString")]
    public string? WriteCommunity { get; init; }

    /// <summary>Gets the SNMP engine id, where the device has one (read only).</summary>
    [JsonPropertyName("snmpID")]
    public string? SnmpId { get; init; }

    /// <summary>Gets the SNMP port.</summary>
    [JsonPropertyName("snmpPort")]
    public int? Port { get; init; }

    /// <summary>Gets the SNMP version: 1, 2 or 3.</summary>
    [JsonPropertyName("snmpVersion")]
    public int? Version { get; init; }

    /// <summary>Gets the alias of the SNMPv3 credential used.</summary>
    [JsonPropertyName("v3")]
    public string? V3Credential { get; init; }

    /// <summary>Gets whether SNMP is polled on <see cref="CustomizedManagementIp"/>.</summary>
    [JsonPropertyName("UseCustomizedManagementIp")]
    public bool? UseCustomizedManagementIp { get; init; }

    /// <summary>Gets the OID CPU use is read from.</summary>
    [JsonPropertyName("retrieve_CPU")]
    public string? RetrieveCpuOid { get; init; }

    /// <summary>Gets the OID memory use is read from.</summary>
    [JsonPropertyName("retrieve_memory")]
    public string? RetrieveMemoryOid { get; init; }

    /// <summary>Gets the other management IP SNMP is polled on.</summary>
    [JsonPropertyName("CustomizedManagementIp")]
    public NetBrainCustomizedManagementIp? CustomizedManagementIp { get; init; }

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
        builder.Append("Version = ").Append(Version).Append(", Port = ").Append(Port).Append(", V3Credential = ").Append(V3Credential)
            .Append(", UseCustomizedManagementIp = ").Append(UseCustomizedManagementIp);
        return true;
    }
}
