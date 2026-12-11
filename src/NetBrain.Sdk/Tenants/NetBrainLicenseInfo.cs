// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;

namespace Community.NetBrain.Tenants;

/// <summary>Represents the licence a tenant or domain holds.</summary>
public sealed record NetBrainLicenseInfo
{
    /// <summary>Gets the licensed modules. NetBrain names the field <c>module</c> on some pages and <c>modules</c> on others; both are read.</summary>
    [JsonPropertyName("module")]
    public IReadOnlyList<NetBrainLicenseItem>? Module { get; init; }

    /// <summary>Gets the licensed modules when the server names the field <c>modules</c>.</summary>
    public IReadOnlyList<NetBrainLicenseItem>? Modules { get; init; }

    /// <summary>Gets the licensed network technologies.</summary>
    public IReadOnlyList<NetBrainLicenseItem>? NetworkTechs { get; init; }

    /// <summary>Gets the licensed modules, whichever field name the server used.</summary>
    [JsonIgnore]
    public IReadOnlyList<NetBrainLicenseItem> AllModules => Modules ?? Module ?? [];
}
