// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Aam;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Http;

/// <summary>The shapes of the AAM calls, generated at compile time with the same options as <see cref="NetBrainJsonContext"/>.</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(AamApplicationRequest))]
[JsonSerializable(typeof(AamAddPathsRequest))]
[JsonSerializable(typeof(AamPathUpdateRequest))]
[JsonSerializable(typeof(AamBatchAddRequest))]
[JsonSerializable(typeof(List<AamSelection>))]
[JsonSerializable(typeof(AamApplicationEnvelope))]
[JsonSerializable(typeof(AamPathsEnvelope))]
[JsonSerializable(typeof(AamDataEnvelope<NetBrainAamBatchPath>))]
[JsonSerializable(typeof(AamDataEnvelope<AamSelectionWire>))]
[JsonSerializable(typeof(AamDataEnvelope<NetBrainAamReportEntry>))]
internal sealed partial class AamJsonContext : JsonSerializerContext;
