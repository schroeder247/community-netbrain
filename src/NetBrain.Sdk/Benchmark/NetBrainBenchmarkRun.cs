// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Benchmark;

/// <summary>Represents one run of a benchmark task (<c>GET /V1/CMDB/Benchmark/Tasks/{taskname}/Runs</c>).</summary>
public sealed record NetBrainBenchmarkRun
{
    /// <summary>Gets the run's id, which names the run to the result calls.</summary>
    public string RunId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets when it started.</summary>
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>Gets when it ended; <see langword="null"/> while it runs.</summary>
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>Gets its state.</summary>
    public NetBrainBenchmarkTaskStatus Status { get; init; } = NetBrainBenchmarkTaskStatus.Unknown;

    /// <summary>Gets whether it has ended.</summary>
    public bool IsCompleted { get; init; }

    /// <summary>Gets whether a user stopped it (<c>isStopByUser</c>).</summary>
    public bool IsStoppedByUser { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
