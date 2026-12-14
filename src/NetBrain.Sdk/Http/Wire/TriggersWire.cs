// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Paths;
using Community.NetBrain.Triggers;

namespace Community.NetBrain.Http.Wire;

/// <summary>The Trigger Run body: the typed sections, then any further sections written as given.</summary>
internal sealed class TriggerRunRequest
{
    private static readonly string[] s_typed = ["domain_setting", "basic_setting"];

    [JsonPropertyName("domain_setting")]
    public required TriggerDomainWire DomainSetting { get; init; }

    [JsonPropertyName("basic_setting")]
    public required TriggerBasicWire BasicSetting { get; init; }

    [JsonPropertyName("map_setting")]
    public TriggerMapWire? MapSetting { get; init; }

    // Written after the typed sections, each as its own top-level property.
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Sections { get; set; }

    public static TriggerRunRequest From(NetBrainTriggerRequest request)
    {
        if (request.MaxWaiting is { } wait && wait <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(request), wait, "MaxWaiting must be positive.");
        string tenantId = Named(request.TenantId, nameof(request.TenantId)), domainId = Named(request.DomainId, nameof(request.DomainId));
        string stubName = Named(request.StubName, nameof(request.StubName)), user = Named(request.User, nameof(request.User));
        foreach (string name in request.AdditionalSettings?.Keys ?? [])
        {
            if (s_typed.Contains(name, StringComparer.OrdinalIgnoreCase) || (request.Map is not null && string.Equals(name, "map_setting", StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("AdditionalSettings repeats '" + name + "', which the request's own properties write.", nameof(request));
        }
        return new TriggerRunRequest
        {
            DomainSetting = new TriggerDomainWire(tenantId, domainId),
            BasicSetting = new TriggerBasicWire(request.TriggeredBy ?? user, request.UserId, user, request.Device, request.Interface, stubName,
                request.StubMode is null && request.MaxWaiting is null ? null
                    : new TriggerStubSettingWire((int?)request.StubMode, request.MaxWaiting is { } hours ? (int)Math.Ceiling(hours.TotalHours) : null)),
            MapSetting = request.Map?.ToWire(),
            Sections = request.AdditionalSettings is { Count: > 0 } extra ? new Dictionary<string, JsonElement>(extra, StringComparer.Ordinal) : null,
        };
    }

    /// <summary>Refuses a value a request must carry that is missing, as when PowerShell made the request from a hashtable.</summary>
    internal static string Named(string? value, string name) =>
        !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("NetBrain needs " + name + ".", name);
}

internal sealed record TriggerDomainWire(
    [property: JsonPropertyName("tenant_id")] string TenantId,
    [property: JsonPropertyName("domain_id")] string DomainId);

internal sealed record TriggerBasicWire(
    [property: JsonPropertyName("triggered_by")] string TriggeredBy,
    [property: JsonPropertyName("user_id")] string? UserId,
    string User,
    string? Device,
    string? Interface,
    [property: JsonPropertyName("stub_name")] string StubName,
    [property: JsonPropertyName("stub_setting")] TriggerStubSettingWire? StubSetting);

internal sealed record TriggerStubSettingWire(
    int? Mode,
    [property: JsonPropertyName("max_waiting_hours")] int? MaxWaitingHours);

/// <summary><c>map_setting</c>: the mode, and the one parameter object that mode reads.</summary>
internal sealed class TriggerMapWire
{
    [JsonPropertyName("map_create_mode")]
    public int MapCreateMode { get; init; }

    [JsonPropertyName("map_device_para")]
    public TriggerDeviceParaWire? DevicePara { get; init; }

    [JsonPropertyName("map_device_sitemap_para")]
    public TriggerSiteMapParaWire? SiteMapPara { get; init; }

    [JsonPropertyName("map_open_para")]
    public TriggerOpenParaWire? OpenPara { get; init; }

    [JsonPropertyName("map_path_para")]
    public TriggerPathParaWire? PathPara { get; init; }

    [JsonPropertyName("context_map_legacy_device_para")]
    public TriggerLegacyParaWire? LegacyPara { get; init; }

    [JsonPropertyName("context_map_cisco_aci_device_para")]
    public TriggerAciParaWire? AciPara { get; init; }

    [JsonPropertyName("map_qapp_para")]
    public TriggerQappParaWire? QappPara { get; init; }

    [JsonPropertyName("map_devices_para")]
    public TriggerDevicesParaWire? DevicesPara { get; init; }
}

internal sealed record TriggerDeviceParaWire(
    string? Device,
    [property: JsonPropertyName("include_neighbor")] bool? IncludeNeighbor,
    IReadOnlyList<string>? Interfaces,
    [property: JsonPropertyName("neighbor_type")] string? NeighborType);

internal sealed record TriggerSiteMapParaWire(
    string Device,
    [property: JsonPropertyName("duplicate_map")] bool? DuplicateMap);

internal sealed record TriggerOpenParaWire(
    [property: JsonPropertyName("map_id")] string MapId,
    [property: JsonPropertyName("site_id")] string? SiteId,
    [property: JsonPropertyName("device_group_id")] string? DeviceGroupId,
    [property: JsonPropertyName("duplicate_map")] bool DuplicateMap);

internal sealed record TriggerLegacyParaWire(string? Device);

internal sealed record TriggerAciParaWire(
    string Apic,
    string? Device,
    [property: JsonPropertyName("pod_id")] string? PodId,
    [property: JsonPropertyName("tenant_name")] string? TenantName,
    [property: JsonPropertyName("vrf_name")] string? VrfName,
    [property: JsonPropertyName("application_name")] string? ApplicationName);

internal sealed record TriggerDevicesParaWire(
    IReadOnlyList<string> Devices,
    [property: JsonPropertyName("auto_link")] bool? AutoLink,
    [property: JsonPropertyName("auto_link_type")] string? AutoLinkType,
    [property: JsonPropertyName("include_neighbor")] bool? IncludeNeighbor,
    [property: JsonPropertyName("neighbor_type")] string? NeighborType);

internal sealed record TriggerQappParaWire(
    string Device,
    [property: JsonPropertyName("thresholdParamters")] IReadOnlyList<NetBrainQappParameter>? Thresholds,
    [property: JsonPropertyName("inputVariableParameters")] IReadOnlyList<NetBrainQappParameter>? InputVariables,
    TriggerDataSourceWire? DataSource,
    TriggerFrequencyWire? Frequency);

internal sealed record TriggerFrequencyWire(int Type, int? Times, TriggerDurationWire? Interval);

internal sealed record TriggerPathParaWire(string Source, string Destination)
{
    [JsonPropertyName("source_gateway")]
    public string? SourceGateway { get; init; }

    [JsonPropertyName("source_gateway_dev")]
    public string? SourceGatewayDevice { get; init; }

    [JsonPropertyName("source_gateway_intf")]
    public string? SourceGatewayInterface { get; init; }

    [JsonPropertyName("source_port")]
    public int? SourcePort { get; init; }

    [JsonPropertyName("destination_gateway")]
    public string? DestinationGateway { get; init; }

    [JsonPropertyName("destination_gateway_dev")]
    public string? DestinationGatewayDevice { get; init; }

    [JsonPropertyName("destination_gateway_intf")]
    public string? DestinationGatewayInterface { get; init; }

    [JsonPropertyName("destination_port")]
    public int? DestinationPort { get; init; }

    public int Direction { get; init; }

    public int Protocol { get; init; }

    [JsonPropertyName("protocol_name")]
    public string? ProtocolName { get; init; }

    [JsonPropertyName("path_analysis_set")]
    public string? PathAnalysisSet { get; init; }

    [JsonPropertyName("path_analysis_set_name")]
    public string? PathAnalysisSetName { get; init; }

    [JsonPropertyName("isLiveUseBaseLineConfig")]
    public bool? IsLiveUseBaseLineConfig { get; init; }

    public int? RoutingScheme { get; init; }

    public string? Group { get; init; }

    public NetBrainPathOptions? AdvancedOption { get; init; }

    public TriggerDataSourceWire? DataSource { get; init; }
}

internal sealed record TriggerDataSourceWire(int Type, TriggerDurationWire? Recent, TriggerRangeWire? Range, TriggerAroundWire? Around)
{
    public static TriggerDataSourceWire From(NetBrainTriggerDataSource source) => new(
        (int)source.Type,
        source.Recent is { } recent ? TriggerDurationWire.From(recent, withDays: true) : null,
        source is { Start: { } start, End: { } end } ? new TriggerRangeWire(start, end) : null,
        source.Time is { } time ? new TriggerAroundWire(time, source.Radius is { } radius ? TriggerDurationWire.From(radius, withDays: true) : null) : null);
}

internal sealed record TriggerRangeWire(DateTimeOffset Start, DateTimeOffset End);

internal sealed record TriggerAroundWire(DateTimeOffset Time, TriggerDurationWire? Radius);

/// <summary>A span as NetBrain writes it: a number and a unit (1 hours, 2 minutes, 3 seconds, 4 days).</summary>
internal sealed record TriggerDurationWire(double Duration, int Unit)
{
    public static TriggerDurationWire From(TimeSpan span, bool withDays)
    {
        if (withDays && span.Ticks % TimeSpan.TicksPerDay == 0) return new(span.Ticks / TimeSpan.TicksPerDay, 4);
        if (span.Ticks % TimeSpan.TicksPerHour == 0) return new(span.Ticks / TimeSpan.TicksPerHour, 1);
        if (span.Ticks % TimeSpan.TicksPerMinute == 0) return new(span.Ticks / TimeSpan.TicksPerMinute, 2);
        return new(span.TotalSeconds, 3);
    }
}
