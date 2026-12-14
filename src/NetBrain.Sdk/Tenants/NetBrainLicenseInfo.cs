// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;

namespace Community.NetBrain.Tenants;

/// <summary>Represents the licence a tenant or domain holds.</summary>
public sealed record NetBrainLicenseInfo
{
    /// <summary>Gets the licensed modules. NetBrain names the field <c>module</c> on some pages and <c>modules</c> on others; both are read.</summary>
    public IReadOnlyList<NetBrainLicenseItem> Modules { get; init => field = value ?? []; } = [];

    /// <summary>Gets the licensed network technologies, or <see langword="null"/> to leave them as they are on a write.</summary>
    public IReadOnlyList<NetBrainLicenseItem>? NetworkTechs { get; init; }

    // The pages that name the field "module": read into Modules unless "modules" filled it.
    [JsonInclude]
    [JsonPropertyName("module")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    internal IReadOnlyList<NetBrainLicenseItem>? Module
    {
        get => null;
        init
        {
            if (value is not null && Modules.Count == 0) Modules = value;
        }
    }
}
