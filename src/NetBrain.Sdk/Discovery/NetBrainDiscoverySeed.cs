// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Discovery;

/// <summary>
/// Represents a seed to add to a discovery task: a device's management address or a subnet, and optionally how to reach
/// it. The passwords and the SNMP community are secrets: they are sent, never printed (<see cref="ToString"/> leaves them out).
/// </summary>
public sealed record NetBrainDiscoverySeed
{
    /// <summary>Gets the device's management IP address, or (R12.3 and later) a subnet such as <c>10.1.4.0/24</c>.</summary>
    /// <remarks>
    /// Text, not an <see cref="System.Net.IPAddress"/>: from R12.3 NetBrain takes an address or a subnet with a prefix of
    /// 22 to 32 here (R12.3/Discovery Task Management/Add Seed IPs to Discovery Task API.md:30).
    /// </remarks>
    [JsonPropertyName("mgmtIP")]
    public required string ManagementIp { get; init; }

    /// <summary>Gets how to reach the device's command line; <see langword="null"/> discovers over SNMP.</summary>
    public NetBrainCliType? CliType { get; init; }

    /// <summary>Gets the user name for the device.</summary>
    [JsonPropertyName("username")]
    public string? UserName { get; init; }

    /// <summary>Gets the password for the device; a secret.</summary>
    public string? Password { get; init; }

    /// <summary>Gets the user name for privilege mode.</summary>
    [JsonPropertyName("privilegeUsername")]
    public string? PrivilegeUserName { get; init; }

    /// <summary>Gets the password for privilege mode; a secret.</summary>
    public string? PrivilegePassword { get; init; }

    /// <summary>Gets whether discovery uses only the credentials given here.</summary>
    public bool? DesignatedCredentials { get; init; }

    /// <summary>Gets the SNMP community; a secret.</summary>
    [JsonPropertyName("snmpCommunityString")]
    public string? SnmpCommunity { get; init; }

    /// <summary>Gets the front server or front server group that reaches the device, by its alias.</summary>
    /// <remarks>
    /// Sent as <c>frontServerOrGroupAlias</c> to 8.x and R11, as <c>frontServerOrGroupId</c> to R13, and under both names to
    /// R12, whose R12.3 renamed it (docs/upstream-defects.md, NB-API-085).
    /// </remarks>
    public string? FrontServerOrGroupId { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the secrets.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("ManagementIp = ").Append(ManagementIp);
        if (CliType is { } cli) builder.Append(", CliType = ").Append(cli);
        if (UserName is not null) builder.Append(", UserName = ").Append(UserName);
        if (FrontServerOrGroupId is not null) builder.Append(", FrontServerOrGroupId = ").Append(FrontServerOrGroupId);
        return true;
    }
}
