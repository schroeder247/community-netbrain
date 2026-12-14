// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceTuning;

/// <summary>
/// Represents which devices to tune (try reaching), and which checks to make; what is <see langword="null"/> is not
/// sent, NetBrain's default.
/// </summary>
public sealed record NetBrainTuneRequest
{
    /// <summary>Gets the devices, by hostname; every device when <see langword="null"/>.</summary>
    public IReadOnlyList<string>? Hostnames { get; init; }

    /// <summary>Gets whether the device's IP is pinged.</summary>
    public bool? CheckPing { get; init; }

    /// <summary>Gets whether SNMP is tried.</summary>
    public bool? CheckSnmp { get; init; }

    /// <summary>Gets whether the CLI login is tried.</summary>
    public bool? CheckCliLogin { get; init; }

    /// <summary>Gets whether the privileged (enable) mode is tried.</summary>
    public bool? CheckCliEnable { get; init; }
}
