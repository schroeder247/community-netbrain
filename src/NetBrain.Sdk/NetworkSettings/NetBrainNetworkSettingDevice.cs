// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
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

    /// <summary>Gets the management IP.</summary>
    public string? ManagementIp { get; init; }
}
