// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.AuditLogs;

/// <summary>Which audit logs to read: a time span, and optionally a tenant, a domain and modules.</summary>
public sealed record NetBrainAuditLogQuery
{
    /// <summary>Gets the earliest time.</summary>
    public required DateTimeOffset Start { get; init; }

    /// <summary>Gets the latest time.</summary>
    public required DateTimeOffset End { get; init; }

    /// <summary>Gets the tenant, by id or name; every tenant when <see langword="null"/>.</summary>
    public string? Tenant { get; init; }

    /// <summary>Gets the domain, by id or name; every domain when <see langword="null"/>.</summary>
    public string? Domain { get; init; }

    /// <summary>Gets the modules, such as <c>Login</c> or <c>Device Management</c>; every module when empty.</summary>
    public IReadOnlyList<string> Modules { get; init => field = value ?? []; } = [];
}
