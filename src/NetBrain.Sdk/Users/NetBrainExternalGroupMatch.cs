// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Users;

/// <summary>Represents a user group an external server answered to a group search (<c>group.content</c>).</summary>
public sealed record NetBrainExternalGroupMatch
{
    /// <summary>Gets the group's name.</summary>
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the group's distinguished name (<c>path</c>, as NetBrain's example writes it).</summary>
    public string? Path { get; init; }

    /// <summary>Gets the group's system roles.</summary>
    public IReadOnlyList<string> SystemRoles { get; init => field = value ?? []; } = [];

    /// <summary>Gets whether the group's members may use the portal only.</summary>
    public bool PortalOnly { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
