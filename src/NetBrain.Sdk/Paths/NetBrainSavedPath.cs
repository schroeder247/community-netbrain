// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Paths;

/// <summary>Represents a path saved in NetBrain's Path Browser (<c>GET /V1/CMDB/PathBrowser/Paths</c>, R10.1 and later).</summary>
/// <remarks>Without all attributes NetBrain sends only <see cref="ApplicationName"/> and <see cref="Name"/>.</remarks>
public sealed record NetBrainSavedPath
{
    /// <summary>Gets the application the path belongs to.</summary>
    public string? ApplicationName { get; init; }

    /// <summary>Gets the path's name.</summary>
    [JsonPropertyName("pathName")]
    public string? Name { get; init; }

    /// <summary>Gets the source's address, as NetBrain writes it.</summary>
    /// <remarks>
    /// Text, not an address: Path Browser lists AAM's application paths, whose source and destination NetBrain also
    /// answers as a device's name (R13/AAM (Application Assurance Module)/Add Path to Application.md:148).
    /// </remarks>
    [JsonPropertyName("sourceIP")]
    public string? SourceIp { get; init; }

    /// <summary>Gets the destination's address, as NetBrain writes it.</summary>
    [JsonPropertyName("destinationIP")]
    public string? DestinationIp { get; init; }

    /// <summary>Gets the multicast group.</summary>
    public string? Group { get; init; }

    /// <summary>Gets the protocol, by name, such as <c>IP</c>.</summary>
    public string? Protocol { get; init; }

    /// <summary>Gets how the path's last run ended, such as <c>Succeeded</c>.</summary>
    public string? LastResult { get; init; }

    /// <summary>Gets how the latest path compares with the golden path (R12.1 and later); <see langword="default"/> when NetBrain sent none.</summary>
    public NetBrainPathComparison CompareWithGolden { get; init; }

    /// <summary>Gets how the latest path compares with the one before (R12.1 and later); <see langword="default"/> when NetBrain sent none.</summary>
    public NetBrainPathComparison CompareWithLast { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
