// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.NetworkDefinitions;

/// <summary>A Network Definition to create or update: a device type and driver for an address range.</summary>
/// <param name="DeviceTypeName">The device type's name, such as <c>Cisco Router</c>.</param>
/// <param name="DriverName">The driver's name.</param>
/// <param name="IpAddressRange">An address, or a range such as <c>172.24.31.0-172.24.32.0</c>.</param>
public sealed record NetBrainNetworkDefinitionSpec(string DeviceTypeName, string DriverName, string IpAddressRange)
{
    /// <summary>Gets whether the range is a regular expression (<c>isRegx</c>, sent by the cURL examples only); left out when <see langword="null"/>.</summary>
    public bool? IsRegex { get; init; }
}
