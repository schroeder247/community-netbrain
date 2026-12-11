// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Devices;

namespace Community.NetBrain.Http.Wire;

/// <summary>A device as either release family writes it; <see cref="ToDevice"/> makes the one public shape.</summary>
internal sealed class DeviceWire
{
    public string? Id { get; set; }

    [JsonPropertyName("mgmtIP")]
    public string? ManagementIp { get; set; }

    public string? Name { get; set; }

    public string? Hostname { get; set; }

    public string? SubTypeName { get; set; }

    public string? DeviceTypeName { get; set; }

    [JsonPropertyName("fDiscoveryTime")]
    public string? FirstDiscoveryTime { get; set; }

    [JsonPropertyName("firstDiscoverTime")]
    public string? FirstDiscoverTime { get; set; }

    [JsonPropertyName("lDiscoveryTime")]
    public string? LastDiscoveryTime { get; set; }

    [JsonPropertyName("lastDiscoverTime")]
    public string? LastDiscoverTime { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Rest { get; set; }

    public NetBrainDevice ToDevice() => new()
    {
        Id = Id ?? string.Empty,
        Hostname = Name ?? Hostname ?? string.Empty,
        ManagementIp = string.IsNullOrEmpty(ManagementIp) ? null : ManagementIp,
        DeviceType = SubTypeName ?? DeviceTypeName,
        FirstDiscovered = Time(FirstDiscoveryTime ?? FirstDiscoverTime),
        LastDiscovered = Time(LastDiscoveryTime ?? LastDiscoverTime),
        Attributes = Rest is null
            ? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, JsonElement>(Rest, StringComparer.OrdinalIgnoreCase),
    };

    private static DateTimeOffset? Time(string? text) =>
        DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset value) ? value : null;
}

internal sealed class DevicesEnvelope : NetBrainEnvelope
{
    public List<DeviceWire>? Devices { get; set; }
}

internal sealed class DeviceAttributesEnvelope : NetBrainEnvelope
{
    public string? Hostname { get; set; }

    public Dictionary<string, JsonElement>? Attributes { get; set; }
}

internal sealed record SetDeviceAttributeRequest(string Hostname, string AttributeName, JsonElement AttributeValue);

internal sealed class DeviceConfigurationEnvelope : NetBrainEnvelope
{
    public string? Configuration { get; set; }

    public string? Time { get; set; }
}

internal sealed record DeleteDevicesRequest(
    [property: JsonPropertyName("IPs")] IReadOnlyList<string>? Ips,
    [property: JsonPropertyName("hostnames")] IReadOnlyList<string>? Hostnames);
