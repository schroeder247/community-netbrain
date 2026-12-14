// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>Represents the incident and task a TAF trigger made.</summary>
public sealed record NetBrainTafIncident
{
    /// <summary>Gets the incident's id, such as <c>100033</c>.</summary>
    public string? IncidentId { get; init; }

    /// <summary>Gets the incident's URL, relative to the server as NetBrain sends it (<c>i.html?id=100033</c>).</summary>
    public Uri? IncidentUrl { get; init; }

    /// <summary>Gets the incident's portal URL, relative to the server as NetBrain sends it.</summary>
    public Uri? IncidentPortalUrl { get; init; }

    /// <summary>Gets the tenant the task runs in.</summary>
    public string? TenantId { get; init; }

    /// <summary>Gets the domain the task runs in.</summary>
    public string? DomainId { get; init; }

    /// <summary>Gets the task's id, for <see cref="NetBrainTriggeredAutomationClient.GetResultAsync"/>.</summary>
    public string? TaskId { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
