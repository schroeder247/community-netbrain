// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Tenants;

/// <summary>Represents one domain's licence usage (<c>GET /V1/CMDB/Domains/LicenseUsageSummary</c>, R12 and later).</summary>
public sealed record NetBrainDomainLicenseUsage
{
    /// <summary>Gets the domain's id.</summary>
    public string DomainId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the domain's name.</summary>
    public string DomainName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the id of the domain's tenant.</summary>
    public string TenantId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the name of the domain's tenant.</summary>
    public string TenantName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>
    /// Gets what the domain uses. Read from <c>licenseSummary</c>, as NetBrain's example answers it; its table writes
    /// <c>license summary</c>, with a space.
    /// </summary>
    public NetBrainLicenseSummary? LicenseSummary { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
