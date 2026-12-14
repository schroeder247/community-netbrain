// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceSettings;

/// <summary>Represents an API server a device uses through an API plugin (an API adapter, such as a cloud's).</summary>
public sealed record NetBrainApiServerAssignment
{
    /// <summary>Gets the API plugin's name.</summary>
    public required string Plugin { get; init; }

    /// <summary>Gets the API server's name; none when <see langword="null"/>.</summary>
    public string? Server { get; init; }

    /// <summary>Gets the front server that reaches the API server, as NetBrain reads it back.</summary>
    public string? FrontServer { get; init; }
}
