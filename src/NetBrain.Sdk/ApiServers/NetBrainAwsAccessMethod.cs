// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.ApiServers;

/// <summary>
/// How NetBrain reaches an AWS account (<c>AccessMethod</c>): <see cref="KeyBased"/> or <see cref="RoleBased"/>. An
/// extensible enum (ADR 0009 §3): any other text NetBrain sends is kept as it came, and two values are equal when their
/// text is, ignoring case.
/// </summary>
/// <remarks>
/// NetBrain's Add AWS Account page lists the two values (R12.3/API Server Management/AWS Account Management/Add AWS
/// Account.md:30). <see langword="default"/> has empty text and names no access method: an account read without one has
/// it, and NetBrain refuses it in a new account.
/// </remarks>
[JsonConverter(typeof(TextValueConverter<NetBrainAwsAccessMethod>))]
public readonly struct NetBrainAwsAccessMethod : IEquatable<NetBrainAwsAccessMethod>, IParsable<NetBrainAwsAccessMethod>
{
    private readonly string? _value;

    /// <summary>Initializes an access method from NetBrain's text for it.</summary>
    /// <param name="value">The text, such as <c>KeyBased</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public NetBrainAwsAccessMethod(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value;
    }

    /// <summary>Gets access with an access key id and secret access key (<c>KeyBased</c>).</summary>
    public static NetBrainAwsAccessMethod KeyBased { get; } = new("KeyBased");

    /// <summary>Gets access by assuming a role, with its external id (<c>RoleBased</c>).</summary>
    public static NetBrainAwsAccessMethod RoleBased { get; } = new("RoleBased");

    /// <inheritdoc/>
    public bool Equals(NetBrainAwsAccessMethod other) => string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainAwsAccessMethod other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets whether two access methods are the same.</summary>
    /// <param name="left">An access method.</param>
    /// <param name="right">Another access method.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainAwsAccessMethod left, NetBrainAwsAccessMethod right) => left.Equals(right);

    /// <summary>Gets whether two access methods differ.</summary>
    /// <param name="left">An access method.</param>
    /// <param name="right">Another access method.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainAwsAccessMethod left, NetBrainAwsAccessMethod right) => !left.Equals(right);

    /// <summary>Returns the access method as NetBrain writes it.</summary>
    /// <returns>The text, such as <c>KeyBased</c>; empty for <see langword="default"/>.</returns>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Parses an access method; any text but an empty one is one.</summary>
    /// <param name="s">The text, such as <c>RoleBased</c>.</param>
    /// <returns>The access method.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is empty.</exception>
    public static NetBrainAwsAccessMethod Parse(string s) =>
        TryParse(s, out NetBrainAwsAccessMethod result) ? result : throw new FormatException("An AWS access method can't be empty: NetBrain documents KeyBased and RoleBased.");

    /// <summary>Tries to parse an access method.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The access method, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> unless <paramref name="s"/> is empty.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainAwsAccessMethod result)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            result = default;
            return false;
        }
        result = new NetBrainAwsAccessMethod(s.Trim());
        return true;
    }

    static NetBrainAwsAccessMethod IParsable<NetBrainAwsAccessMethod>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainAwsAccessMethod>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainAwsAccessMethod result) => TryParse(s, out result);
}
