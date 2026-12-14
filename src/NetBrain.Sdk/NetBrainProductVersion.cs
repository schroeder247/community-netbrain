// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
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

    /// <summary>Gets the build date as the server writes it.</summary>
    public string? Date { get; init; }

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

    /// <summary>
    /// Gets the NetBrain documentation release this server's version falls in, such as <c>R12.1</c>: the latest one
    /// that is not newer than it, or <see langword="null"/> when the version names no release this SDK knows.
    /// </summary>
    /// <remarks>
    /// Letter releases (R12.3a, R11.1b) are not told apart from the release they follow, since servers do not always
    /// report the letter: a server reporting 12.3 is read as R12.3a.
    /// </remarks>
    [JsonIgnore]
    public string? Release => ReleaseOf(ReleaseKey(ProductVersion) ?? ReleaseKey(SoftwareVersion));

    /// <summary>Answers the documentation release a release key falls in.</summary>
    internal static string? ReleaseOf(int? key)
    {
        if (key is null) return null;
        string? found = null;
        foreach (string release in Catalog.NetBrainEndpointCatalog.Default.DocVersions)
        {
            if (ReleaseKey(release) is int k && k <= key) found = release;
        }
        return found;
    }

    /// <summary>
    /// Answers a number that orders releases: <c>8.01</c>, <c>8.0.1</c> and <c>V8.01</c> are the same release, and
    /// from 10 on the third part is a hotfix, not a release, so <c>12.1.4</c> is <c>R12.1</c>. Letters are ignored.
    /// </summary>
    /// <param name="version">A version as a server reports it, or a documentation release such as <c>R12.3a</c>.</param>
    /// <returns>The key, or <see langword="null"/> when the string does not start with a release number.</returns>
    internal static int? ReleaseKey(string? version)
    {
        if (string.IsNullOrWhiteSpace(version)) return null;
        Match m = ReleaseParts().Match(version);
        if (!m.Success) return null;
        int major = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        int minor = 0, patch = 0;
        if (m.Groups[2].Success)
        {
            string text = m.Groups[2].Value;
            // 8.01 to 8.03 are 8.0.1 to 8.0.3.
            if (text.Length == 2 && text[0] == '0') patch = text[1] - '0';
            else minor = int.Parse(text, CultureInfo.InvariantCulture);
        }
        if (m.Groups[3].Success && major < 10) patch = int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture);
        return (major * 100 + Math.Min(minor, 99)) * 100 + Math.Min(patch, 99);
    }

    [GeneratedRegex(@"^\s*[RrVv]?(\d+)(?:\.(\d+))?(?:\.(\d+))?")]
    private static partial Regex ReleaseParts();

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
