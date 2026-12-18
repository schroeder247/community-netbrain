// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Discovery;

/// <summary>
/// Represents a seed to add to a discovery task: a device's management address or a subnet, and optionally how to reach
/// it. The passwords and the SNMP community are secrets: they are sent, never printed (<see cref="ToString"/> leaves them out).
/// </summary>
/// <param name="ManagementIp">The device's management IP address, or a subnet.</param>
public sealed record NetBrainDiscoverySeed([property: JsonPropertyName("mgmtIP")] string ManagementIp)
{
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

    /// <summary>Gets the front server or front server group that reaches the device.</summary>
    public string? FrontServerOrGroupId { get; init; }

    /// <summary>
    /// Gets the front server or front server group that reaches the device, by its alias (<c>frontServerOrGroupAlias</c>);
    /// NetBrain documents it on 8.x only, where it can stand in for <see cref="FrontServerOrGroupId"/>.
    /// </summary>
    public string? FrontServerOrGroupAlias { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the secrets.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("ManagementIp = ").Append(ManagementIp);
        if (CliType is { } cli) builder.Append(", CliType = ").Append(cli);
        if (UserName is not null) builder.Append(", UserName = ").Append(UserName);
        if (FrontServerOrGroupId is not null) builder.Append(", FrontServerOrGroupId = ").Append(FrontServerOrGroupId);
        if (FrontServerOrGroupAlias is not null) builder.Append(", FrontServerOrGroupAlias = ").Append(FrontServerOrGroupAlias);
        return true;
    }
}
