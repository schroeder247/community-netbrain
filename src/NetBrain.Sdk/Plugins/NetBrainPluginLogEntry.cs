// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Plugins;

/// <summary>A plugin run's log entry.</summary>
public sealed record NetBrainPluginLogEntry
{
    /// <summary>Gets the entry's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the run's id.</summary>
    public string? ExecId { get; init; }

    /// <summary>Gets the entry's level.</summary>
    public NetBrainPluginLogLevel? Level { get; init; }

    /// <summary>Gets the message (<c>msg</c>).</summary>
    [JsonPropertyName("msg")]
    public string? Message { get; init; }

    /// <summary>Gets when it was written.</summary>
    public DateTimeOffset? Time { get; init; }

    /// <summary>Gets the error's details, if any.</summary>
    public string? ErrorDetails { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}

/// <summary>A plugin log entry's level.</summary>
public enum NetBrainPluginLogLevel
{
    /// <summary>Debug.</summary>
    Debug = 0,

    /// <summary>Information.</summary>
    Information = 1,

    /// <summary>Warning.</summary>
    Warning = 2,

    /// <summary>Error.</summary>
    Error = 3,
}
