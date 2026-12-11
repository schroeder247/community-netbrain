// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;

namespace Community.NetBrain.Tenants;

/// <summary>Represents one licensed module or network technology of a tenant or domain.</summary>
public sealed record NetBrainLicenseItem
{
    /// <summary>Gets the module or technology name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the amount assigned.</summary>
    public int Amount { get; init; }

    /// <summary>Gets the least amount allowed.</summary>
    [JsonPropertyName("min_amount")]
    public int MinimumAmount { get; init; }

    /// <summary>Gets the most amount allowed.</summary>
    [JsonPropertyName("max_amount")]
    public int MaximumAmount { get; init; }

    /// <summary>Gets whether the item is enabled, where the server says.</summary>
    public bool? Enable { get; init; }
}
