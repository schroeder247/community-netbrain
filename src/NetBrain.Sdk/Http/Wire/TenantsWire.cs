// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.Http.Wire;

internal sealed class TenantsEnvelope : NetBrainEnvelope
{
    public List<NetBrainTenant>? Tenants { get; set; }
}

internal sealed class DomainsEnvelope : NetBrainEnvelope
{
    public List<NetBrainDomain>? Domains { get; set; }
}

/// <summary>Add Tenant's reply: the new tenant's id.</summary>
internal sealed class CreatedTenantEnvelope : NetBrainEnvelope
{
    public string? TenantId { get; set; }
}

/// <summary>Add Domain's reply: the new domain's id.</summary>
internal sealed class CreatedDomainEnvelope : NetBrainEnvelope
{
    public string? DomainId { get; set; }
}

/// <summary>A licence as Add and Update Tenant and Domain take it (R10.1 and later): names and amounts only.</summary>
internal sealed record LicenseRequest(IReadOnlyList<LicenseModuleRequest> Modules, IReadOnlyList<LicenseAmountRequest>? NetworkTechs)
{
    public static LicenseRequest? From(NetBrainLicenseInfo? license) => license is null ? null : new(
        [.. license.Modules.Select(static m => new LicenseModuleRequest(m.Name, m.Amount, m.Enabled))],
        license.NetworkTechs is { } techs ? [.. techs.Select(static t => new LicenseAmountRequest(t.Name, t.Amount))] : null);
}

internal sealed record LicenseModuleRequest(string Name, int Amount, bool? Enable);

internal sealed record LicenseAmountRequest(string Name, int Amount);

internal sealed record DatabaseConnectionRequest(IReadOnlyList<string>? Servers, string? ReplicaSet, string? User, string? Password)
{
    public static DatabaseConnectionRequest? From(NetBrainDatabaseConnection? connection) =>
        connection is null ? null : new(connection.Servers, connection.ReplicaSet, connection.User, connection.Password);
}

internal sealed record AdvancedOptionsRequest(DatabaseConnectionRequest? TenantConnSetting, DatabaseConnectionRequest? LiveDataConnSetting)
{
    public static AdvancedOptionsRequest? From(NetBrainTenantDatabaseOptions? options) => options is null ? null
        : new(DatabaseConnectionRequest.From(options.TenantData), DatabaseConnectionRequest.From(options.LiveData));
}

/// <summary>Add and Update Tenant's body from R10.1 (<c>/V3/CMDB/Tenants</c>).</summary>
internal sealed record TenantRequest(string? TenantId, string TenantName, string? Description, LicenseRequest? LicenseInfo, AdvancedOptionsRequest? AdvancedOptions);

/// <summary>Add and Update Tenant's body up to R10.0a (<c>/V1/CMDB/Tenants</c>; Add on <c>/V2</c> in R10 and R10.0a).</summary>
internal sealed record V8TenantRequest(string? TenantId, string TenantName, int? MaximumNodes, string? Description);

/// <summary>Add and Update Domain's body from R10.1 (<c>/V3/CMDB/Domains</c>).</summary>
internal sealed record DomainRequest(string TenantId, string? DomainId, string DomainName, string? Description, LicenseRequest? LicenseInfo);

/// <summary>
/// Add and Update Domain's body up to R10.0a. Update names the domain <c>DomainId</c>, capitalized, as its table, Python
/// and cURL examples do (docs/upstream-defects.md, NB-API-059); Add takes the tenant instead.
/// </summary>
internal sealed record V8DomainRequest(
    [property: JsonPropertyName("DomainId")] string? DomainId,
    string? TenantId,
    string DomainName,
    int? MaximumNodes,
    string? Description);

internal sealed record TenantUsersRequest(string? TenantId, IReadOnlyList<TenantUserRequest> Users);

internal sealed record TenantUserRequest(string UserName, bool? IsTenantAdmin);

internal sealed record DomainUsersRequest(string? DomainId, IReadOnlyList<DomainUserRequest> Users);

internal sealed record DomainUserRequest(string UserName, IReadOnlyList<NetBrainDomainRole>? Roles);

/// <summary>Delete Users from Domain's body: the users by name, as its examples send them.</summary>
internal sealed record DomainUserNamesRequest(string? DomainId, IReadOnlyList<string> Users);

/// <summary>The tenant and domain licence templates' and License Node Information's reply (R10.1 and later).</summary>
internal sealed class LicenseInfoEnvelope : NetBrainEnvelope
{
    public NetBrainLicenseInfo? LicenseInfo { get; set; }
}

internal sealed class LicenseNodesEnvelope : NetBrainEnvelope
{
    public int? TotalMaximumNodes { get; set; }

    public int? TotalFreeNodes { get; set; }

    public int? TotalUsedNodes { get; set; }

    public IReadOnlyList<NetBrainTenantLicenseNodes>? Tenants { get; set; }

    [JsonPropertyName("module")]
    public IReadOnlyList<NetBrainModuleLicenseNodes>? Module { get; set; }

    [JsonPropertyName("tech")]
    public IReadOnlyList<NetBrainTechnologyLicenseNodes>? Tech { get; set; }
}

internal sealed record ShareResourcesRequest(IReadOnlyList<NetBrainAutomationResource> Resources, IReadOnlyList<string>? Tenants);

internal sealed class SharedResourcesEnvelope : NetBrainEnvelope
{
    public List<NetBrainSharedAutomationResource>? Resources { get; set; }
}

internal sealed class DomainLicenseUsageEnvelope : NetBrainEnvelope
{
    public List<NetBrainDomainLicenseUsage>? Data { get; set; }
}
