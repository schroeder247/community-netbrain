// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Sites;

/// <summary>
/// Represents a site's descriptive properties (R11 and later): read with
/// <see cref="NetBrainR11SitesClient.GetPropertiesAsync"/>, written with <see cref="NetBrainR11SitesClient.SetPropertiesAsync"/>.
/// <see cref="Name"/> and <see cref="DeviceCount"/> are NetBrain's to keep: they are read, never written.
/// </summary>
public sealed record NetBrainSiteProperties
{
    /// <summary>Gets the full path of the site these properties belong to, from the reply they came in; not a property NetBrain stores.</summary>
    [JsonIgnore]
    public NetBrainSitePath SitePath { get; init; }

    /// <summary>Gets the id of the site these properties belong to, from the reply they came in; not a property NetBrain stores.</summary>
    [JsonIgnore]
    public string? SiteId { get; init; }

    /// <summary>Gets the site's name; read only.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the region.</summary>
    public string? Region { get; init; }

    /// <summary>Gets the location or address (<c>locAdr</c>).</summary>
    [JsonPropertyName("locAdr")]
    public string? Location { get; init; }

    /// <summary>Gets the number of employees at the site (<c>employeeNum</c>).</summary>
    [JsonPropertyName("employeeNum")]
    public int? EmployeeCount { get; init; }

    /// <summary>Gets the number of devices in the site (<c>deviceNum</c>); read only.</summary>
    [JsonPropertyName("deviceNum")]
    public int? DeviceCount { get; init; }

    /// <summary>Gets the name of the site's administrative contact.</summary>
    public string? ContactName { get; init; }

    /// <summary>Gets the contact's phone number.</summary>
    public string? Phone { get; init; }

    /// <summary>Gets the contact's email address.</summary>
    public string? Email { get; init; }

    /// <summary>
    /// Gets what the site is, as NetBrain names it: <c>Headquarter</c>, <c>Data Center</c>, <c>Regional Office</c> or
    /// <c>Disaster Recovery</c> (not <see cref="NetBrainSite.Type"/>, which places the site in the tree).
    /// </summary>
    public string? SiteType { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the site's customized fields, by name.</summary>
    public IReadOnlyDictionary<string, JsonElement>? CustomizedInfo { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
