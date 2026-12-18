// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.AuditLogs;

/// <summary>Which audit log entries a watch reports: optionally a tenant, a domain and modules. The watch keeps its own time window.</summary>
public sealed record NetBrainAuditLogFilter
{
    /// <summary>Gets the tenant, by id or name; every tenant when <see langword="null"/>.</summary>
    public string? Tenant { get; init; }

    /// <summary>Gets the domain, by id or name; every domain when <see langword="null"/>.</summary>
    public string? Domain { get; init; }

    /// <summary>Gets the modules, such as <c>Login</c> or <c>Device Management</c>; every module when empty.</summary>
    public IReadOnlyList<string> Modules { get; init => field = value ?? []; } = [];
}
