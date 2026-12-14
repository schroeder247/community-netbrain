// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.NetworkDefinitions;

/// <summary>A Network Definition to create or update: a device type and driver for an address range.</summary>
public sealed record NetBrainNetworkDefinitionSpec
{
    /// <summary>Gets the device type's name, such as <c>Cisco Router</c>.</summary>
    public required string DeviceTypeName { get; init; }

    /// <summary>Gets the driver's name.</summary>
    public required string DriverName { get; init; }

    /// <summary>Gets an address, or a range such as <c>172.24.31.0-172.24.32.0</c>.</summary>
    /// <remarks>
    /// Text, not an <see cref="System.Net.IPNetwork"/>: NetBrain's examples write an address or a range of two addresses,
    /// and <see cref="IsRegex"/> marks a regular expression (R12.3a/Network Definition/Create Network Definition.md:71, :97).
    /// </remarks>
    public required string IpAddressRange { get; init; }

    /// <summary>Gets whether the range is a regular expression (<c>isRegx</c>, sent by the cURL examples only); left out when <see langword="null"/>.</summary>
    public bool? IsRegex { get; init; }
}
