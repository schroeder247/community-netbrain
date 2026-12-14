// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Sites;

/// <summary>
/// Represents a site in NetBrain's site tree (<c>GET /V1/CMDB/Sites/SiteInfo</c> and <c>/ChildSites</c>).
/// </summary>
public sealed record NetBrainSite
{
    /// <summary>Gets the site's id; the root site's id is known only from this reply.</summary>
    [JsonPropertyName("siteId")]
    public string Id { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the site's full path, such as <c>My Network/EMEA/Berlin</c>.</summary>
    [JsonPropertyName("sitePath")]
    public string Path { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the last part of <see cref="Path"/>, the site's own name.</summary>
    [JsonIgnore]
    public string Name
    {
        get
        {
            string path = Path.TrimEnd('/');
            return path[(path.AsSpan().LastIndexOf('/') + 1)..];
        }
    }

    /// <summary>Gets whether the site is the root, a container or a leaf; <see langword="null"/> when the server did not say.</summary>
    [JsonPropertyName("siteType")]
    public NetBrainSiteType? Type { get; init; }

    /// <summary>Gets whether the site holds other sites (the root and container sites) rather than devices.</summary>
    public bool IsContainer { get; init; }

    /// <summary>Gets the ids of the site's immediate child sites; <see langword="null"/> for a leaf site.</summary>
    [JsonPropertyName("children")]
    public IReadOnlyList<string>? ChildIds { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
