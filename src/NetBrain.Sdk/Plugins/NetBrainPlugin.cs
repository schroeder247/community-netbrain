// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Plugins;

/// <summary>Represents a private plugin: its path, input settings and source files.</summary>
public sealed record NetBrainPlugin
{
    /// <summary>Gets the plugin's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the plugin's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the plugin's full path, with its <c>?domainId=</c> suffix: the value runs and schedules take, as it is.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the plugin's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets whether the plugin takes input.</summary>
    public bool? InputEnabled { get; init; }

    /// <summary>Gets the plugin's sample input.</summary>
    public string? InputSample { get; init; }

    /// <summary>Gets the plugin's source files.</summary>
    public IReadOnlyList<NetBrainPluginFile> Files { get; init => field = value ?? []; } = [];

    /// <summary>Gets who created it.</summary>
    public string? Author { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}

/// <summary>A plugin's source file: a Python script or a companion file.</summary>
/// <param name="Name">The file's name, such as <c>main.py</c>.</param>
/// <param name="Content">The file's text; NetBrain stores it as it is, without checking it.</param>
public sealed record NetBrainPluginFile(string Name, string Content);
