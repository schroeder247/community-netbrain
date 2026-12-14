// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>Names what a device access policy allows on its devices (<c>privileges</c>).</summary>
public enum NetBrainDeviceAccessPrivilege
{
    /// <summary>Nothing; not a value NetBrain accepts.</summary>
    None = 0,

    /// <summary>Viewing the devices' data.</summary>
    ViewData = 1,

    /// <summary>Executing network changes on the devices.</summary>
    ExecuteNetworkChange = 2,
}
