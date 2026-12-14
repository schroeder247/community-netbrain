// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceSettings;

/// <summary>
/// Names the device whose shared settings change: by hostname, by management IP, or by both, as NetBrain's examples
/// send them. NetBrain requires one of the two.
/// </summary>
/// <param name="Hostname">The device's hostname.</param>
/// <param name="ManagementIp">The device's management IP.</param>
public sealed record NetBrainDeviceKey(string? Hostname, string? ManagementIp)
{
    /// <summary>Names a device by hostname.</summary>
    /// <param name="hostname">The hostname.</param>
    /// <returns>The key.</returns>
    public static NetBrainDeviceKey ByHostname(string hostname)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        return new(hostname, null);
    }

    /// <summary>Names a device by management IP.</summary>
    /// <param name="managementIp">The management IP.</param>
    /// <returns>The key.</returns>
    public static NetBrainDeviceKey ByManagementIp(string managementIp)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(managementIp);
        return new(null, managementIp);
    }

    /// <summary>Answers the hostname, or else the management IP.</summary>
    /// <returns>The device's name for messages.</returns>
    public override string ToString() => Hostname ?? ManagementIp ?? string.Empty;
}
