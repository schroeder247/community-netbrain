// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Users;

/// <summary>Represents which devices a device access policy covers, as NetBrain reads it back (<c>scope</c>).</summary>
public sealed record NetBrainDeviceAccessScope
{
    /// <summary>Gets whether the policy covers every device or its sites' devices.</summary>
    public NetBrainDeviceAccessScopeType Type { get; init; }

    /// <summary>Gets the ids of the policy's sites (<c>items</c>); empty when it covers every device.</summary>
    [JsonPropertyName("items")]
    public IReadOnlyList<string> SiteIds { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
