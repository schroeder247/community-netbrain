// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Triggers;

/// <summary>Represents the map a triggered diagnosis opened (<c>POST /V1/Triggers/Run</c>).</summary>
public sealed record NetBrainTriggerResult
{
    /// <summary>Gets the map's id.</summary>
    public string? MapId { get; init; }

    /// <summary>Gets the map's name.</summary>
    public string? MapName { get; init; }

    /// <summary>Gets NetBrain's map type code.</summary>
    /// <remarks>
    /// NetBrain's table calls it the map mode, as a string (R13/Trigger Diagnosis API/Trigger Diagnosis API.md:387); its
    /// examples answer the number 1 whatever the mode (same page, :399 and the notes after it).
    /// </remarks>
    public int? MapType { get; init; }

    /// <summary>
    /// Gets the map's address relative to the NetBrain web server, such as <c>map.html?t=…&amp;id=…</c>;
    /// <see cref="Maps.NetBrainMapsClient"/> takes it as it is.
    /// </summary>
    public Uri? MapUrl { get; init; }

    /// <summary>Gets the id of the path task, for a path map.</summary>
    public string? TaskId { get; init; }

    /// <summary>Gets the stub that ran.</summary>
    public string? StubName { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
