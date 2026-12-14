// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.NetworkSettings;

/// <summary>Represents a device that uses a Telnet/SSH login (Check Device Count).</summary>
public sealed record NetBrainNetworkSettingDevice
{
    /// <summary>Gets the hostname.</summary>
    public string Hostname { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the vendor.</summary>
    public string? Vendor { get; init; }

    /// <summary>Gets the model.</summary>
    public string? Model { get; init; }

    /// <summary>Gets the management IP address, or <see langword="null"/> when the server sent none or not an address.</summary>
    [JsonConverter(typeof(AddressConverter))]
    public IPAddress? ManagementIp { get; init; }
}
