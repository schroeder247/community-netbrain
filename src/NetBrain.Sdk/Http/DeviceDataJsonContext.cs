// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Http;

/// <summary>
/// The shapes of the device data calls (device schema attributes, device data, interfaces, modules, topology builds and
/// benchmark tasks), generated at compile time with the same options as <see cref="NetBrainJsonContext"/>.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(IReadOnlyList<AttributeColumnWire>))]
[JsonSerializable(typeof(AttributeDefinitionRequest))]
[JsonSerializable(typeof(DeviceRawDataEnvelope))]
[JsonSerializable(typeof(DeviceTableDataEnvelope))]
[JsonSerializable(typeof(FrontServerEnvelope))]
[JsonSerializable(typeof(TopologyBuildEnvelope))]
[JsonSerializable(typeof(TopologyBuildStatusEnvelope))]
[JsonSerializable(typeof(InterfacesEnvelope))]
[JsonSerializable(typeof(InterfaceAttributesEnvelope))]
[JsonSerializable(typeof(SetInterfaceAttributeRequest))]
[JsonSerializable(typeof(ModulesEnvelope))]
[JsonSerializable(typeof(ModuleAttributesEnvelope))]
[JsonSerializable(typeof(SetModuleAttributeRequest))]
[JsonSerializable(typeof(DeleteModuleAttributeRequest))]
[JsonSerializable(typeof(BenchmarkTaskRequest))]
[JsonSerializable(typeof(BenchmarkRunsEnvelope))]
[JsonSerializable(typeof(BenchmarkDeviceListRequest))]
[JsonSerializable(typeof(BenchmarkDeviceListEnvelope))]
[JsonSerializable(typeof(BenchmarkDeviceInfoRequest))]
[JsonSerializable(typeof(BenchmarkDeviceInfoEnvelope))]
internal sealed partial class DeviceDataJsonContext : JsonSerializerContext;
