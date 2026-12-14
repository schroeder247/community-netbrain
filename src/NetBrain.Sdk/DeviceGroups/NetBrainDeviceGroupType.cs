// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceGroups;

/// <summary>
/// Classifies a device group. NetBrain does not document the codes; these are the values its examples show. Other values
/// occur (4 appears from V8.01 on) and are kept as their number.
/// </summary>
public enum NetBrainDeviceGroupType
{
    /// <summary>A shared (public) group, under <c>Shared Device Groups/</c>.</summary>
    Shared = 0,

    /// <summary>A private group.</summary>
    Private = 1,

    /// <summary>A group NetBrain maintains, under <c>System Device Groups/</c>.</summary>
    System = 2,
}
