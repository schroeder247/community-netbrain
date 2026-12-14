// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>A plugin a scheduled task runs.</summary>
/// <param name="Path">The plugin's full path, with its <c>?domainId=</c> suffix, as NetBrain answers it; NetBrain does not check it.</param>
public sealed record NetBrainScheduledPlugin(string Path)
{
    /// <summary>Gets the input it is given.</summary>
    public string? Input { get; init; }

    /// <summary>Gets whether this entry is enabled.</summary>
    public bool? Enabled { get; init; }
}
