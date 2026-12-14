// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Tenants;

/// <summary>Represents how many licence nodes one device type uses.</summary>
public sealed record NetBrainDeviceTypeCount
{
    /// <summary>Gets the device type, such as <c>Router</c>.</summary>
    public string DeviceTypeName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the nodes it uses.</summary>
    public int Amount { get; init; }
}
