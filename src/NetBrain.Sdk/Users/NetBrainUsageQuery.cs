// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>Which sign-ins a usage report covers: where, and over what period. Leave a property unset for all.</summary>
/// <example>
/// <code>
/// var lastWeek = await netbrain.Users.GetUsageReportAsync(new() { Since = DateTimeOffset.UtcNow.AddDays(-7) });
/// </code>
/// </example>
public sealed record NetBrainUsageQuery
{
    /// <summary>Gets the tenant; all tenants when <see langword="null"/>.</summary>
    public string? TenantId { get; init; }

    /// <summary>Gets the domain; all of the tenant's domains when <see langword="null"/>.</summary>
    public string? DomainId { get; init; }

    /// <summary>Gets the start of the period; NetBrain's installation when <see langword="null"/>.</summary>
    public DateTimeOffset? Since { get; init; }

    /// <summary>Gets the end of the period; now when <see langword="null"/>.</summary>
    public DateTimeOffset? Until { get; init; }
}
