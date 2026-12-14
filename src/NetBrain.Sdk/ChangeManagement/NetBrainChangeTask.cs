// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a Change Management task as NetBrain reads it (R12.3 and later).</summary>
public sealed record NetBrainChangeTask
{
    /// <summary>Gets the runbook's id.</summary>
    public string RunbookId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the runbook's name.</summary>
    public string? RunbookName { get; init; }

    /// <summary>Gets the task's status, a number NetBrain's page leaves unexplained.</summary>
    public int? Status { get; init; }

    /// <summary>Gets who created it.</summary>
    public string? Creator { get; init; }

    /// <summary>Gets who approved it, or NetBrain's words for none (<c>Not Approved</c>).</summary>
    public string? Approver { get; init; }

    /// <summary>Gets who executed it, or NetBrain's words for none (<c>Not Executed</c>).</summary>
    public string? Executor { get; init; }

    /// <summary>Gets the id of its execution, once it has one.</summary>
    public string? TaskId { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
