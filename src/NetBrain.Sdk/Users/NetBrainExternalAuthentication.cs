// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Users;

/// <summary>
/// Represents an external authentication configuration (R12.3 and later): an AD or LDAP server NetBrain signs users in
/// against, named by its alias. Read one with <see cref="NetBrainExternalAuthenticationClient.GetAsync"/>, change it
/// with <c>with</c> and save it with <see cref="NetBrainExternalAuthenticationClient.SetAsync"/>.
/// </summary>
public sealed record NetBrainExternalAuthentication
{
    /// <summary>Gets the configuration's id; <see langword="null"/> for one not saved yet.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the configuration's name (<c>alias</c>).</summary>
    public string Alias { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the description (<c>desc</c>).</summary>
    [JsonPropertyName("desc")]
    public string? Description { get; init; }

    /// <summary>Gets the kind of server (<see cref="NetBrainAuthenticationType.ActiveDirectory"/> or <see cref="NetBrainAuthenticationType.Ldap"/>).</summary>
    public NetBrainAuthenticationType Type { get; init; }

    /// <summary>Gets whether the configuration is in use.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets the server as NetBrain displays it.</summary>
    public string? DisplayServerName { get; init; }

    /// <summary>Gets whether NetBrain marks the configuration as needing an upgrade (<c>needUpdated</c>).</summary>
    [JsonPropertyName("needUpdated")]
    public bool? NeedsUpdate { get; init; }

    /// <summary>Gets the server, its user groups and attribute mappings (<c>businessObj</c>).</summary>
    [JsonPropertyName("businessObj")]
    public NetBrainExternalServer Server { get; init => field = value ?? new(); } = new();

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
