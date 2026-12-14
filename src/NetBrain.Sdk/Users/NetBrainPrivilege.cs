// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>
/// Names a privilege a role grants, by the number NetBrain takes when a role is created or changed. NetBrain reads
/// roles back with privilege names instead (<see cref="NetBrainRole.Privileges"/>). Its Add Role page numbers only
/// these; any other number can be cast to this type.
/// </summary>
public enum NetBrainPrivilege
{
    /// <summary>No privilege; not a value NetBrain accepts.</summary>
    None = 0,

    /// <summary>Domain management.</summary>
    DomainManagement = 2,

    /// <summary>Managing the share policy (domain access and privileges of other users).</summary>
    SharePolicyManagement = 5,

    /// <summary>Device management.</summary>
    DeviceManagement = 6,

    /// <summary>Managing shared device groups.</summary>
    SharedDeviceGroupManagement = 7,

    /// <summary>Site management.</summary>
    SiteManagement = 8,

    /// <summary>Discovering and tuning network devices.</summary>
    DiscoverAndTuneDevices = 9,

    /// <summary>Scheduling benchmark tasks.</summary>
    ScheduleBenchmark = 11,

    /// <summary>Reaching the live network.</summary>
    AccessLiveNetwork = 15,

    /// <summary>Managing device settings.</summary>
    ManageDeviceSettings = 20,

    /// <summary>Managing network settings.</summary>
    ManageNetworkSettings = 21,

    /// <summary>Creating network changes.</summary>
    CreateNetworkChange = 23,

    /// <summary>Executing network changes.</summary>
    ExecuteNetworkChange = 24,
}
