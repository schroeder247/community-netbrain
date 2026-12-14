// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.AssessmentLibrary;

/// <summary>
/// An assessment asset's kind (<c>type</c>), such as <see cref="AssessmentFeature"/>.
/// An extensible enum (ADR 0009 §3): any other text NetBrain sends is kept as it came, and two values are equal when
/// their text is, case ignored.
/// </summary>
/// <remarks>
/// NetBrain's List Assessment Library Assets page lists the two values (R13/GES Assessment Library/List Assessment Library
/// Assets API.md:74).
/// <see langword="default"/> has empty text and names no kind: an asset read without one has it.
/// </remarks>
[JsonConverter(typeof(TextValueConverter<NetBrainAssessmentAssetType>))]
public readonly struct NetBrainAssessmentAssetType : IEquatable<NetBrainAssessmentAssetType>, IParsable<NetBrainAssessmentAssetType>
{
    private readonly string? _value;

    /// <summary>Initializes an asset's kind from NetBrain's text for it.</summary>
    /// <param name="value">The text, such as <c>AF</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public NetBrainAssessmentAssetType(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value;
    }

    /// <summary>Gets an assessment feature, which holds assessment rules (<c>AF</c>).</summary>
    public static NetBrainAssessmentAssetType AssessmentFeature { get; } = new("AF");

    /// <summary>Gets an assessment rule (<c>AR</c>).</summary>
    public static NetBrainAssessmentAssetType AssessmentRule { get; } = new("AR");

    /// <inheritdoc/>
    public bool Equals(NetBrainAssessmentAssetType other) => string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainAssessmentAssetType other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets whether two values are the same, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainAssessmentAssetType left, NetBrainAssessmentAssetType right) => left.Equals(right);

    /// <summary>Gets whether two values differ, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainAssessmentAssetType left, NetBrainAssessmentAssetType right) => !left.Equals(right);

    /// <summary>Returns the value as NetBrain writes it.</summary>
    /// <returns>The text, such as <c>AF</c>; empty for <see langword="default"/>.</returns>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Parses a value; any text but an empty one is one.</summary>
    /// <param name="s">The text, such as <c>AF</c>.</param>
    /// <returns>The value.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is empty.</exception>
    public static NetBrainAssessmentAssetType Parse(string s) =>
        TryParse(s, out NetBrainAssessmentAssetType result) ? result : throw new FormatException("An assessment asset's kind can't be empty.");

    /// <summary>Tries to parse a value.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The value, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> unless <paramref name="s"/> is empty.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainAssessmentAssetType result)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            result = default;
            return false;
        }
        result = new NetBrainAssessmentAssetType(s.Trim());
        return true;
    }

    static NetBrainAssessmentAssetType IParsable<NetBrainAssessmentAssetType>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainAssessmentAssetType>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainAssessmentAssetType result) => TryParse(s, out result);
}
