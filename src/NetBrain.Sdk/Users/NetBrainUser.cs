// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Users;

/// <summary>
/// Represents a NetBrain user account (<c>GET /V1/CMDB/Users</c>). 8.x servers send fewer fields: what they leave out is
/// <see langword="null"/> (or <see cref="NetBrainUserStatus.Unknown"/>).
/// </summary>
public sealed record NetBrainUser
{
    /// <summary>Gets the user name.</summary>
    [JsonPropertyName("username")]
    public string UserName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the email address.</summary>
    public string? Email { get; init; }

    /// <summary>Gets the first name.</summary>
    public string? FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    public string? LastName { get; init; }

    /// <summary>Gets the phone number.</summary>
    public string? PhoneNumber { get; init; }

    /// <summary>Gets the department.</summary>
    public string? Department { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets whether the user may change their own password.</summary>
    public bool? AllowChangePassword { get; init; }

    /// <summary>Gets whether the user has the system administrator role.</summary>
    public bool? IsSystemAdmin { get; init; }

    /// <summary>Gets whether the user has the user manager role.</summary>
    public bool? IsUserManager { get; init; }

    /// <summary>Gets whether the user has the system manager role.</summary>
    public bool? IsSystemManager { get; init; }

    /// <summary>Gets when the account was created.</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>Gets when the account was last changed.</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? LastUpdateTime { get; init; }

    /// <summary>Gets the account's state.</summary>
    public NetBrainUserStatus Status { get; init; }

    /// <summary>Gets how the account signs in.</summary>
    public NetBrainAuthenticationType? AuthenticationType { get; init; }

    /// <summary>Gets when the account expires; <see langword="null"/> when it never does, or the server sent no time it could read.</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? DeactivatedTime { get; init; }

    /// <summary>Gets the tenants the user can reach, with the user's roles in each (<c>TenantAndRole</c>).</summary>
    [JsonPropertyName("TenantAndRole")]
    public IReadOnlyList<NetBrainUserTenant> Tenants { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
