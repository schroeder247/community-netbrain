// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;

namespace Community.NetBrain.Discovery;

/// <summary>Represents the live access log of one device in a discovery run.</summary>
public sealed record NetBrainDiscoveryLiveLog
{
    /// <summary>Gets the management IP address.</summary>
    [JsonPropertyName("mgmtIP")]
    public string ManagementIp { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the log text.</summary>
    [JsonPropertyName("livelog")]
    public string? Log { get; init; }
}
