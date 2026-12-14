// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.DataCenter;
using Community.NetBrain.NetworkDefinitions;

namespace Community.NetBrain.Http.Wire;

internal sealed record NetworkDefinitionRequest(
    [property: JsonPropertyName("ID")] string? Id,
    [property: JsonPropertyName("devSubTypeName")] string DeviceTypeName,
    [property: JsonPropertyName("devDriverName")] string DriverName,
    [property: JsonPropertyName("ipAddrRange")] string IpAddressRange,
    [property: JsonPropertyName("isRegx")] bool? IsRegex);

internal sealed record NetworkDefinitionIdRequest([property: JsonPropertyName("ID")] string Id);

internal sealed class NetworkDefinitionsEnvelope : NetBrainEnvelope
{
    public List<NetBrainNetworkDefinition>? NetworkDefinitions { get; set; }

    public bool? HasMore { get; set; }
}

internal sealed class SuccessEnvelope : NetBrainEnvelope
{
    [JsonPropertyName("success")]
    public bool? Succeeded { get; set; }
}

internal sealed record DataCenterSwitchRequest(int Operation, int Timeout);

internal sealed record MigrateTenantsRequest(IReadOnlyList<string> TenantNames, [property: JsonPropertyName("targetFSC")] string TargetFsc);

internal sealed record TransferTenantsRequest([property: JsonPropertyName("sourceFSC")] string SourceFsc, [property: JsonPropertyName("targetFSC")] string TargetFsc);

internal sealed class DataCenterStatusEnvelope : NetBrainEnvelope
{
    public int? Status { get; set; }
}

internal sealed class FrontServersEnvelope : NetBrainEnvelope
{
    public List<NetBrainFrontServer>? Items { get; set; }
}

internal sealed class FrontServerControllersEnvelope : NetBrainEnvelope
{
    public List<FrontServerControllerWire>? Items { get; set; }
}

internal sealed class FrontServerControllerWire
{
    public string? Name { get; set; }

    public string? GroupName { get; set; }

    public string? Ip { get; set; }

    public int? Port { get; set; }

    [JsonConverter(typeof(TextOrNumberConverter))]
    public string? Timeout { get; set; }

    public string? Desc { get; set; }

    public List<NetBrainFscTenant>? Tenants { get; set; }

    public NetBrainFscTenant? TenantInfo { get; set; }

    public bool? Connected { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Rest { get; set; }

    public NetBrainFrontServerController ToController() => new()
    {
        Name = Name,
        GroupName = GroupName,
        Ip = NetBrainValues.Address(Ip),
        Port = Port,
        Timeout = Timeout,
        Description = string.IsNullOrEmpty(Desc) ? null : Desc,
        Tenants = Tenants ?? (TenantInfo is { } one ? [one] : []),
        Connected = Connected,
        Extra = Rest,
    };
}
