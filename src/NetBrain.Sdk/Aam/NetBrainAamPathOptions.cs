// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Aam;

/// <summary>An application path's advanced calculation options (<c>advancedOption</c>); NetBrain's defaults for any left <see langword="null"/>.</summary>
public sealed record NetBrainAamPathOptions
{
    /// <summary>Gets which settings to use, a number NetBrain's page leaves unexplained.</summary>
    public int? UseSettingType { get; init; }

    /// <summary>Gets whether to calculate in debug mode (NetBrain's default: no).</summary>
    public bool? DebugMode { get; init; }

    /// <summary>Gets whether to go on when an ACL denies the path (default: no).</summary>
    [JsonPropertyName("calcWhenDeniedByACL")]
    public bool? ContinueWhenDeniedByAcl { get; init; }

    /// <summary>Gets whether to go on when a policy denies the path (default: yes).</summary>
    [JsonPropertyName("calcWhenDeniedByPolicy")]
    public bool? ContinueWhenDeniedByPolicy { get; init; }

    /// <summary>Gets whether to calculate the layer 3 active path (default: no).</summary>
    [JsonPropertyName("calcL3ActivePath")]
    public bool? L3ActivePath { get; init; }

    /// <summary>Gets whether to use commands with arguments (default: no); sent as the examples spell it.</summary>
    [JsonPropertyName("useCommandsWithArguments")]
    public bool? UseCommandsWithArguments { get; init; }

    /// <summary>Gets whether to fix up the path (default: yes).</summary>
    public bool? EnablePathFixup { get; init; }

    /// <summary>Gets expert settings, as JSON text.</summary>
    public string? ExpertSettings { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
