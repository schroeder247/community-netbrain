// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Plugins;

/// <summary>Represents a scheduled plugin task: the plugins it runs, and when.</summary>
public sealed record NetBrainSchedulePluginTask
{
    /// <summary>Gets the task's id; send a new GUID to create one, so a failed create can still be found.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the task's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets whether the task is enabled.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets the task's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets when it runs.</summary>
    public NetBrainPluginSchedule? Schedule { get; init; }

    /// <summary>Gets the plugins it runs.</summary>
    public NetBrainPluginGroup? PluginGroup { get; init; }

    /// <summary>Gets its last run's id, as NetBrain answers it.</summary>
    public string? LastExecId { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}

/// <summary>The plugins a scheduled task runs.</summary>
public sealed record NetBrainPluginGroup
{
    /// <summary>Gets whether they run in parallel (NetBrain's default: no).</summary>
    public bool? IsParallel { get; init; }

    /// <summary>Gets the plugins.</summary>
    public IReadOnlyList<NetBrainScheduledPlugin> Plugins { get; init => field = value ?? []; } = [];
}

/// <summary>A plugin a scheduled task runs.</summary>
/// <param name="Path">The plugin's full path, with its <c>?domainId=</c> suffix, as NetBrain answers it; NetBrain does not check it.</param>
public sealed record NetBrainScheduledPlugin(string Path)
{
    /// <summary>Gets the input it is given.</summary>
    public string? Input { get; init; }

    /// <summary>Gets whether this entry is enabled.</summary>
    public bool? Enabled { get; init; }
}
