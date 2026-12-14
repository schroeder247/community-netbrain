// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Http;

/// <summary>The shapes of the API Server Management calls, generated at compile time with the same options as <see cref="NetBrainJsonContext"/>.</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(ApiServerCredentialRequest))]
[JsonSerializable(typeof(AwsAccountRequest))]
[JsonSerializable(typeof(AwsKeysRequest))]
[JsonSerializable(typeof(AzureAccountRequest))]
[JsonSerializable(typeof(ApiServersEnvelope))]
[JsonSerializable(typeof(AwsAccountsEnvelope))]
[JsonSerializable(typeof(AwsAccountEnvelope))]
[JsonSerializable(typeof(AzureAccountsEnvelope))]
[JsonSerializable(typeof(CreatedIdEnvelope))]
internal sealed partial class ApiServersJsonContext : JsonSerializerContext;
