// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceSettings;

/// <summary>Names which of a device's shared settings to read; each is a call of its own.</summary>
public enum NetBrainDeviceSettingsSection
{
    /// <summary>All of them (<c>GET /V1/CMDB/SharedDeviceSettings</c>).</summary>
    All = 0,

    /// <summary>The CLI settings (<c>GET /V1/CMDB/SharedDeviceSettings/CLISetting</c>).</summary>
    Cli = 1,

    /// <summary>The SNMP settings (<c>GET /V1/CMDB/SharedDeviceSettings/SNMPSetting</c>).</summary>
    Snmp = 2,

    /// <summary>The API servers applied (<c>GET /V1/CMDB/SharedDeviceSettings/APIServerSetting</c>).</summary>
    ApiServers = 3,
}
