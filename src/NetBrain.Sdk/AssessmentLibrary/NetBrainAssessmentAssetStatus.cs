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
/// An assessment asset's library status (<c>status</c>), such as <see cref="ToBeInstalled"/>.
/// An extensible enum (ADR 0009 §3): any other text NetBrain sends is kept as it came, and two values are equal when
/// their text is, case ignored.
/// </summary>
/// <remarks>
/// NetBrain's List Assessment Library Assets page lists the values (R13/GES Assessment Library/List Assessment Library
/// Assets API.md:78).
/// <see langword="default"/> has empty text and names no status: an asset the library gives none has it.
/// </remarks>
[JsonConverter(typeof(TextValueConverter<NetBrainAssessmentAssetStatus>))]
public readonly struct NetBrainAssessmentAssetStatus : IEquatable<NetBrainAssessmentAssetStatus>, IParsable<NetBrainAssessmentAssetStatus>
{
    private readonly string? _value;

    /// <summary>Initializes an asset's status from NetBrain's text for it.</summary>
    /// <param name="value">The text, such as <c>ToBeInstalled</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public NetBrainAssessmentAssetStatus(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value;
    }

    /// <summary>Gets the status of an asset not installed in the domain (<c>ToBeInstalled</c>).</summary>
    public static NetBrainAssessmentAssetStatus ToBeInstalled { get; } = new("ToBeInstalled");

    /// <summary>Gets the status of an installed asset (<c>Installed</c>).</summary>
    public static NetBrainAssessmentAssetStatus Installed { get; } = new("Installed");

    /// <summary>Gets the status of an installed asset changed in the domain since (<c>InstalledLocalResourceModified</c>).</summary>
    public static NetBrainAssessmentAssetStatus InstalledLocalResourceModified { get; } = new("InstalledLocalResourceModified");

    /// <summary>Gets the status of an installed asset the library has a newer version of (<c>ToBeUpdated</c>).</summary>
    public static NetBrainAssessmentAssetStatus ToBeUpdated { get; } = new("ToBeUpdated");

    /// <summary>Gets the status of an installed asset whose library version changes nothing (<c>InstalledNoChange</c>).</summary>
    public static NetBrainAssessmentAssetStatus InstalledNoChange { get; } = new("InstalledNoChange");

    /// <summary>Gets the status of an asset the domain ignores (<c>Ignored</c>).</summary>
    public static NetBrainAssessmentAssetStatus Ignored { get; } = new("Ignored");

    /// <summary>Gets the status of an asset not installed that conflicts with one of the domain's (<c>ToBeInstalledLocalConflict</c>).</summary>
    public static NetBrainAssessmentAssetStatus ToBeInstalledLocalConflict { get; } = new("ToBeInstalledLocalConflict");

    /// <inheritdoc/>
    public bool Equals(NetBrainAssessmentAssetStatus other) => string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainAssessmentAssetStatus other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets whether two values are the same, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainAssessmentAssetStatus left, NetBrainAssessmentAssetStatus right) => left.Equals(right);

    /// <summary>Gets whether two values differ, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainAssessmentAssetStatus left, NetBrainAssessmentAssetStatus right) => !left.Equals(right);

    /// <summary>Returns the value as NetBrain writes it.</summary>
    /// <returns>The text, such as <c>ToBeInstalled</c>; empty for <see langword="default"/>.</returns>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Parses a value; any text but an empty one is one.</summary>
    /// <param name="s">The text, such as <c>ToBeInstalled</c>.</param>
    /// <returns>The value.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is empty.</exception>
    public static NetBrainAssessmentAssetStatus Parse(string s) =>
        TryParse(s, out NetBrainAssessmentAssetStatus result) ? result : throw new FormatException("An assessment asset's status can't be empty.");

    /// <summary>Tries to parse a value.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The value, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> unless <paramref name="s"/> is empty.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainAssessmentAssetStatus result)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            result = default;
            return false;
        }
        result = new NetBrainAssessmentAssetStatus(s.Trim());
        return true;
    }

    static NetBrainAssessmentAssetStatus IParsable<NetBrainAssessmentAssetStatus>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainAssessmentAssetStatus>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainAssessmentAssetStatus result) => TryParse(s, out result);
}
