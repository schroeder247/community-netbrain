// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>Represents current-baseline data of a device as NetBrain last retrieved it.</summary>
public sealed record NetBrainDeviceData
{
    /// <summary>Gets the device, as it was asked for (hostname, or management address when no hostname was given).</summary>
    public string Device { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets what was read.</summary>
    public NetBrainDeviceDataKind Kind { get; init; }

    /// <summary>Gets the data as text: the configuration, the table or the command's output.</summary>
    public string Content { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets when NetBrain retrieved it, or <see langword="null"/> when the server did not say.</summary>
    public DateTimeOffset? RetrievedAt { get; init; }
}
