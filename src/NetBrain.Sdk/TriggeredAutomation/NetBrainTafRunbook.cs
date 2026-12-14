// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>Represents a Change Management runbook a TAF Network Intent made.</summary>
public sealed record NetBrainTafRunbook
{
    /// <summary>Gets the runbook's id.</summary>
    public string? RunbookId { get; init; }

    /// <summary>Gets the runbook's name.</summary>
    public string? RunbookName { get; init; }

    /// <summary>Gets the runbook's URL, when NetBrain sends one that parses.</summary>
    [JsonIgnore]
    public Uri? RunbookUrl => Uri.TryCreate(RunbookLink, UriKind.RelativeOrAbsolute, out Uri? url) ? url : null;

    /// <summary>Gets the devices the runbook changes.</summary>
    public IReadOnlyList<string> DeviceNames { get; init => field = value ?? []; } = [];

    /// <summary>Gets whether the change is pre-approved.</summary>
    public bool? IsPreApproved { get; init; }

    [JsonInclude]
    [JsonPropertyName("runbookUrl")]
    internal string? RunbookLink { get; set; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
