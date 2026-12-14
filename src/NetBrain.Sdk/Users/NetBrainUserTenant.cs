// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Users;

/// <summary>Represents a tenant a user can reach, as a user account lists it (<c>TenantAndRole</c>).</summary>
public sealed record NetBrainUserTenant
{
    /// <summary>Gets the tenant id.</summary>
    public string TenantId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the tenant name (R10.1 and later).</summary>
    public string? TenantName { get; init; }

    /// <summary>Gets whether the user administers the tenant.</summary>
    public bool IsAdmin { get; init; }

    /// <summary>Gets the domains the user can reach in the tenant.</summary>
    public IReadOnlyList<NetBrainUserDomain> Domains { get; init => field = value ?? []; } = [];

    /// <summary>Gets whether the user may create domains in the tenant.</summary>
    public bool CanAddDomain { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
