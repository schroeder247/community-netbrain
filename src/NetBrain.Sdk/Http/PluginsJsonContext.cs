// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http.Wire;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.Http;

/// <summary>The shapes of the Plugin calls, generated at compile time with the same options as <see cref="NetBrainJsonContext"/>.</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(PluginRequest))]
[JsonSerializable(typeof(PluginEnvelope))]
[JsonSerializable(typeof(PluginRunRequest))]
[JsonSerializable(typeof(PluginRunEnvelope))]
[JsonSerializable(typeof(PluginLogEnvelope))]
[JsonSerializable(typeof(NetBrainSchedulePluginTask))]
[JsonSerializable(typeof(SchedulePluginEnvelope))]
internal sealed partial class PluginsJsonContext : JsonSerializerContext;
