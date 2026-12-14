// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Triggers;

/// <summary>
/// Represents how a triggered diagnosis opens its map (<c>map_setting.map_create_mode</c>). The mode must match the
/// trigger type of the API stub as defined in NetBrain, or NetBrain refuses the run.
/// </summary>
public enum NetBrainTriggerMapMode
{
    /// <summary>A device and its neighbors (<see cref="NetBrainTriggerDeviceMap"/>).</summary>
    DeviceAndNeighbors = 0,

    /// <summary>The site map of a device (<see cref="NetBrainTriggerSiteMap"/>).</summary>
    SiteMap = 1,

    /// <summary>A map that exists already (<see cref="NetBrainTriggerExistingMap"/>).</summary>
    ExistingMap = 2,

    /// <summary>A path between two devices (<see cref="NetBrainTriggerPathMap"/>).</summary>
    Path = 3,

    /// <summary>An empty map (<see cref="NetBrainTriggerEmptyMap"/>).</summary>
    EmptyMap = 4,

    /// <summary>The context map of a device that is not Cisco ACI (<see cref="NetBrainTriggerLegacyContextMap"/>).</summary>
    LegacyDeviceContext = 5,

    /// <summary>The context map of a Cisco ACI device (<see cref="NetBrainTriggerAciContextMap"/>).</summary>
    CiscoAciDeviceContext = 6,

    /// <summary>A map a Qapp draws (<see cref="NetBrainTriggerQappMap"/>).</summary>
    Qapp = 7,

    /// <summary>A map of several devices (<see cref="NetBrainTriggerDevicesMap"/>).</summary>
    MultipleDevices = 9,
}
