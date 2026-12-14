// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.AssessmentLibrary;

/// <summary>Represents an asset of the Golden Assessment Library: an assessment feature (AF) with its assessment rules (AR) as <see cref="Children"/>.</summary>
public sealed record NetBrainAssessmentAsset
{
    /// <summary>Gets the asset's id; an AF's id is what analyze, generate and uninstall take.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the asset's name, such as <c>NTP</c>.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the asset's kind: <see cref="NetBrainAssessmentAssetType.AssessmentFeature"/> or <see cref="NetBrainAssessmentAssetType.AssessmentRule"/>; <see langword="default"/> when NetBrain sent none.</summary>
    public NetBrainAssessmentAssetType Type { get; init; }

    /// <summary>Gets an AR's AF.</summary>
    public string? ParentId { get; init; }

    /// <summary>Gets the asset's version in the library.</summary>
    public string? LibraryVersion { get; init; }

    /// <summary>Gets the version installed in the domain, if any.</summary>
    public string? LocalVersion { get; init; }

    /// <summary>Gets the asset's library status, such as <see cref="NetBrainAssessmentAssetStatus.Installed"/>; <see langword="default"/> when the library gives none.</summary>
    public NetBrainAssessmentAssetStatus Status { get; init; }

    /// <summary>Gets where its relevant devices come from.</summary>
    public NetBrainAssessmentScope? RelevantDeviceScope { get; init; }

    /// <summary>Gets how many relevant devices analysis found.</summary>
    public int? RelevantDeviceCount { get; init; }

    /// <summary>Gets an AF's matching ARs.</summary>
    public IReadOnlyList<NetBrainAssessmentAsset> Children { get; init => field = value ?? []; } = [];

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
