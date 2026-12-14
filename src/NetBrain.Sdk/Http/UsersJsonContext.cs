// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Http;

/// <summary>
/// The shapes of the user, role, device access and external authentication calls, generated at compile time with the
/// same options as <see cref="NetBrainJsonContext"/>: camelCase names read case-insensitively (<c>UserData</c>,
/// <c>IPAddress</c>), numbers sent as strings accepted, null values not written.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(UsersEnvelope))]
[JsonSerializable(typeof(UserRequest))]
[JsonSerializable(typeof(UsageReportEnvelope))]
[JsonSerializable(typeof(UsageDetailsEnvelope))]
[JsonSerializable(typeof(SyncExternalUsersRequest))]
[JsonSerializable(typeof(RolesEnvelope))]
[JsonSerializable(typeof(RoleRequest))]
[JsonSerializable(typeof(DeviceAccessPoliciesEnvelope))]
[JsonSerializable(typeof(DeviceAccessPolicyRequest))]
[JsonSerializable(typeof(PolicyNamesEnvelope))]
[JsonSerializable(typeof(PolicyUsersEnvelope))]
[JsonSerializable(typeof(UserPoliciesRequest))]
[JsonSerializable(typeof(ExternalAuthenticationEnvelope))]
[JsonSerializable(typeof(SaveExternalAuthRequest))]
[JsonSerializable(typeof(SearchGroupRequest))]
[JsonSerializable(typeof(GroupSearchEnvelope))]
internal sealed partial class UsersJsonContext : JsonSerializerContext;
