// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Users;

/// <summary>Represents one sign-in of a user, a line of the detail usage report (<c>GET /V1/CMDB/Users/DetailUsageReport</c>).</summary>
public sealed record NetBrainUserSession
{
    /// <summary>Gets the tenant the user worked in.</summary>
    public string? TenantName { get; init; }

    /// <summary>Gets the domain the user worked in.</summary>
    public string? DomainName { get; init; }

    /// <summary>Gets the name of the machine the user signed in from.</summary>
    public string? MachineName { get; init; }

    /// <summary>Gets the address of the machine the user signed in from (<c>IPAddress</c>).</summary>
    [JsonPropertyName("IPAddress")]
    public string? IpAddress { get; init; }

    /// <summary>Gets the sign-in, as the server writes it (its examples use a US date and time without a zone).</summary>
    public string? LoginTime { get; init; }

    /// <summary>Gets the sign-out, as the server writes it.</summary>
    public string? LogoutTime { get; init; }

    /// <summary>Gets how long the session lasted, as the server writes it (such as <c>2h 50m 25s</c>).</summary>
    public string? Duration { get; init; }

    /// <summary>Gets how many sign-ins failed for want of a seat licence (<c>ofLoginFailureDueToSeatLicense</c>).</summary>
    [JsonPropertyName("ofLoginFailureDueToSeatLicense")]
    public long SeatLicenseFailures { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
