// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net.NetworkInformation;
using System.Text.Json;
using Community.NetBrain.Http;

namespace Community.NetBrain.Interfaces;

/// <summary>Represents an interface of a device with its attributes (<c>GET /V1/CMDB/Interfaces/Attributes</c>).</summary>
public sealed record NetBrainInterface
{
    /// <summary>Gets the device.</summary>
    public string Hostname { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the interface's full name, such as <c>GigabitEthernet0/1</c>.</summary>
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets every attribute the server sent, including customized ones, by NetBrain's attribute name.</summary>
    public IReadOnlyDictionary<string, JsonElement> Attributes { get; init => field = value ?? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase); } = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets the description (attribute <c>descr</c>).</summary>
    public string? Description => Text("descr");

    /// <summary>Gets the live status, such as <c>up/up</c> (attribute <c>intfStatus</c>).</summary>
    public string? Status => Text("intfStatus");

    /// <summary>Gets the MAC address (attribute <c>macAddr</c>), or <see langword="null"/> when there is none or it isn't one.</summary>
    public PhysicalAddress? MacAddress => NetBrainValues.Mac(Text("macAddr"));

    /// <summary>Gets the speed (attribute <c>speed</c>).</summary>
    public string? Speed => Text("speed");

    /// <summary>Gets the duplex (attribute <c>duplex</c>).</summary>
    public string? Duplex => Text("duplex");

    /// <summary>Gets the VLAN (attribute <c>vlan</c>).</summary>
    public string? Vlan => Text("vlan");

    /// <summary>Gets the switchport mode (attribute <c>mode</c>).</summary>
    public string? Mode => Text("mode");

    /// <summary>Gets the IPv4 addresses with their prefix length, such as <c>10.8.3.2/30</c> (attribute <c>ips</c>, each <c>ipLoc</c>); what doesn't parse is left out.</summary>
    public IReadOnlyList<NetBrainInterfaceAddress> Ipv4Addresses => Attributes.TryGetValue("ips", out JsonElement ips) && ips.ValueKind == JsonValueKind.Array
        ? [.. ips.EnumerateArray()
            .Where(ip => ip.ValueKind == JsonValueKind.Object && ip.TryGetProperty("ipLoc", out JsonElement loc) && loc.ValueKind == JsonValueKind.String)
            .Select(ip => NetBrainInterfaceAddress.TryParse(ip.GetProperty("ipLoc").GetString(), out NetBrainInterfaceAddress address) ? address : (NetBrainInterfaceAddress?)null)
            .OfType<NetBrainInterfaceAddress>()]
        : [];

    /// <summary>Answers an attribute as text, or <see langword="null"/> when the server sent none.</summary>
    /// <param name="name">NetBrain's attribute name, such as <c>bandwidth</c> or a customized attribute's name.</param>
    /// <returns>The value as text.</returns>
    public string? GetAttribute(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return Text(name);
    }

    private string? Text(string name) => Attributes.TryGetValue(name, out JsonElement value) ? value.ValueKind switch
    {
        JsonValueKind.String => value.GetString(),
        JsonValueKind.Null or JsonValueKind.Undefined => null,
        _ => value.GetRawText(),
    } : null;
}
