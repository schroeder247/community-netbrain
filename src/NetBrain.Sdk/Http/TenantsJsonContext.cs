// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Http;

/// <summary>
/// The shapes of the tenant and domain management calls, generated at compile time with the same options as
/// <see cref="NetBrainJsonContext"/>: camelCase names read case-insensitively, numbers sent as strings accepted, null
/// values not written.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(CreatedTenantEnvelope))]
[JsonSerializable(typeof(CreatedDomainEnvelope))]
[JsonSerializable(typeof(TenantRequest))]
[JsonSerializable(typeof(V8TenantRequest))]
[JsonSerializable(typeof(DomainRequest))]
[JsonSerializable(typeof(V8DomainRequest))]
[JsonSerializable(typeof(TenantUsersRequest))]
[JsonSerializable(typeof(DomainUsersRequest))]
[JsonSerializable(typeof(DomainUserNamesRequest))]
[JsonSerializable(typeof(LicenseInfoEnvelope))]
[JsonSerializable(typeof(LicenseNodesEnvelope))]
[JsonSerializable(typeof(ShareResourcesRequest))]
[JsonSerializable(typeof(SharedResourcesEnvelope))]
[JsonSerializable(typeof(DomainLicenseUsageEnvelope))]
internal sealed partial class TenantsJsonContext : JsonSerializerContext;
