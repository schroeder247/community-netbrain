// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text.Json;

namespace Community.NetBrain.DeviceSettings;

/// <summary>
/// Represents a device's shared settings as NetBrain reads them: those of the section asked for
/// (<see cref="NetBrainDeviceSettingsSection"/>), the others <see langword="null"/>.
/// </summary>
public sealed record NetBrainDeviceSettings
{
    /// <summary>Gets the device's hostname.</summary>
    public string Hostname { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the management IP address, or <see langword="null"/> when the server sent none or not an address.</summary>
    public IPAddress? ManagementIp { get; init; }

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

    /// <summary>Gets the CLI settings.</summary>
    public NetBrainCliSettings? Cli { get; init; }

    /// <summary>Gets the SNMP settings.</summary>
    public NetBrainSnmpSettings? Snmp { get; init; }

    /// <summary>Gets the API servers the device uses.</summary>
    public IReadOnlyList<NetBrainApiServerAssignment>? ApiServers { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties { get; init => field = value ?? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty; } = System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty;
}
