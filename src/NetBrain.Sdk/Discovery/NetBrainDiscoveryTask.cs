// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Discovery;

/// <summary>Represents a discovery task (<c>GET /V1/CMDB/Discovery/Tasks</c>).</summary>
public sealed record NetBrainDiscoveryTask
{
    /// <summary>Gets the task id.</summary>
    public string Id { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the task name.</summary>
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets whether the task is enabled.</summary>
    public bool Enable { get; init; }

    /// <summary>Gets the result of the last run, as the server words it.</summary>
    public string? LastStatus { get; init; }

    /// <summary>Gets the duration of the last run, as the server writes it.</summary>
    public JsonElement? LastRunSpan { get; init; }

    /// <summary>Gets the current status, as the server words it.</summary>
    [JsonPropertyName("curStatus")]
    public string? CurrentStatus { get; init; }

    /// <summary>Gets when the task runs next, as the server writes it.</summary>
    public string? NextRunTime { get; init; }

    /// <summary>Gets how often the task runs.</summary>
    public string? Frequency { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
