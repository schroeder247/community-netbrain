// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Discovery;

/// <summary>Represents the live access log of one device in a discovery run.</summary>
public sealed record NetBrainDiscoveryLiveLog
{
    /// <summary>Gets the device's management IP address, or <see langword="null"/> when the server sent none or not an address.</summary>
    [JsonPropertyName("mgmtIP")]
    [JsonConverter(typeof(AddressConverter))]
    public IPAddress? ManagementIp { get; init; }

    /// <summary>Gets the log text.</summary>
    [JsonPropertyName("livelog")]
    public string? Log { get; init; }
}
