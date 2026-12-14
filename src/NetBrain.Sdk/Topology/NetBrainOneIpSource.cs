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
/// How a One-IP table row was learned (<c>source</c>), such as <see cref="ArpTable"/>. An extensible enum (ADR 0009 §3):
/// any other text NetBrain sends is kept as it came, and two values are equal when their text is, ignoring case.
/// </summary>
/// <remarks>
/// NetBrain's Get One IP Table page lists the values (R13/Topology Management/Get One IP Table API.md:98).
/// <see langword="default"/> has empty text and names no source: a row read without one has it.
/// </remarks>
[JsonConverter(typeof(TextValueConverter<NetBrainOneIpSource>))]
public readonly struct NetBrainOneIpSource : IEquatable<NetBrainOneIpSource>, IParsable<NetBrainOneIpSource>
{
    private readonly string? _value;

    /// <summary>Initializes a One-IP source from NetBrain's text for it.</summary>
    /// <param name="value">The text, such as <c>Auto</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public NetBrainOneIpSource(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value;
    }

    /// <summary>Gets the source of a row learned automatically (<c>Auto</c>).</summary>
    public static NetBrainOneIpSource Auto { get; } = new("Auto");

    /// <summary>Gets the source of a row entered by hand (<c>Manual</c>).</summary>
    public static NetBrainOneIpSource Manual { get; } = new("Manual");

    /// <summary>Gets the source of a row provided from outside NetBrain (<c>Provide Outside</c>).</summary>
    public static NetBrainOneIpSource ProvideOutside { get; } = new("Provide Outside");

    /// <summary>Gets the source of a row learned from a neighbor discovery (CDP or LLDP) table (<c>NDP Table</c>).</summary>
    public static NetBrainOneIpSource NdpTable { get; } = new("NDP Table");

    /// <summary>Gets the source of a row learned from a MAC address table (<c>MAC Table</c>).</summary>
    public static NetBrainOneIpSource MacTable { get; } = new("MAC Table");

    /// <summary>Gets the source of a row learned from an ARP table (<c>ARP Table</c>).</summary>
    public static NetBrainOneIpSource ArpTable { get; } = new("ARP Table");

    /// <summary>Gets the source of a row learned from both a neighbor discovery table and a MAC address table (<c>NDP &amp; MAC table</c>).</summary>
    public static NetBrainOneIpSource NdpAndMacTable { get; } = new("NDP & MAC table");

    /// <summary>Gets the source of a row that is an address of a device's own interface (<c>Device Interface</c>).</summary>
    public static NetBrainOneIpSource DeviceInterface { get; } = new("Device Interface");

    /// <summary>Gets the source of a row a device driver learned (<c>Driver</c>).</summary>
    public static NetBrainOneIpSource Driver { get; } = new("Driver");

    /// <inheritdoc/>
    public bool Equals(NetBrainOneIpSource other) => string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainOneIpSource other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets whether two values are the same, ignoring case.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainOneIpSource left, NetBrainOneIpSource right) => left.Equals(right);

    /// <summary>Gets whether two values differ, ignoring case.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainOneIpSource left, NetBrainOneIpSource right) => !left.Equals(right);

    /// <summary>Returns the value as NetBrain wrote it.</summary>
    /// <returns>The text, such as <c>Auto</c>; empty for <see langword="default"/>.</returns>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Parses a One-IP source; any text but an empty one is one.</summary>
    /// <param name="s">The text, such as <c>Driver</c>.</param>
    /// <returns>The value.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is empty.</exception>
    public static NetBrainOneIpSource Parse(string s) =>
        TryParse(s, out NetBrainOneIpSource result) ? result : throw new FormatException("A One-IP source can't be empty: NetBrain documents Auto, Manual, ARP Table and the like.");

    /// <summary>Tries to parse a One-IP source.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The value, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> unless <paramref name="s"/> is empty.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainOneIpSource result)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            result = default;
            return false;
        }
        result = new NetBrainOneIpSource(s.Trim());
        return true;
    }

    static NetBrainOneIpSource IParsable<NetBrainOneIpSource>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainOneIpSource>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainOneIpSource result) => TryParse(s, out result);
}
