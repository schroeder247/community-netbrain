// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>Represents a parameter a Triggered Diagnosis takes when triggered by hand.</summary>
public sealed record NetBrainTafDiagnosisParameter
{
    /// <summary>Gets the parameter's name, the key a manual trigger gives it under.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the parameter's prompt.</summary>
    public string? Prompt { get; init; }

    /// <summary>Gets the parameter's hint.</summary>
    public string? Hint { get; init; }

    /// <summary>Gets whether the trigger may type a value.</summary>
    public bool? AllowInput { get; init; }

    /// <summary>Gets whether the parameter must be given.</summary>
    public bool? IsMandatory { get; init; }

    /// <summary>Gets whether several of <see cref="DataScope"/> may be chosen.</summary>
    public bool? CanMultiChoice { get; init; }

    /// <summary>Gets the values to choose from, if any.</summary>
    public IReadOnlyList<string> DataScope { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
