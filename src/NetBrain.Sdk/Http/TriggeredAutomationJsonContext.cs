// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http.Wire;
using Community.NetBrain.TriggeredAutomation;

namespace Community.NetBrain.Http;

/// <summary>The shapes of the TAF and Incident Report calls, generated at compile time with the same options as <see cref="NetBrainJsonContext"/>.</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(TafRequest))]
[JsonSerializable(typeof(TafDiagnosisRequest))]
[JsonSerializable(typeof(NetBrainItSystemModel))]
[JsonSerializable(typeof(PortalTicketRequest))]
[JsonSerializable(typeof(PermissionRequest))]
[JsonSerializable(typeof(IncidentReportRequest))]
[JsonSerializable(typeof(TafIncidentEnvelope))]
[JsonSerializable(typeof(TafResultEnvelope))]
[JsonSerializable(typeof(TafDiagnosesEnvelope))]
[JsonSerializable(typeof(PortalTicketEnvelope))]
[JsonSerializable(typeof(PermissionEnvelope))]
[JsonSerializable(typeof(List<NetBrainIncident>))]
internal sealed partial class TriggeredAutomationJsonContext : JsonSerializerContext;
