// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.ChangeManagement;

/// <summary>
/// The type of a column of a runbook template's table variable (<c>type</c>), such as <see cref="Text"/>.
/// An extensible enum (ADR 0009 §3): any other text NetBrain sends is kept as it came, and two values are equal when
/// their text is, case ignored.
/// </summary>
/// <remarks>
/// NetBrain's Create Change Management Task page lists the values (R12.3/Change Management/CM On-Demand Execution/Create
/// Change Management Task.md:47).
/// <see langword="default"/> has empty text and names no type, which NetBrain refuses in a new task.
/// </remarks>
[JsonConverter(typeof(TextValueConverter<NetBrainTemplateColumnType>))]
public readonly struct NetBrainTemplateColumnType : IEquatable<NetBrainTemplateColumnType>, IParsable<NetBrainTemplateColumnType>
{
    private readonly string? _value;

    /// <summary>Initializes a column's type from NetBrain's text for it.</summary>
    /// <param name="value">The text, such as <c>string</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public NetBrainTemplateColumnType(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value;
    }

    /// <summary>Gets text (<c>string</c>).</summary>
    public static NetBrainTemplateColumnType Text { get; } = new("string");

    /// <summary>Gets whole numbers (<c>int</c>).</summary>
    public static NetBrainTemplateColumnType WholeNumber { get; } = new("int");

    /// <summary>Gets floating-point numbers (<c>float</c>).</summary>
    public static NetBrainTemplateColumnType Number { get; } = new("float");

    /// <summary>Gets true or false (<c>bool</c>).</summary>
    public static NetBrainTemplateColumnType Boolean { get; } = new("bool");

    /// <summary>Gets devices (<c>device</c>).</summary>
    public static NetBrainTemplateColumnType Device { get; } = new("device");

    /// <summary>Gets interfaces (<c>interface</c>).</summary>
    public static NetBrainTemplateColumnType Interface { get; } = new("interface");

    /// <inheritdoc/>
    public bool Equals(NetBrainTemplateColumnType other) => string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainTemplateColumnType other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets whether two values are the same, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainTemplateColumnType left, NetBrainTemplateColumnType right) => left.Equals(right);

    /// <summary>Gets whether two values differ, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainTemplateColumnType left, NetBrainTemplateColumnType right) => !left.Equals(right);

    /// <summary>Returns the value as NetBrain writes it.</summary>
    /// <returns>The text, such as <c>string</c>; empty for <see langword="default"/>.</returns>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Parses a value; any text but an empty one is one.</summary>
    /// <param name="s">The text, such as <c>string</c>.</param>
    /// <returns>The value.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is empty.</exception>
    public static NetBrainTemplateColumnType Parse(string s) =>
        TryParse(s, out NetBrainTemplateColumnType result) ? result : throw new FormatException("A template column's type can't be empty.");

    /// <summary>Tries to parse a value.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The value, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> unless <paramref name="s"/> is empty.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainTemplateColumnType result)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            result = default;
            return false;
        }
        result = new NetBrainTemplateColumnType(s.Trim());
        return true;
    }

    static NetBrainTemplateColumnType IParsable<NetBrainTemplateColumnType>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainTemplateColumnType>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainTemplateColumnType result) => TryParse(s, out result);
}
