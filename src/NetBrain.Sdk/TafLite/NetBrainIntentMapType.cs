// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.TafLite;

/// <summary>
/// The kind of a map a Network Intent drew (<c>type</c>), such as <see cref="IntentMap"/>.
/// An extensible enum (ADR 0009 §3): any other text NetBrain sends is kept as it came, and two values are equal when
/// their text is, case ignored.
/// </summary>
/// <remarks>
/// NetBrain's page of a TAF Lite task's results lists the two values in its example (R12/TAF Lite (Triggered Automation
/// Framework Lite)/3 - Get NI running results of Trigger Task.md:108).
/// <see langword="default"/> has empty text and names no kind: a map read without one has it.
/// </remarks>
[JsonConverter(typeof(TextValueConverter<NetBrainIntentMapType>))]
public readonly struct NetBrainIntentMapType : IEquatable<NetBrainIntentMapType>, IParsable<NetBrainIntentMapType>
{
    private readonly string? _value;

    /// <summary>Initializes a map's kind from NetBrain's text for it.</summary>
    /// <param name="value">The text, such as <c>Intent Map</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public NetBrainIntentMapType(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value;
    }

    /// <summary>Gets a map of the intent (<c>Intent Map</c>).</summary>
    public static NetBrainIntentMapType IntentMap { get; } = new("Intent Map");

    /// <summary>Gets an external map (<c>External Map</c>).</summary>
    public static NetBrainIntentMapType ExternalMap { get; } = new("External Map");

    /// <inheritdoc/>
    public bool Equals(NetBrainIntentMapType other) => string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainIntentMapType other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets whether two values are the same, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainIntentMapType left, NetBrainIntentMapType right) => left.Equals(right);

    /// <summary>Gets whether two values differ, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainIntentMapType left, NetBrainIntentMapType right) => !left.Equals(right);

    /// <summary>Returns the value as NetBrain writes it.</summary>
    /// <returns>The text, such as <c>Intent Map</c>; empty for <see langword="default"/>.</returns>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Parses a value; any text but an empty one is one.</summary>
    /// <param name="s">The text, such as <c>Intent Map</c>.</param>
    /// <returns>The value.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is empty.</exception>
    public static NetBrainIntentMapType Parse(string s) =>
        TryParse(s, out NetBrainIntentMapType result) ? result : throw new FormatException("A Network Intent map's kind can't be empty.");

    /// <summary>Tries to parse a value.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The value, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> unless <paramref name="s"/> is empty.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainIntentMapType result)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            result = default;
            return false;
        }
        result = new NetBrainIntentMapType(s.Trim());
        return true;
    }

    static NetBrainIntentMapType IParsable<NetBrainIntentMapType>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainIntentMapType>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainIntentMapType result) => TryParse(s, out result);
}
