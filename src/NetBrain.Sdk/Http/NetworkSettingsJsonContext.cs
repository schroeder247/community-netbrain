// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Http;

/// <summary>The shapes of the Network Setting calls, generated at compile time with the same options as <see cref="NetBrainJsonContext"/>.</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(NetworkSettingsRequest))]
[JsonSerializable(typeof(CliLoginCredentialRequest))]
[JsonSerializable(typeof(TelnetLoginsEnvelope))]
[JsonSerializable(typeof(NetworkSettingsEnvelope))]
[JsonSerializable(typeof(NetworkSettingDevicesEnvelope))]
[JsonSerializable(typeof(TelnetLoginUsageEnvelope))]
internal sealed partial class NetworkSettingsJsonContext : JsonSerializerContext;
