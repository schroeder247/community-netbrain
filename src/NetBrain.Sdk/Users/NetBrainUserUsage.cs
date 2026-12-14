// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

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

    /// <summary>Gets the first sign-in; NetBrain's examples write a US date and time without a zone, which is read as UTC.</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? FirstLoginTime { get; init; }

    /// <summary>Gets the last sign-out, read as <see cref="FirstLoginTime"/> is.</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? LastLogoutTime { get; init; }

    /// <summary>Gets the time spent signed in (NetBrain writes <c>99h 57m 37s</c>).</summary>
    [JsonConverter(typeof(DurationConverter))]
    public TimeSpan? TotalOnlineTime { get; init; }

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
