// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>Represents the front server that reaches a device.</summary>
public sealed record NetBrainDeviceFrontServer
{
    /// <summary>Gets the device, as asked.</summary>
    public string Hostname { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the front server's alias.</summary>
    public string? Alias { get; init; }

    /// <summary>Gets the front server's IP address or hostname.</summary>
    public string? IpOrHostname { get; init; }
}
