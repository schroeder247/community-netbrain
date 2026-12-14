// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.TriggeredAutomation;

/// <summary>Represents one Network Intent's run in a TAF task (<c>NIResults</c>); the fields after <see cref="Messages"/> come from Get Trigger Result V2 only.</summary>
public sealed record NetBrainTafIntentResult
{
    /// <summary>Gets the Network Intent's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the Network Intent's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the result's id (<c>niResultId</c>).</summary>
    [JsonPropertyName("niResultId")]
    public string? ResultId { get; init; }

    /// <summary>Gets the Network Intent's map id.</summary>
    public string? MapId { get; init; }

    /// <summary>Gets the Network Intent's map name.</summary>
    public string? MapName { get; init; }

    /// <summary>Gets its status code messages: alerts only, when it raised any.</summary>
    public IReadOnlyList<NetBrainTafMessage> Messages { get; init => field = value ?? []; } = [];

    /// <summary>Gets whether it is the home Network Intent (<c>isHomeNI</c>).</summary>
    [JsonPropertyName("isHomeNI")]
    public bool? IsHomeIntent { get; init; }

    /// <summary>Gets whether it is a repeat run.</summary>
    public bool? IsRepeat { get; init; }

    /// <summary>Gets the time between repeat runs.</summary>
    /// <remarks>NetBrain sends it in minutes (R13/TAF (Triggered Automation Framework)/3b - Get Trigger Result V2 API.md:92).</remarks>
    [JsonConverter(typeof(MinutesConverter))]
    public TimeSpan? RepeatInterval { get; init; }

    /// <summary>Gets how many times it has run, for repeat runs (<c>currentTimes</c>).</summary>
    [JsonPropertyName("currentTimes")]
    public int? RunCount { get; init; }

    /// <summary>Gets when the result was made (<c>niResultTime</c>).</summary>
    [JsonPropertyName("niResultTime")]
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? ResultTime { get; init; }

    /// <summary>Gets the Triggered Diagnosis's id.</summary>
    public string? DiagnosisId { get; init; }

    /// <summary>Gets the Triggered Diagnosis's name.</summary>
    public string? DiagnosisName { get; init; }

    /// <summary>Gets whether it ran as the primary diagnosis or a follow-up.</summary>
    public NetBrainTafDiagnosisType? DiagnosisType { get; init; }

    /// <summary>Gets the output map's id.</summary>
    public string? OutputMapId { get; init; }

    /// <summary>Gets the output map's name.</summary>
    public string? OutputMapName { get; init; }

    /// <summary>Gets the dashboard's id.</summary>
    public string? DashboardId { get; init; }

    /// <summary>Gets the dashboard's name.</summary>
    public string? DashboardName { get; init; }

    /// <summary>Gets its Change Management outcomes (<c>cmResults</c>).</summary>
    [JsonPropertyName("cmResults")]
    public IReadOnlyList<NetBrainTafChangeResult> ChangeResults { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
