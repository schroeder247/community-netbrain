// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Discovery;

/// <summary>Represents a discovery task (<c>GET /V1/CMDB/Discovery/Tasks</c>).</summary>
public sealed record NetBrainDiscoveryTask
{
    /// <summary>Gets the task id.</summary>
    public string Id { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the task name.</summary>
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets whether the task is enabled.</summary>
    [JsonPropertyName("enable")]
    public bool Enabled { get; init; }

    /// <summary>Gets the result of the last run, as the server words it.</summary>
    public string? LastStatus { get; init; }

    /// <summary>Gets how long the last run took, or <see langword="null"/> when the server sent none or not a duration.</summary>
    /// <remarks>Read as <c>00:00:00</c>, as the example writes it, or as a number of seconds (the table types it an integer).</remarks>
    [JsonConverter(typeof(DurationConverter))]
    public TimeSpan? LastRunSpan { get; init; }

    /// <summary>Gets the current status, as the server words it.</summary>
    [JsonPropertyName("curStatus")]
    public string? CurrentStatus { get; init; }

    /// <summary>Gets when the task runs next (UTC when the server names no zone), or <see langword="null"/> when it sent none or not a time.</summary>
    /// <remarks>
    /// NetBrain writes it as <c>1/30/2019,2:00:00 PM</c>; its example answers <c>1/2/3000,12:00:00 AM</c> for tasks not
    /// started, which reads as that day (R12/Discovery Task Management/Get All Discovery Tasks API.md:83).
    /// </remarks>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? NextRunTime { get; init; }

    /// <summary>Gets how often the task runs, as the server words it, such as <c>Once</c> or <c>Weekly</c>; <see langword="default"/> when it sent none.</summary>
    public NetBrainDiscoveryFrequency Frequency { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
