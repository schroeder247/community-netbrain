// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;

namespace Community.NetBrain.DeviceSettings;

/// <summary>
/// Names the device whose shared settings change: by hostname, by management IP, or by both, as NetBrain's examples
/// send them. NetBrain requires one of the two.
/// </summary>
public sealed record NetBrainDeviceKey
{
    /// <summary>Gets the device's hostname.</summary>
    public string? Hostname { get; init; }

    /// <summary>Gets the device's management IP address.</summary>
    public IPAddress? ManagementIp { get; init; }

    /// <summary>Names a device by hostname.</summary>
    /// <param name="hostname">The hostname.</param>
    /// <returns>The key.</returns>
    public static NetBrainDeviceKey ByHostname(string hostname)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hostname);
        return new() { Hostname = hostname };
    }

    /// <summary>Names a device by management IP address.</summary>
    /// <param name="managementIp">The management IP address.</param>
    /// <returns>The key.</returns>
    public static NetBrainDeviceKey ByManagementIp(IPAddress managementIp)
    {
        ArgumentNullException.ThrowIfNull(managementIp);
        return new() { ManagementIp = managementIp };
    }

    /// <summary>Answers the hostname, or else the management IP.</summary>
    /// <returns>The device's name for messages.</returns>
    public override string ToString() => Hostname ?? ManagementIp?.ToString() ?? string.Empty;
}
