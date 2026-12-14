// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Topology;

/// <summary>
/// A topology as NetBrain names it in text, such as <see cref="Layer3"/> (<c>L3_Topo_Type</c>); where NetBrain takes the
/// topology as a number, <see cref="NetBrainTopologyType"/> names it. An extensible enum (ADR 0009 §3): any other text
/// NetBrain sends is kept as it came, and two values are equal when their text is, ignoring case.
/// </summary>
/// <remarks>
/// NetBrain's Get Device Neighbors by Topology Type page lists the values (R13/Topology Management/Get Device Neighbors
/// by Topology Type API.md:93); releases up to R12.3a name the VPN topology <c>VPN_Topo_Type</c> (R12/Topology
/// Management/Get Device Neighbors by Topology Type API_Version_0.md:40). <see langword="default"/> has empty text and
/// names no topology.
/// </remarks>
[JsonConverter(typeof(TextValueConverter<NetBrainTopologyName>))]
public readonly struct NetBrainTopologyName : IEquatable<NetBrainTopologyName>, IParsable<NetBrainTopologyName>
{
    private readonly string? _value;

    /// <summary>Initializes a topology name from NetBrain's text for it.</summary>
    /// <param name="value">The text, such as <c>L3_Topo_Type</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public NetBrainTopologyName(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value;
    }

    /// <summary>Gets the IPv4 layer 3 topology (<c>L3_Topo_Type</c>).</summary>
    public static NetBrainTopologyName Layer3 { get; } = new("L3_Topo_Type");

    /// <summary>Gets the layer 2 topology (<c>L2_Topo_Type</c>).</summary>
    public static NetBrainTopologyName Layer2 { get; } = new("L2_Topo_Type");

    /// <summary>Gets the IPv6 layer 3 topology (<c>Ipv6_L3_Topo_Type</c>).</summary>
    public static NetBrainTopologyName Ipv6Layer3 { get; } = new("Ipv6_L3_Topo_Type");

    /// <summary>Gets the layer 3 VPN topology (<c>L3_VPN_Topo_Type</c>).</summary>
    public static NetBrainTopologyName Layer3Vpn { get; } = new("L3_VPN_Topo_Type");

    /// <summary>Gets the layer 2 overlay topology (<c>L2_Overlay_Topo_Type</c>).</summary>
    public static NetBrainTopologyName Layer2Overlay { get; } = new("L2_Overlay_Topo_Type");

    /// <summary>Gets the VPN topology, as releases up to R12.3a name it (<c>VPN_Topo_Type</c>).</summary>
    public static NetBrainTopologyName Vpn { get; } = new("VPN_Topo_Type");

    /// <inheritdoc/>
    public bool Equals(NetBrainTopologyName other) => string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainTopologyName other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets whether two values are the same, ignoring case.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainTopologyName left, NetBrainTopologyName right) => left.Equals(right);

    /// <summary>Gets whether two values differ, ignoring case.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainTopologyName left, NetBrainTopologyName right) => !left.Equals(right);

    /// <summary>Returns the value as NetBrain wrote it.</summary>
    /// <returns>The text, such as <c>L3_Topo_Type</c>; empty for <see langword="default"/>.</returns>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Parses a topology name; any text but an empty one is one.</summary>
    /// <param name="s">The text, such as <c>VPN_Topo_Type</c>.</param>
    /// <returns>The value.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is empty.</exception>
    public static NetBrainTopologyName Parse(string s) =>
        TryParse(s, out NetBrainTopologyName result) ? result : throw new FormatException("A topology name can't be empty: NetBrain documents L3_Topo_Type, L2_Topo_Type and the like.");

    /// <summary>Tries to parse a topology name.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The value, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> unless <paramref name="s"/> is empty.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainTopologyName result)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            result = default;
            return false;
        }
        result = new NetBrainTopologyName(s.Trim());
        return true;
    }

    static NetBrainTopologyName IParsable<NetBrainTopologyName>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainTopologyName>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainTopologyName result) => TryParse(s, out result);
}
