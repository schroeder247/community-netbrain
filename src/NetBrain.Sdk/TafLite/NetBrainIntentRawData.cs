// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>What a device answered a command a Network Intent ran.</summary>
public sealed record NetBrainIntentRawData
{
    /// <summary>Gets the device (<c>deviceName</c>, or <c>device</c> as one example writes it).</summary>
    public string? DeviceName { get; init; }

    /// <summary>Gets the command.</summary>
    public string? Command { get; init; }

    /// <summary>Gets the device's answer.</summary>
    public string? RawData { get; init; }
}
