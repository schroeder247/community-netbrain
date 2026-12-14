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
/// Where an assessment asset's relevant devices come from (<c>type</c>), such as <see cref="AllNetwork"/>.
/// An extensible enum (ADR 0009 §3): any other text NetBrain sends is kept as it came, and two values are equal when
/// their text is, case ignored.
/// </summary>
/// <remarks>
/// NetBrain's List Assessment Library Assets page lists the values (R13/GES Assessment Library/List Assessment Library
/// Assets API.md:80).
/// <see langword="default"/> has empty text and names no source: a scope read without one has it.
/// </remarks>
[JsonConverter(typeof(TextValueConverter<NetBrainAssessmentScopeType>))]
public readonly struct NetBrainAssessmentScopeType : IEquatable<NetBrainAssessmentScopeType>, IParsable<NetBrainAssessmentScopeType>
{
    private readonly string? _value;

    /// <summary>Initializes a scope's kind from NetBrain's text for it.</summary>
    /// <param name="value">The text, such as <c>AllNetwork</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public NetBrainAssessmentScopeType(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value;
    }

    /// <summary>Gets every device of the network (<c>AllNetwork</c>).</summary>
    public static NetBrainAssessmentScopeType AllNetwork { get; } = new("AllNetwork");

    /// <summary>Gets the devices a feature definition matches (<c>FeatureDefinition</c>).</summary>
    public static NetBrainAssessmentScopeType FeatureDefinition { get; } = new("FeatureDefinition");

    /// <summary>Gets the devices of a reference cluster (<c>ReferenceCluster</c>).</summary>
    public static NetBrainAssessmentScopeType ReferenceCluster { get; } = new("ReferenceCluster");

    /// <inheritdoc/>
    public bool Equals(NetBrainAssessmentScopeType other) => string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainAssessmentScopeType other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets whether two values are the same, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainAssessmentScopeType left, NetBrainAssessmentScopeType right) => left.Equals(right);

    /// <summary>Gets whether two values differ, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainAssessmentScopeType left, NetBrainAssessmentScopeType right) => !left.Equals(right);

    /// <summary>Returns the value as NetBrain writes it.</summary>
    /// <returns>The text, such as <c>AllNetwork</c>; empty for <see langword="default"/>.</returns>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Parses a value; any text but an empty one is one.</summary>
    /// <param name="s">The text, such as <c>AllNetwork</c>.</param>
    /// <returns>The value.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is empty.</exception>
    public static NetBrainAssessmentScopeType Parse(string s) =>
        TryParse(s, out NetBrainAssessmentScopeType result) ? result : throw new FormatException("A relevant device scope's kind can't be empty.");

    /// <summary>Tries to parse a value.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The value, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> unless <paramref name="s"/> is empty.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainAssessmentScopeType result)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            result = default;
            return false;
        }
        result = new NetBrainAssessmentScopeType(s.Trim());
        return true;
    }

    static NetBrainAssessmentScopeType IParsable<NetBrainAssessmentScopeType>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainAssessmentScopeType>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainAssessmentScopeType result) => TryParse(s, out result);
}
