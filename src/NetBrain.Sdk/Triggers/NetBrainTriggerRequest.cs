// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;

namespace Community.NetBrain.Triggers;

/// <summary>
/// Represents a diagnosis to trigger through an API stub (<c>POST /V1/Triggers/Run</c>): who triggers it, in which domain,
/// the map it opens (<see cref="Map"/>) and any further sections NetBrain documents, written as given.
/// </summary>
/// <param name="TenantId">The tenant's id (<c>domain_setting.tenant_id</c>).</param>
/// <param name="DomainId">The domain's id (<c>domain_setting.domain_id</c>).</param>
/// <param name="StubName">The API stub, as set up in NetBrain's API Stub Manager.</param>
/// <param name="User">The NetBrain user the diagnosis runs as; <c>&lt;authentication server&gt;\&lt;user&gt;</c> for an external account.</param>
public sealed record NetBrainTriggerRequest(string TenantId, string DomainId, string StubName, string User)
{
    /// <summary>Gets the tenant's id.</summary>
    public string TenantId { get; init; } = Required(TenantId, nameof(TenantId));

    /// <summary>Gets the domain's id.</summary>
    public string DomainId { get; init; } = Required(DomainId, nameof(DomainId));

    /// <summary>Gets the API stub.</summary>
    public string StubName { get; init; } = Required(StubName, nameof(StubName));

    /// <summary>Gets the NetBrain user the diagnosis runs as.</summary>
    public string User { get; init; } = Required(User, nameof(User));

    /// <summary>Gets who or what triggered the diagnosis, such as the system that called; <see cref="User"/> when <see langword="null"/>.</summary>
    public string? TriggeredBy { get; init; }

    /// <summary>Gets the user's id.</summary>
    public string? UserId { get; init; }

    /// <summary>Gets the device the diagnosis is about; the map variants that name no device use it.</summary>
    public string? Device { get; init; }

    /// <summary>Gets the interface of <see cref="Device"/> the diagnosis is about.</summary>
    public string? Interface { get; init; }

    /// <summary>Gets when the diagnosis runs.</summary>
    public NetBrainTriggerStubMode? StubMode { get; init; }

    /// <summary>Gets after how many hours a real-time diagnosis that has not run turns on demand.</summary>
    public int? MaxWaitingHours { get; init; }

    /// <summary>Gets the map the diagnosis opens (<c>map_setting</c>); the stub's trigger type must match its mode.</summary>
    public NetBrainTriggerMap? Map { get; init; }

    /// <summary>
    /// Gets further top-level sections of the body, by NetBrain's names, written as given: <c>runbook_setting</c>,
    /// <c>CLI_settings</c>, <c>retrieve_settings</c>, <c>ping_settings</c>, <c>tracert_settings</c>, <c>option</c> and
    /// <c>incident_setting</c> (R10.1 and later), <c>gapp_settings</c> (R11.1b and later), <c>qapp_settings</c>,
    /// <c>dataview_template_settings</c>, <c>verify_application_settings</c>, <c>search_well_known_map_setting</c>, or
    /// <c>map_setting</c> when <see cref="Map"/> is not set.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalSettings { get; init; }

    private static string Required(string value, string name) =>
        !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("NetBrain needs " + name + ".", name);
}
