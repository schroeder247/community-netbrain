// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http.Wire;
using Community.NetBrain.Triggers;

namespace Community.NetBrain.Http;

/// <summary>
/// The shapes of Path Management, Path Browser, Map Management and Trigger Diagnosis, generated at compile time with the
/// same options as <see cref="NetBrainJsonContext"/>.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(GatewaysEnvelope))]
[JsonSerializable(typeof(PathTaskEnvelope))]
[JsonSerializable(typeof(PathStatusEnvelope))]
[JsonSerializable(typeof(PathResultEnvelope))]
[JsonSerializable(typeof(PathOverviewEnvelope))]
[JsonSerializable(typeof(PathStopEnvelope))]
[JsonSerializable(typeof(SavedPathsEnvelope))]
[JsonSerializable(typeof(CalculatePathRequest))]
[JsonSerializable(typeof(CalculatePathV8Request))]
[JsonSerializable(typeof(MapExportEnvelope))]
[JsonSerializable(typeof(TriggerRunRequest))]
[JsonSerializable(typeof(NetBrainTriggerResult))]
[JsonSerializable(typeof(JsonElement))]
internal sealed partial class PathsJsonContext : JsonSerializerContext;
