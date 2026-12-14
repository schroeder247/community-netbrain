// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Http;

/// <summary>
/// The shapes of the Shared Device Settings calls, generated at compile time with the same options as
/// <see cref="NetBrainJsonContext"/>. Most of their names are NetBrain's own mixed-case and underscored ones, written
/// out on each property.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(DeviceSettingsEnvelope))]
[JsonSerializable(typeof(BasicSettingsRequest))]
[JsonSerializable(typeof(CliSettingsRequest))]
[JsonSerializable(typeof(SnmpSettingsRequest))]
[JsonSerializable(typeof(ApiServerSettingsRequest))]
internal sealed partial class DeviceSettingsJsonContext : JsonSerializerContext;
