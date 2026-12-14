// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Sites;

/// <summary>Describes a site to create with <see cref="NetBrainSitesClient.CreateAsync"/>.</summary>
public sealed record NetBrainSiteDefinition
{
    /// <summary>Gets the new site's full path, such as <c>My Network/EMEA/Berlin</c>.</summary>
    [JsonPropertyName("sitePath")]
    [JsonConverter(typeof(SitePathConverter))]
    public required NetBrainSitePath Path { get; init; }

    /// <summary>Gets whether the site holds other sites (a container) rather than devices (a leaf).</summary>
    [JsonPropertyName("isContainer")]
    public required bool IsContainer { get; init; }
}
