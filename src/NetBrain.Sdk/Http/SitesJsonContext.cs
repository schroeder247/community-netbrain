// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http.Wire;
using Community.NetBrain.Sites;

namespace Community.NetBrain.Http;

/// <summary>
/// The Site Management shapes, generated at compile time with the options of <see cref="NetBrainJsonContext"/>: camelCase,
/// read case-insensitively, numbers accepted as strings, nulls not written.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(SiteInfoEnvelope))]
[JsonSerializable(typeof(ChildSitesEnvelope))]
[JsonSerializable(typeof(NetBrainSite))]
[JsonSerializable(typeof(NetBrainSiteProperties))]
[JsonSerializable(typeof(CreateSitesRequest))]
[JsonSerializable(typeof(SitePathRequest))]
[JsonSerializable(typeof(SiteDevicesRequest))]
[JsonSerializable(typeof(CommitSiteTransactionRequest))]
[JsonSerializable(typeof(UpdateSiteInfoRequest))]
[JsonSerializable(typeof(DynamicSearchRequest))]
internal sealed partial class SitesJsonContext : JsonSerializerContext;
