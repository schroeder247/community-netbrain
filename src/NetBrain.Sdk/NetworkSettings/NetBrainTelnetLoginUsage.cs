// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.NetworkSettings;

/// <summary>Represents how many devices use a Telnet/SSH login, and which.</summary>
public sealed record NetBrainTelnetLoginUsage
{
    /// <summary>Gets the login's alias.</summary>
    public string Alias { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the device count NetBrain answers.</summary>
    public int DeviceCount { get; init; }

    /// <summary>Gets the devices, every page of them.</summary>
    public IReadOnlyList<NetBrainNetworkSettingDevice> Devices { get; init => field = value ?? []; } = [];
}
