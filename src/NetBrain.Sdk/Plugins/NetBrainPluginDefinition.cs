// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>
/// A private plugin to create or update: an id NetBrain keeps (a new GUID creates, an existing one updates), a name, a
/// folder by id or path, and its source files.
/// </summary>
/// <param name="Id">The plugin's id: a new GUID to create it, its id to update it.</param>
/// <param name="Name">The plugin's name: letters, digits and underscores, not starting with a digit.</param>
public sealed record NetBrainPluginDefinition(string Id, string Name)
{
    /// <summary>Gets the folder's id; it wins over <see cref="ParentPath"/>.</summary>
    public string? ParentId { get; init; }

    /// <summary>Gets the folder's path, such as <c>/My Plugins/My Folder</c>, under <c>My Plugins</c> or <c>All Plugins</c>.</summary>
    public string? ParentPath { get; init; }

    /// <summary>Gets the plugin's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets whether the plugin takes input.</summary>
    public bool? InputEnabled { get; init; }

    /// <summary>Gets a sample input.</summary>
    public string? InputSample { get; init; }

    /// <summary>Gets the source files; at least one.</summary>
    public IReadOnlyList<NetBrainPluginFile> Files { get; init => field = value ?? []; } = [];
}
