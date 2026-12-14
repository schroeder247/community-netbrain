// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Discovery;

/// <summary>
/// How often a scheduled discovery or benchmark task runs: <see cref="Once"/>, <see cref="Hourly"/>, <see cref="Daily"/>,
/// <see cref="Weekly"/> or <see cref="Monthly"/>. An extensible enum (ADR 0009 §3): any other text NetBrain sends is kept
/// as it came, and two values are equal when their text is, whatever its case.
/// </summary>
/// <remarks>
/// NetBrain's Create Schedule Discovery page lists the five values, in lower case
/// (R12/Discovery Task Management/Create Schedule Discovery API.md:35); its task list answers them capitalized, such as
/// <c>Once</c> and <c>Weekly</c> (R12/Discovery Task Management/Get All Discovery Tasks API.md:84). <see langword="default"/>
/// has empty text and names no frequency: a task read without one has it.
/// </remarks>
[JsonConverter(typeof(TextValueConverter<NetBrainDiscoveryFrequency>))]
public readonly struct NetBrainDiscoveryFrequency : IEquatable<NetBrainDiscoveryFrequency>, IParsable<NetBrainDiscoveryFrequency>
{
    private readonly string? _value;

    /// <summary>Initializes a frequency from NetBrain's text for it.</summary>
    /// <param name="value">The text, such as <c>weekly</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public NetBrainDiscoveryFrequency(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value;
    }

    /// <summary>Gets a single run (<c>once</c>).</summary>
    public static NetBrainDiscoveryFrequency Once { get; } = new("once");

    /// <summary>Gets a run every <c>n</c> hours (<c>hourly</c>).</summary>
    public static NetBrainDiscoveryFrequency Hourly { get; } = new("hourly");

    /// <summary>Gets a run every <c>n</c> days (<c>daily</c>).</summary>
    public static NetBrainDiscoveryFrequency Daily { get; } = new("daily");

    /// <summary>Gets runs on given weekdays every <c>n</c> weeks (<c>weekly</c>).</summary>
    public static NetBrainDiscoveryFrequency Weekly { get; } = new("weekly");

    /// <summary>Gets a run on a day of given months (<c>monthly</c>).</summary>
    public static NetBrainDiscoveryFrequency Monthly { get; } = new("monthly");

    /// <inheritdoc/>
    public bool Equals(NetBrainDiscoveryFrequency other) => string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainDiscoveryFrequency other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets whether two frequencies are the same.</summary>
    /// <param name="left">A frequency.</param>
    /// <param name="right">Another frequency.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainDiscoveryFrequency left, NetBrainDiscoveryFrequency right) => left.Equals(right);

    /// <summary>Gets whether two frequencies differ.</summary>
    /// <param name="left">A frequency.</param>
    /// <param name="right">Another frequency.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainDiscoveryFrequency left, NetBrainDiscoveryFrequency right) => !left.Equals(right);

    /// <summary>Returns the frequency as it came, or as NetBrain's request page writes it.</summary>
    /// <returns>The text, such as <c>weekly</c>; empty for <see langword="default"/>.</returns>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Parses a frequency; any text but an empty one is one.</summary>
    /// <param name="s">The text, such as <c>daily</c>.</param>
    /// <returns>The frequency.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is empty.</exception>
    public static NetBrainDiscoveryFrequency Parse(string s) =>
        TryParse(s, out NetBrainDiscoveryFrequency result) ? result : throw new FormatException("A frequency can't be empty: NetBrain documents once, hourly, daily, weekly and monthly.");

    /// <summary>Tries to parse a frequency.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The frequency, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> unless <paramref name="s"/> is empty.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainDiscoveryFrequency result)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            result = default;
            return false;
        }
        result = new NetBrainDiscoveryFrequency(s.Trim());
        return true;
    }

    static NetBrainDiscoveryFrequency IParsable<NetBrainDiscoveryFrequency>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainDiscoveryFrequency>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainDiscoveryFrequency result) => TryParse(s, out result);
}
