// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Users;

/// <summary>Represents a domain an external user group's members can reach, with their roles and device access policies there.</summary>
public sealed record NetBrainExternalGroupDomain
{
    /// <summary>Gets the domain id (<c>guid</c>).</summary>
    [JsonPropertyName("guid")]
    public string Id { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the members' roles in the domain, such as <c>domainAdmin</c>.</summary>
    public IReadOnlyList<string>? Roles { get; init; }

    /// <summary>Gets the members' device access policies, as NetBrain writes them (its examples list none).</summary>
    public IReadOnlyList<JsonElement>? DevicePolicies { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them; sent back when saved.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
