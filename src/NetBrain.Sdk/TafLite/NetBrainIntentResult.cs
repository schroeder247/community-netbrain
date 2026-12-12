// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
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

/// <summary>A Network Intent result's CSV table.</summary>
/// <param name="FileName">The table's file name.</param>
/// <param name="Csv">The table, as CSV text.</param>
public sealed record NetBrainIntentCsv(string? FileName, string? Csv);

/// <summary>What a device answered a command a Network Intent ran.</summary>
/// <param name="DeviceName">The device (<c>deviceName</c>, or <c>device</c> as one example writes it).</param>
/// <param name="Command">The command.</param>
/// <param name="RawData">The device's answer.</param>
public sealed record NetBrainIntentRawData(string? DeviceName, string? Command, string? RawData);

/// <summary>A map a Network Intent drew.</summary>
/// <param name="Id">The map's id.</param>
/// <param name="Name">The map's name.</param>
/// <param name="Url">The map's URL, relative to the server as NetBrain sends it.</param>
/// <param name="Type">The map's kind, such as <c>Intent Map</c> or <c>External Map</c>.</param>
public sealed record NetBrainIntentMap(string? Id, string? Name, Uri? Url, string? Type);
