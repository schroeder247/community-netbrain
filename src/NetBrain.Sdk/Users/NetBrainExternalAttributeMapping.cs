// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Users;

/// <summary>Represents which attribute of an external server fills one account field, such as <c>mail</c> for Email.</summary>
public sealed record NetBrainExternalAttributeMapping
{
    /// <summary>Gets the account field, such as <c>Email</c>.</summary>
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the server's attribute, or several separated by semicolons, such as <c>uid;samaccountname</c>.</summary>
    public string? MappingAttribute { get; init; }

    /// <summary>Gets whether the mapping is used (<c>enable</c>).</summary>
    [JsonPropertyName("enable")]
    public bool Enabled { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them; sent back when saved.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
