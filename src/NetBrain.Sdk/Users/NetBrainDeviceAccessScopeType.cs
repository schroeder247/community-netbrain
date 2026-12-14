// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>Names which devices a device access policy covers (<c>scope.type</c>).</summary>
public enum NetBrainDeviceAccessScopeType
{
    /// <summary>Every device.</summary>
    AllDevices = 0,

    /// <summary>The devices of the policy's sites.</summary>
    Sites = 1,
}
