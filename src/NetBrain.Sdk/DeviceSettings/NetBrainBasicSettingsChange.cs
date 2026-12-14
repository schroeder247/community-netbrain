// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceSettings;

/// <summary>
/// Represents a change to a device's basic settings (<c>PUT /V1/CMDB/SharedDeviceSettings/BasicSetting</c>): its front
/// server, its locks and its live status. What is <see langword="null"/> is not sent.
/// </summary>
/// <remarks>
/// From R10.1 a device has three locks: its management IP, its front server and its CLI, SNMP and API settings. The
/// single <see cref="Locked"/> of earlier releases is still taken. The third lock is sent as <c>Locked_cli_snmp_api</c>,
/// as every example writes it; the read table calls it <c>Locked_liveAccess</c> (docs/upstream-defects.md, NB-API-068).
/// </remarks>
public sealed record NetBrainBasicSettingsChange
{
    /// <summary>Gets the front server's name (NetBrain's <c>ApplianceId</c>).</summary>
    public string? FrontServer { get; init; }

    /// <summary>Gets whether the device's settings are locked, the one lock before R10.1.</summary>
    public bool? Locked { get; init; }

    /// <summary>Gets whether the management IP is locked (R10.1 and later).</summary>
    public bool? ManagementIpLocked { get; init; }

    /// <summary>Gets whether the front server is locked (R10.1 and later).</summary>
    public bool? FrontServerLocked { get; init; }

    /// <summary>Gets whether the CLI, SNMP and API settings are locked (R10.1 and later).</summary>
    public bool? LiveAccessLocked { get; init; }

    /// <summary>Gets the live status, as NetBrain numbers it.</summary>
    public int? LiveStatus { get; init; }
}
