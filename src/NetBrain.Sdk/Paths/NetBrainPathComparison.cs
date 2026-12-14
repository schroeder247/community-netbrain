// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Paths;

/// <summary>
/// How a saved path's latest run compares with another (<c>compareWithGolden</c>, <c>compareWithLast</c>), such as
/// <see cref="Changed"/>. An extensible enum (ADR 0009 §3): any other text NetBrain sends is kept as it came, and two
/// values are equal when their text is, ignoring case.
/// </summary>
/// <remarks>
/// NetBrain's Get Saved Paths page lists the values (R13/Path Browser/Get Saved Paths API.md:68).
/// <see langword="default"/> has empty text and names no comparison: a path read without one (before R12.1) has it.
/// </remarks>
[JsonConverter(typeof(TextValueConverter<NetBrainPathComparison>))]
public readonly struct NetBrainPathComparison : IEquatable<NetBrainPathComparison>, IParsable<NetBrainPathComparison>
{
    private readonly string? _value;

    /// <summary>Initializes a path comparison from NetBrain's text for it.</summary>
    /// <param name="value">The text, such as <c>No Change</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public NetBrainPathComparison(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value;
    }

    /// <summary>Gets the answer that the path is unchanged (<c>No Change</c>).</summary>
    public static NetBrainPathComparison NoChange { get; } = new("No Change");

    /// <summary>Gets the answer that the path has changed (<c>Changed</c>).</summary>
    public static NetBrainPathComparison Changed { get; } = new("Changed");

    /// <summary>Gets the answer that NetBrain can't tell (<c>Unknown</c>).</summary>
    public static NetBrainPathComparison Unknown { get; } = new("Unknown");

    /// <inheritdoc/>
    public bool Equals(NetBrainPathComparison other) => string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainPathComparison other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets whether two values are the same, ignoring case.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainPathComparison left, NetBrainPathComparison right) => left.Equals(right);

    /// <summary>Gets whether two values differ, ignoring case.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainPathComparison left, NetBrainPathComparison right) => !left.Equals(right);

    /// <summary>Returns the value as NetBrain wrote it.</summary>
    /// <returns>The text, such as <c>No Change</c>; empty for <see langword="default"/>.</returns>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Parses a path comparison; any text but an empty one is one.</summary>
    /// <param name="s">The text, such as <c>Unknown</c>.</param>
    /// <returns>The value.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is empty.</exception>
    public static NetBrainPathComparison Parse(string s) =>
        TryParse(s, out NetBrainPathComparison result) ? result : throw new FormatException("A path comparison can't be empty: NetBrain documents No Change, Changed and Unknown.");

    /// <summary>Tries to parse a path comparison.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The value, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> unless <paramref name="s"/> is empty.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainPathComparison result)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            result = default;
            return false;
        }
        result = new NetBrainPathComparison(s.Trim());
        return true;
    }

    static NetBrainPathComparison IParsable<NetBrainPathComparison>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainPathComparison>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainPathComparison result) => TryParse(s, out result);
}
