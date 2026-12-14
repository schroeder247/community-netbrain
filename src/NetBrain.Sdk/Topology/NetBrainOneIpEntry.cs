// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Net.NetworkInformation;
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Topology;

/// <summary>Represents one row of NetBrain's One-IP table: where an address lives and how it is connected.</summary>
public sealed record NetBrainOneIpEntry
{
    /// <summary>Gets the IP address; <see langword="null"/> when NetBrain sent none or not an address.</summary>
    [JsonConverter(typeof(AddressConverter))]
    public IPAddress? Ip { get; init; }

    /// <summary>Gets the subnet, such as <c>20.10.14.0/24</c>; <see langword="null"/> when NetBrain sent none or not a network.</summary>
    [JsonConverter(typeof(NetworkConverter))]
    public IPNetwork? LanSegment { get; init; }

    /// <summary>Gets the MAC address; <see langword="null"/> when NetBrain sent none or not a MAC address.</summary>
    [JsonConverter(typeof(MacConverter))]
    public PhysicalAddress? Mac { get; init; }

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

    /// <summary>Gets the gateway, as NetBrain names it, such as <c>core1.Vlan53</c>.</summary>
    /// <remarks>A device and interface, not an address, in every example (R13/Topology Management/Get One IP Table API.md:126).</remarks>
    public string? Gateway { get; init; }

    /// <summary>Gets the VLAN the entry was learned on.</summary>
    public string? VlanId { get; init; }

    /// <summary>Gets the vendor.</summary>
    public string? Vendor { get; init; }

    /// <summary>Gets the switch port's description.</summary>
    [JsonPropertyName("descr")]
    public string? Description { get; init; }

    /// <summary>Gets how the row was learned, such as <see cref="NetBrainOneIpSource.ArpTable"/>; <see langword="default"/> when NetBrain sent none.</summary>
    public NetBrainOneIpSource Source { get; init; }

    /// <summary>Gets when the row was last updated.</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? UpdateTime { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
