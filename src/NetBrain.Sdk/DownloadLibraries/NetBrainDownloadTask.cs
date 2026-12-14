// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.DownloadLibraries;

/// <summary>Represents a task of a NetBrain Download library: its install state and prerequisites.</summary>
public sealed record NetBrainDownloadTask
{
    /// <summary>Gets the task's id, which installs and uninstalls take.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the task's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the folder that holds it.</summary>
    public string? Folder { get; init; }

    /// <summary>Gets its install state in the domain.</summary>
    public NetBrainDownloadTaskStatus? Status { get; init; }

    /// <summary>Gets whether it is no longer in the published library: it can be uninstalled but not installed.</summary>
    public bool? Deleted { get; init; }

    /// <summary>Gets the tasks it needs installed first, or in the same install, as <c>Folder/Task</c>.</summary>
    public IReadOnlyList<string> Prerequisites { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
