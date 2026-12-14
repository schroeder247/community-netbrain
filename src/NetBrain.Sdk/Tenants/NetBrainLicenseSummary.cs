// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Tenants;

/// <summary>Represents what a domain uses of its licence: nodes per module and technology, and seats.</summary>
public sealed record NetBrainLicenseSummary
{
    /// <summary>Gets the nodes used per licence.</summary>
    public IReadOnlyList<NetBrainNodeLicenseUsage> NodeLicenseUsage { get; init => field = value ?? []; } = [];

    /// <summary>Gets the seats used.</summary>
    public NetBrainSeatLicenseUsage? SeatLicenseUsage { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
