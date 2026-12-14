// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Aam;

/// <summary>A device an application runs on, with its weight; NetBrain ignores names its domain does not know.</summary>
public sealed record NetBrainAamDevice
{
    /// <summary>Gets the device's id, as NetBrain answers it.</summary>
    public string? DeviceId { get; init; }

    /// <summary>Gets the device's name.</summary>
    public string? DeviceName { get; init; }

    /// <summary>Gets the device's weight; NetBrain's default (10) when <see langword="null"/>.</summary>
    public int? Weight { get; init; }
}
