// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.DataCenter;

/// <summary>Represents a Front Server Controller: its group, address, tenants, and whether it is connected.</summary>
public sealed record NetBrainFrontServerController
{
    /// <summary>Gets the controller's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets its group's name, or its own unique name when it is not in a group.</summary>
    public string? GroupName { get; init; }

    /// <summary>Gets its address.</summary>
    public string? Ip { get; init; }

    /// <summary>Gets its port.</summary>
    public int? Port { get; init; }

    /// <summary>Gets its timeout, as NetBrain sends it (a time in the table, a number in the examples).</summary>
    public string? Timeout { get; init; }

    /// <summary>Gets its description (<c>desc</c>).</summary>
    public string? Description { get; init; }

    /// <summary>Gets the tenants it serves.</summary>
    public IReadOnlyList<NetBrainFscTenant> Tenants { get; init => field = value ?? []; } = [];

    /// <summary>Gets whether it is connected.</summary>
    public bool? Connected { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
