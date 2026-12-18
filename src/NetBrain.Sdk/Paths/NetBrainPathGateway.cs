// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Paths;

/// <summary>
/// Represents a gateway NetBrain resolved for a path's source (<c>GET /V1/CMDB/Path/Gateways</c>): the value a path
/// calculation takes as its source gateway, sent back exactly as the server answered it, unknown fields included.
/// </summary>
/// <remarks>
/// From R10.1 (and on the 8.x servers whose replies take that shape) a gateway is <see cref="GatewayName"/>,
/// <see cref="Type"/> and an opaque <see cref="Payload"/>; NetBrain 7.x and 8.x describe it as <see cref="Ip"/>,
/// <see cref="DeviceName"/> and <see cref="InterfaceName"/>. Only the fields the server sent are set.
/// </remarks>
public sealed record NetBrainPathGateway
{
    /// <summary>Gets the gateway's name, such as <c>core1.Ethernet1/3(10.8.197.7)</c> (R10.1 and later).</summary>
    public string? GatewayName { get; init; }

    /// <summary>Gets the gateway's type, such as <c>Device Interface</c> or <c>Multicast</c> (R10.1 and later).</summary>
    public string? Type { get; init; }

    /// <summary>
    /// Gets NetBrain's internal description of the gateway, as it sent it (R13 documents a JSON-encoded string, earlier
    /// pages an object); it goes back unchanged.
    /// </summary>
    public JsonElement? Payload { get; init; }

    /// <summary>Gets the gateway's NAT information, as NetBrain sent it (R12.3 and later).</summary>
    public IReadOnlyList<JsonElement>? NatInfo { get; init; }

    /// <summary>Gets whether the gateway was set by hand rather than resolved by NetBrain (R12.3 and later).</summary>
    /// <remarks>NetBrain spells the field <c>isCutomized</c> (R13/Path Management/Resolve Device Gateway API.md:62).</remarks>
    [JsonPropertyName("isCutomized")]
    public bool? IsCustomized { get; init; }

    /// <summary>
    /// Gets the address NetBrain resolved the gateways for (the reply's <c>transip</c>): the asked address, or the address
    /// a hostname resolved to. Set on each gateway <see cref="NetBrainPathsClient.ResolveGatewaysAsync"/> answers; not sent back.
    /// </summary>
    [JsonIgnore]
    public string? ResolvedFor { get; init; }

    /// <summary>Gets the gateway interface's IP address, in the 7.x and 8.x shape.</summary>
    public string? Ip { get; init; }

    /// <summary>Gets the gateway device, in the 7.x and 8.x shape.</summary>
    [JsonPropertyName("devName")]
    public string? DeviceName { get; init; }

    /// <summary>Gets the gateway interface, in the 7.x and 8.x shape.</summary>
    [JsonPropertyName("intfName")]
    public string? InterfaceName { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them; they go back with the gateway.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    /// <summary>Gets whether the gateway has the fields of the sourceGateway form (R10.1 and later).</summary>
    internal bool HasSourceGatewayForm =>
        !string.IsNullOrWhiteSpace(GatewayName) && !string.IsNullOrWhiteSpace(Type) && Payload is { ValueKind: not (JsonValueKind.Undefined or JsonValueKind.Null) };

    /// <summary>Gets whether the gateway has the fields of the 7.x and 8.x flat form.</summary>
    internal bool HasFlatForm =>
        !string.IsNullOrWhiteSpace(Ip) && !string.IsNullOrWhiteSpace(DeviceName) && !string.IsNullOrWhiteSpace(InterfaceName);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
