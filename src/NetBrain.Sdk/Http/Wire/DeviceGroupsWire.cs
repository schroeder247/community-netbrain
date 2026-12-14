// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.DeviceGroups;

namespace Community.NetBrain.Http.Wire;

internal sealed class DeviceGroupsEnvelope : NetBrainEnvelope
{
    public List<NetBrainDeviceGroup>? DeviceGroups { get; set; }
}

internal sealed record CreateDeviceGroupRequest(string Name, string Type, string? Description);

internal sealed class DeviceGroupCreatedEnvelope : NetBrainEnvelope
{
    [JsonPropertyName("deviceGroupID")]
    public string? DeviceGroupId { get; set; }
}

internal sealed record GroupMembersRequest(IReadOnlyList<string> Devices);

internal sealed class GroupMembersEnvelope : NetBrainEnvelope
{
    public List<string>? Devices { get; set; }
}
