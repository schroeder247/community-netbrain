// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Community.NetBrain;

/// <summary>Represents the release a NetBrain server reports (<c>GET /V1/System/ProductVersion</c>).</summary>
public sealed partial record NetBrainProductVersion
{
    /// <summary>Gets the product version, such as <c>12.1</c> or <c>8.01</c>.</summary>
    public string ProductVersion { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the software build version, such as <c>8.0.01</c>.</summary>
    public string? SoftwareVersion { get; init; }

    /// <summary>Gets the build's date, or <see langword="null"/> when the server sent none or not a time.</summary>
    public DateTimeOffset? Date { get; init; }

    /// <summary>Gets the build's source revision.</summary>
    public string? GitVersion { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }

    /// <summary>
    /// Gets the release family whose service talks to this server, or <see langword="null"/> when neither version string
    /// starts with a release number.
    /// </summary>
    [JsonIgnore]
    public NetBrainServiceVersion? ServiceVersion => FamilyOf(ProductVersion) ?? FamilyOf(SoftwareVersion);

    /// <summary>Answers the family a version string such as <c>11.1b</c>, <c>10.1.2</c> or a documentation release such as <c>V8.03</c> belongs to.</summary>
    /// <param name="version">The version as a server reports it.</param>
    /// <returns>The family, or <see langword="null"/> when the string does not start with a release number.</returns>
    internal static NetBrainServiceVersion? FamilyOf(string? version)
    {
        if (string.IsNullOrWhiteSpace(version)) return null;
        Match m = ReleaseNumber().Match(version);
        if (!m.Success) return null;
        int major = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        int minor = m.Groups[2].Success ? int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : 0;
        return major switch
        {
            >= 13 => NetBrainServiceVersion.R13,
            12 => NetBrainServiceVersion.R12,
            11 => NetBrainServiceVersion.R11,
            10 when minor >= 1 => NetBrainServiceVersion.R11,
            _ => NetBrainServiceVersion.V8,
        };
    }

    [GeneratedRegex(@"^\s*[RrVv]?(\d+)(?:\.(\d+))?")]
    private static partial Regex ReleaseNumber();
}
