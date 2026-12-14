// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>Represents NetBrain's AI-written summary of a diagnosis (<c>insightMessage</c>, Get Trigger Result V2).</summary>
public sealed record NetBrainTafInsight
{
    /// <summary>Gets the diagnosis's conclusion.</summary>
    public string? Conclusion { get; init; }

    /// <summary>Gets the key findings, each naming the CLI commands behind it.</summary>
    public IReadOnlyList<string> KeyFindings { get; init => field = value ?? []; } = [];

    /// <summary>Gets the steps the diagnosis took, in order (<c>diagnosticCheckpoints</c>).</summary>
    [JsonPropertyName("diagnosticCheckpoints")]
    public IReadOnlyList<NetBrainTafCheckpoint> Checkpoints { get; init => field = value ?? []; } = [];

    /// <summary>Gets the URL of the whole diagnosis in NetBrain (<c>viewFullDiagnosis</c>), when it parses.</summary>
    [JsonIgnore]
    public Uri? FullDiagnosisUrl => Uri.TryCreate(FullDiagnosisLink, UriKind.RelativeOrAbsolute, out Uri? url) ? url : null;

    [JsonInclude]
    [JsonPropertyName("viewFullDiagnosis")]
    internal string? FullDiagnosisLink { get; set; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
