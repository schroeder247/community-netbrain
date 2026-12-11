// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;

namespace Community.NetBrain.Sites;

/// <summary>Describes a site to create with <see cref="NetBrainSitesClient.CreateAsync"/>.</summary>
/// <param name="Path">The new site's full path, such as <c>My Network/EMEA/Berlin</c>.</param>
/// <param name="IsContainer">Whether the site holds other sites (a container) rather than devices (a leaf).</param>
public sealed record NetBrainSiteDefinition(
    [property: JsonPropertyName("sitePath")] string Path,
    [property: JsonPropertyName("isContainer")] bool IsContainer);
