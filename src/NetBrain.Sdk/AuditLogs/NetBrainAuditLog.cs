// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.AuditLogs;

/// <summary>Represents an audit log entry: who did what, from where, in which module.</summary>
public sealed record NetBrainAuditLog
{
    /// <summary>Gets when it happened, or <see langword="null"/> when NetBrain sent none or not a time.</summary>
    public DateTimeOffset? Time { get; init; }

    /// <summary>Gets who did it.</summary>
    public string? UserName { get; init; }

    /// <summary>Gets the tenant, if any.</summary>
    public string? TenantName { get; init; }

    /// <summary>Gets the domain, if any.</summary>
    public string? DomainName { get; init; }

    /// <summary>Gets the machine it came from.</summary>
    public string? MachineName { get; init; }

    /// <summary>Gets the address it came from, IPv4 or IPv6, or <see langword="null"/> when NetBrain sent none or not an address.</summary>
    public IPAddress? IpAddress { get; init; }

    /// <summary>Gets the browser or client, such as <c>Chrome</c>.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Gets the module, such as <c>Login</c>.</summary>
    public string? Module { get; init; }

    /// <summary>Gets what happened.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the entry's status, a number NetBrain's page leaves unexplained (0 in its examples).</summary>
    public int? Status { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
