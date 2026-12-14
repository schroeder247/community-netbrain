// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>Represents a device's configuration as NetBrain last retrieved it.</summary>
public sealed record NetBrainDeviceConfiguration
{
    /// <summary>Gets the device.</summary>
    public string Hostname { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the full configuration text.</summary>
    public string Configuration { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets when NetBrain last updated it, where the server says.</summary>
    public DateTimeOffset? RetrievedAt { get; init; }
}
