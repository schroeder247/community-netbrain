// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceSettings;

/// <summary>Represents an API server a device uses through an API plugin (an API adapter, such as a cloud's).</summary>
/// <param name="Plugin">The API plugin's name.</param>
/// <param name="Server">The API server's name; none when <see langword="null"/>.</param>
public sealed record NetBrainApiServerAssignment(string Plugin, string? Server)
{
    /// <summary>Gets the front server that reaches the API server, as NetBrain reads it back.</summary>
    public string? FrontServer { get; init; }
}
