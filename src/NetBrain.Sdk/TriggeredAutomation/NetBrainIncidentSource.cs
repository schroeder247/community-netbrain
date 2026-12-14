// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>What raised an incident.</summary>
public sealed record NetBrainIncidentSource
{
    /// <summary>Gets when it happened.</summary>
    [JsonConverter(typeof(MomentConverter))]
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
