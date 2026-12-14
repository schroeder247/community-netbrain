// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.TafLite;

/// <summary>Represents a Network Intent's results: its status codes, CSV tables, the commands' raw data and its maps.</summary>
public sealed record NetBrainIntentResult
{
    /// <summary>Gets the intent's id (<c>niId</c>).</summary>
    public string? IntentId { get; init; }

    /// <summary>Gets the intent's name (<c>niName</c>).</summary>
    public string? IntentName { get; init; }

    /// <summary>Gets the result's id (<c>niResultId</c>).</summary>
    public string? ResultId { get; init; }

    /// <summary>Gets when the intent ran (<c>timePoint</c>).</summary>
    public DateTimeOffset? TimePoint { get; init; }

    /// <summary>Gets the intent's status codes.</summary>
    public IReadOnlyList<string> StatusCodes { get; init => field = value ?? []; } = [];

    /// <summary>Gets its results as CSV tables.</summary>
    public IReadOnlyList<NetBrainIntentCsv> Csvs { get; init => field = value ?? []; } = [];

    /// <summary>Gets what each device answered each command (<c>rawDatas</c>).</summary>
    public IReadOnlyList<NetBrainIntentRawData> RawData { get; init => field = value ?? []; } = [];

    /// <summary>Gets the maps it drew.</summary>
    public IReadOnlyList<NetBrainIntentMap> Maps { get; init => field = value ?? []; } = [];

    /// <summary>Gets the ticket of a zip file of the results, when NetBrain answers one, for <see cref="NetBrainTafLiteClient.DownloadAsync"/>.</summary>
    public string? DownloadTicketId { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
