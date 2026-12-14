// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Users;

/// <summary>Represents one user's line of the usage summary (<c>GET /V1/CMDB/Users/UsageReport</c>).</summary>
public sealed record NetBrainUserUsage
{
    /// <summary>Gets the user name.</summary>
    [JsonPropertyName("username")]
    public string UserName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets how many times the user signed in (<c>ofLogins</c>).</summary>
    [JsonPropertyName("ofLogins")]
    public long Logins { get; init; }

    /// <summary>Gets the first sign-in, as the server writes it (its examples use a US date and time without a zone).</summary>
    public string? FirstLoginTime { get; init; }

    /// <summary>Gets the last sign-out, as the server writes it.</summary>
    public string? LastLogoutTime { get; init; }

    /// <summary>Gets the time spent signed in, as the server writes it (such as <c>99h 57m 37s</c>).</summary>
    public string? TotalOnlineTime { get; init; }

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
