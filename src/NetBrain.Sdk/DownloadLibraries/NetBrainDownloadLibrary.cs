// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.DownloadLibraries;

/// <summary>Represents a NetBrain Download library visible in the domain, such as an assessment library.</summary>
public sealed record NetBrainDownloadLibrary
{
    /// <summary>Gets the library's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the library's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the library's version.</summary>
    public string? Version { get; init; }

    /// <summary>Gets the library's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets when it was published; NetBrain Download stores it without a time zone, read as UTC.</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? PublishTime { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
