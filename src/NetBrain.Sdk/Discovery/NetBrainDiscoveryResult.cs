// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Discovery;

/// <summary>Represents what discovery found at one address (<c>GET /V1/CMDB/Discovery/Tasks/{task}/Results</c>).</summary>
public sealed record NetBrainDiscoveryResult
{
    /// <summary>Gets the management IP address.</summary>
    [JsonPropertyName("mgmtIP")]
    public string ManagementIp { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the domain the device belongs to.</summary>
    public string? DomainId { get; init; }

    /// <summary>Gets the address the device was discovered from.</summary>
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

    /// <summary>
    /// Gets the checks that failed: <see cref="Ping"/>, <see cref="Config"/> or <see cref="TelnetSsh"/> answered as
    /// <c>Failed</c> (any text starting with "fail", in any case). <see cref="NetBrainDiscoveryChecks.None"/> when none did.
    /// </summary>
    [JsonIgnore]
    public NetBrainDiscoveryChecks Failures =>
        (IsFailure(Ping) ? NetBrainDiscoveryChecks.Ping : 0)
        | (IsFailure(Config) ? NetBrainDiscoveryChecks.Configuration : 0)
        | (IsFailure(TelnetSsh) ? NetBrainDiscoveryChecks.CliAccess : 0);

    private static bool IsFailure(string? outcome) => outcome is not null && outcome.TrimStart().StartsWith("fail", StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
