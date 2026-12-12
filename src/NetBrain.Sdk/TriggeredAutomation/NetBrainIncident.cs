// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>
/// Represents an incident in the API Triggered Task Report (R11.1 and later). NetBrain's page names only its id and name;
/// the other fields are read from its example, and everything else is in <see cref="AdditionalProperties"/>.
/// </summary>
public sealed record NetBrainIncident
{
    /// <summary>Gets the incident's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the incident's alias.</summary>
    public string? Alias { get; init; }

    /// <summary>Gets the incident's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the incident's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the incident's status, a number NetBrain's page leaves unexplained.</summary>
    public int? Status { get; init; }

    /// <summary>Gets the incident's type, a number NetBrain's page leaves unexplained.</summary>
    public int? Type { get; init; }

    /// <summary>Gets what raised the incident: its template and task.</summary>
    public NetBrainIncidentSource? Source { get; init; }

    /// <summary>Gets how many maps it has.</summary>
    public int? MapCount { get; init; }

    /// <summary>Gets how many devices it covers.</summary>
    public int? DeviceCount { get; init; }

    /// <summary>Gets how many messages it has.</summary>
    public int? MessageCount { get; init; }

    /// <summary>Gets how many findings it has.</summary>
    public int? FindingCount { get; init; }

    /// <summary>Gets whether its Incident Portal is on.</summary>
    public bool? EnablePortal { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}

/// <summary>What raised an incident.</summary>
public sealed record NetBrainIncidentSource
{
    /// <summary>Gets when it happened.</summary>
    public DateTimeOffset? OccurredTime { get; init; }

    /// <summary>Gets the template's id.</summary>
    public string? TemplateId { get; init; }

    /// <summary>Gets the template's name.</summary>
    public string? TemplateName { get; init; }

    /// <summary>Gets the template's path.</summary>
    public string? TemplatePath { get; init; }

    /// <summary>Gets the task's id.</summary>
    public string? TaskId { get; init; }

    /// <summary>Gets the source's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
