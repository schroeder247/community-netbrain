// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;

namespace Community.NetBrain.DeviceSettings;

/// <summary>
/// Represents which devices' shared settings to read, and which settings: every device of the working domain when no
/// hostname or management IP is given. NetBrain takes the hostnames when both are given.
/// </summary>
public sealed record NetBrainDeviceSettingsQuery
{
    /// <summary>Gets which settings to read.</summary>
    public NetBrainDeviceSettingsSection Section { get; init; }

    /// <summary>Gets the devices by hostname.</summary>
    public IReadOnlyList<string>? Hostnames { get; init; }

    /// <summary>Gets the devices by management IP address.</summary>
    public IReadOnlyList<IPAddress>? ManagementIps { get; init; }
}
