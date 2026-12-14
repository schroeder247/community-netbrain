// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>A plugin a scheduled task runs.</summary>
public sealed record NetBrainScheduledPlugin
{
    /// <summary>Gets the plugin's full path, with its <c>?domainId=</c> suffix, as NetBrain answers it; NetBrain does not check it.</summary>
    public string Path { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the input it is given.</summary>
    public string? Input { get; init; }

    /// <summary>Gets whether this entry is enabled.</summary>
    public bool? Enabled { get; init; }
}
