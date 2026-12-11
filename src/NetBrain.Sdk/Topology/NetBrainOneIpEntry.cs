// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Topology;

/// <summary>Represents one row of NetBrain's One-IP table: where an address lives and how it is connected.</summary>
public sealed record NetBrainOneIpEntry
{
    /// <summary>Gets the IP address.</summary>
    public string? Ip { get; init; }

    /// <summary>Gets the subnet.</summary>
    public string? LanSegment { get; init; }

    /// <summary>Gets the MAC address.</summary>
    public string? Mac { get; init; }

    /// <summary>Gets the device the address is on.</summary>
    [JsonPropertyName("devName")]
    public string? DeviceName { get; init; }

    /// <summary>Gets the device's interface the address is on.</summary>
    public string? InterfaceName { get; init; }

    /// <summary>Gets the switch the address connects to.</summary>
    public string? SwitchName { get; init; }

    /// <summary>Gets the switch port.</summary>
    public string? PortName { get; init; }

    /// <summary>Gets the HSRP, GLBP or VRRP alias, where there is one.</summary>
    public string? Alias { get; init; }

    /// <summary>Gets the DNS name.</summary>
    public string? Dns { get; init; }

    /// <summary>Gets the device the row was learned from.</summary>
    public string? SourceDevice { get; init; }

    /// <summary>Gets the gateway.</summary>
    public string? Gateway { get; init; }

    /// <summary>Gets the VLAN the entry was learned on.</summary>
    public string? VlanId { get; init; }

    /// <summary>Gets the vendor.</summary>
    public string? Vendor { get; init; }

    /// <summary>Gets the switch port's description.</summary>
    [JsonPropertyName("descr")]
    public string? Description { get; init; }

    /// <summary>Gets how the row was learned, such as <c>Auto</c> or <c>Manual</c>.</summary>
    public string? Source { get; init; }

    /// <summary>Gets when the row was last updated, as the server writes it.</summary>
    public string? UpdateTime { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
