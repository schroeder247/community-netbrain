// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Http;

/// <summary>
/// Every shape the SDK reads or writes, generated at compile time (no reflection, so the library is trim- and AOT-safe).
/// Names are camelCase as NetBrain writes them and read case-insensitively, since its pages and replies disagree on
/// case (<c>IPs</c>, <c>ips</c>); numbers sent as strings are accepted; null values are not written.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    NumberHandling = JsonNumberHandling.AllowReadingFromString)]
[JsonSerializable(typeof(NetBrainEnvelope))]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(LoginRequest))]
[JsonSerializable(typeof(LoginEnvelope))]
[JsonSerializable(typeof(CurrentDomainRequest))]
[JsonSerializable(typeof(OAuthTokenReply))]
[JsonSerializable(typeof(ProductVersionEnvelope))]
[JsonSerializable(typeof(TenantsEnvelope))]
[JsonSerializable(typeof(DomainsEnvelope))]
[JsonSerializable(typeof(DevicesEnvelope))]
[JsonSerializable(typeof(DeviceAttributesEnvelope))]
[JsonSerializable(typeof(SetDeviceAttributeRequest))]
[JsonSerializable(typeof(DeviceConfigurationEnvelope))]
[JsonSerializable(typeof(DeleteDevicesRequest))]
[JsonSerializable(typeof(DeviceGroupsEnvelope))]
[JsonSerializable(typeof(CreateDeviceGroupRequest))]
[JsonSerializable(typeof(DeviceGroupCreatedEnvelope))]
[JsonSerializable(typeof(GroupMembersRequest))]
[JsonSerializable(typeof(GroupMembersEnvelope))]
[JsonSerializable(typeof(DiscoveryTasksEnvelope))]
[JsonSerializable(typeof(SeedsRequest))]
[JsonSerializable(typeof(SeedsEnvelope))]
[JsonSerializable(typeof(TaskStatusEnvelope))]
[JsonSerializable(typeof(DiscoveryResultsEnvelope))]
[JsonSerializable(typeof(LiveLogsEnvelope))]
[JsonSerializable(typeof(TaskCreatedEnvelope))]
[JsonSerializable(typeof(DiscoveryTaskRequest))]
[JsonSerializable(typeof(ConnectedSwitchPortEnvelope))]
[JsonSerializable(typeof(NeighborsEnvelope))]
[JsonSerializable(typeof(OneIpEnvelope))]
[JsonSerializable(typeof(CatalogWire))]
[JsonSerializable(typeof(Dictionary<string, string>))]
internal sealed partial class NetBrainJsonContext : JsonSerializerContext;
