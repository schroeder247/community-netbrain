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
/// An analyze, generate or uninstall task's state (<c>status</c>), such as <see cref="NotStart"/>.
/// An extensible enum (ADR 0009 §3): any other text NetBrain sends is kept as it came, and two values are equal when
/// their text is, case ignored.
/// </summary>
/// <remarks>
/// NetBrain's Get Assessment Library Task Status page lists the values (R13/GES Assessment Library/Get Assessment Library Task
/// Status API.md:62).
/// <see langword="default"/> has empty text and names no state: a task read without one has it.
/// </remarks>
[JsonConverter(typeof(TextValueConverter<NetBrainAssessmentTaskStatus>))]
public readonly struct NetBrainAssessmentTaskStatus : IEquatable<NetBrainAssessmentTaskStatus>, IParsable<NetBrainAssessmentTaskStatus>
{
    private readonly string? _value;

    /// <summary>Initializes a task's state from NetBrain's text for it.</summary>
    /// <param name="value">The text, such as <c>NotStart</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty.</exception>
    public NetBrainAssessmentTaskStatus(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        _value = value;
    }

    /// <summary>Gets the state of a task that has not started yet (<c>NotStart</c>).</summary>
    public static NetBrainAssessmentTaskStatus NotStart { get; } = new("NotStart");

    /// <summary>Gets the state of a running task (<c>Running</c>).</summary>
    public static NetBrainAssessmentTaskStatus Running { get; } = new("Running");

    /// <summary>Gets the state of a task that completed (<c>Completed</c>).</summary>
    public static NetBrainAssessmentTaskStatus Completed { get; } = new("Completed");

    /// <summary>Gets the state of a task that completed with warnings (<c>CompletedWithWarning</c>).</summary>
    public static NetBrainAssessmentTaskStatus CompletedWithWarning { get; } = new("CompletedWithWarning");

    /// <summary>Gets the state of a task that completed with errors (<c>CompletedWithError</c>).</summary>
    public static NetBrainAssessmentTaskStatus CompletedWithError { get; } = new("CompletedWithError");

    /// <summary>Gets the state of a task that ended abnormally (<c>Crashed</c>).</summary>
    public static NetBrainAssessmentTaskStatus Crashed { get; } = new("Crashed");

    /// <summary>Gets the state of a task that was cancelled (<c>Cancelled</c>).</summary>
    public static NetBrainAssessmentTaskStatus Cancelled { get; } = new("Cancelled");

    /// <summary>Gets whether a task in this state has ended: any state but <see cref="NotStart"/>, <see cref="Running"/> and none.</summary>
    public bool IsCompleted => !string.IsNullOrEmpty(_value) && this != NotStart && this != Running;

    /// <inheritdoc/>
    public bool Equals(NetBrainAssessmentTaskStatus other) => string.Equals(_value, other._value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainAssessmentTaskStatus other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets whether two values are the same, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainAssessmentTaskStatus left, NetBrainAssessmentTaskStatus right) => left.Equals(right);

    /// <summary>Gets whether two values differ, case ignored.</summary>
    /// <param name="left">A value.</param>
    /// <param name="right">Another value.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainAssessmentTaskStatus left, NetBrainAssessmentTaskStatus right) => !left.Equals(right);

    /// <summary>Returns the value as NetBrain writes it.</summary>
    /// <returns>The text, such as <c>NotStart</c>; empty for <see langword="default"/>.</returns>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Parses a value; any text but an empty one is one.</summary>
    /// <param name="s">The text, such as <c>NotStart</c>.</param>
    /// <returns>The value.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is empty.</exception>
    public static NetBrainAssessmentTaskStatus Parse(string s) =>
        TryParse(s, out NetBrainAssessmentTaskStatus result) ? result : throw new FormatException("An Assessment Library task's state can't be empty.");

    /// <summary>Tries to parse a value.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The value, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> unless <paramref name="s"/> is empty.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainAssessmentTaskStatus result)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            result = default;
            return false;
        }
        result = new NetBrainAssessmentTaskStatus(s.Trim());
        return true;
    }

    static NetBrainAssessmentTaskStatus IParsable<NetBrainAssessmentTaskStatus>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainAssessmentTaskStatus>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainAssessmentTaskStatus result) => TryParse(s, out result);
}
