// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Tenants;

/// <summary>
/// Represents one licensed module or network technology: of a tenant or domain (with the amount assigned), or of the
/// system (with the amount left, <see cref="AvailableAmount"/>, and the licence's <see cref="Status"/>).
/// </summary>
public sealed record NetBrainLicenseItem
{
    /// <summary>Gets the module or technology name.</summary>
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the amount assigned.</summary>
    public int Amount { get; init; }

    /// <summary>Gets the least amount allowed.</summary>
    [JsonPropertyName("min_amount")]
    public int MinimumAmount { get; init; }

    /// <summary>Gets the most amount allowed.</summary>
    [JsonPropertyName("max_amount")]
    public int MaximumAmount { get; init; }

    /// <summary>Gets whether the item is enabled, where the server says.</summary>
    [JsonPropertyName("enable")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// Gets the amount the system has left to assign (R10.1 and later's License Node Information). Read from
    /// <c>available_max_amount</c>, as NetBrain's example answers it; its table names the field <c>available_amount</c>,
    /// which <see cref="AdditionalProperties"/> keeps if a server sends it (docs/upstream-defects.md, NB-API-063).
    /// </summary>
    [JsonPropertyName("available_max_amount")]
    public int? AvailableAmount { get; init; }

    /// <summary>Gets the system licence's status, such as <c>In Use</c>, where the server says.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
