// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Sites;

namespace Community.NetBrain.Http.Wire;

/// <summary>
/// The reply of <c>GET /V1/CMDB/Sites/SiteInfo</c>: its table and its later sample give <c>siteInfo</c> as an object, its
/// first sample as a list of one, so it is read as either.
/// </summary>
internal sealed class SiteInfoEnvelope : NetBrainEnvelope
{
    public JsonElement? SiteInfo { get; set; }
}

internal sealed class ChildSitesEnvelope : NetBrainEnvelope
{
    public List<NetBrainSite>? Sites { get; set; }
}

internal sealed record CreateSitesRequest(IReadOnlyList<NetBrainSiteDefinition> Sites);

internal sealed record SitePathRequest(string SitePath);

/// <summary>A site, by id or path, and device hostnames: the body of adding, removing and replacing a site's devices.</summary>
internal sealed record SiteDevicesRequest(string? SiteId, string? SitePath, IReadOnlyList<string> Devices);

internal sealed record CommitSiteTransactionRequest(bool RebuildSite);

/// <summary>The properties NetBrain takes in an update: every one but the name and the device count, which it keeps.</summary>
internal sealed record SitePropertiesWire(
    string? Region,
    [property: JsonPropertyName("locAdr")] string? Location,
    [property: JsonPropertyName("employeeNum")] int? EmployeeCount,
    string? ContactName,
    string? Phone,
    string? Email,
    string? SiteType,
    string? Description,
    IReadOnlyDictionary<string, JsonElement>? CustomizedInfo)
{
    public static SitePropertiesWire From(NetBrainSiteProperties properties) => new(
        properties.Region, properties.Location, properties.EmployeeCount, properties.ContactName, properties.Phone,
        properties.Email, properties.SiteType, properties.Description, properties.CustomizedInfo);
}

internal sealed record UpdateSiteInfoRequest(string? SiteId, string? SitePath, int? SiteCategory, SitePropertiesWire Properties);

internal sealed record DynamicSearchRequest(string? SiteId, string? SitePath, NetBrainSiteDynamicSearch Filter);
