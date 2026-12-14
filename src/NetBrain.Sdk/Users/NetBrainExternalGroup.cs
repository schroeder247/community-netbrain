// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Users;

/// <summary>
/// Represents a user group of an external authentication server that NetBrain admits, with what its members get. NetBrain's
/// page lists the three role flags beside the server; its example, which this follows, puts them on each group.
/// </summary>
public sealed record NetBrainExternalGroup
{
    /// <summary>Gets the group's id in NetBrain.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the group's name.</summary>
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the group's name as NetBrain shows it.</summary>
    public string? GroupName { get; init; }

    /// <summary>Gets the group's distinguished name, such as <c>cn=NetOps,ou=Groups,dc=example,dc=com</c>.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the system roles the members get, such as <c>systemAdmin</c>.</summary>
    public IReadOnlyList<string>? SystemRoles { get; init; }

    /// <summary>Gets whether the members may use the portal only.</summary>
    public bool? PortalOnly { get; init; }

    /// <summary>Gets the tenants the members can reach.</summary>
    public IReadOnlyList<NetBrainExternalGroupTenant>? Tenants { get; init; }

    /// <summary>Gets whether the members are system administrators.</summary>
    public bool? IsSystemAdmin { get; init; }

    /// <summary>Gets whether the members are system managers.</summary>
    public bool? IsSystemManager { get; init; }

    /// <summary>Gets whether the members are user managers.</summary>
    public bool? IsUserManager { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them; sent back when saved.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
