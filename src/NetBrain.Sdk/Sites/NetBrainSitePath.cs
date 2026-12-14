// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Unicode;

namespace Community.NetBrain.Sites;

/// <summary>
/// A site's place in NetBrain's site tree, such as <c>My Network/EMEA/Berlin</c>: its names from the root down, joined by
/// <c>/</c>. It parses and formats as <see cref="System.Net.IPAddress"/> does, and compares ordinally, as NetBrain does.
/// </summary>
/// <remarks>
/// <see langword="default"/> is the empty path, which names no site: <see cref="IsEmpty"/> is <see langword="true"/>,
/// <see cref="Segments"/> is empty and <see cref="ToString()"/> is the empty string.
/// </remarks>
public readonly struct NetBrainSitePath :
    IEquatable<NetBrainSitePath>, IParsable<NetBrainSitePath>, ISpanParsable<NetBrainSitePath>, ISpanFormattable,
    IUtf8SpanParsable<NetBrainSitePath>, IUtf8SpanFormattable
{
    /// <summary>The character between two names.</summary>
    public const char Separator = '/';

    private readonly string? _value;

    /// <summary>Initializes a path from its text, such as <c>My Network/EMEA</c>; a trailing <c>/</c> is dropped.</summary>
    /// <param name="path">The path.</param>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty, starts with <c>/</c> or has an empty name in it.</exception>
    public NetBrainSitePath(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        _value = Normalize(path) ?? throw new ArgumentException(Invalid(path), nameof(path));
    }

    private NetBrainSitePath(string? normalized, bool _) => _value = normalized;

    /// <summary>Gets NetBrain's root site, <c>My Network</c>.</summary>
    public static NetBrainSitePath Root { get; } = new("My Network");

    /// <summary>Gets whether this is the empty path, which names no site.</summary>
    public bool IsEmpty => _value is null;

    /// <summary>Gets the site's own name, the last one in the path; empty for the empty path.</summary>
    public string Name => _value is null ? string.Empty : _value[(_value.AsSpan().LastIndexOf(Separator) + 1)..];

    /// <summary>Gets the path of the site above this one; the empty path for a top-level site and for the empty path.</summary>
    public NetBrainSitePath Parent => _value is null || _value.AsSpan().LastIndexOf(Separator) is var last && last < 0
        ? default
        : new NetBrainSitePath(_value[..last], true);

    /// <summary>Gets the names from the root down.</summary>
    public IReadOnlyList<string> Segments => _value is null ? [] : _value.Split(Separator);

    /// <summary>Gets how many names the path has: 1 for <c>My Network</c>, 0 for the empty path.</summary>
    public int Depth => _value is null ? 0 : _value.AsSpan().Count(Separator) + 1;

    /// <summary>Returns the path of a site directly below this one.</summary>
    /// <param name="name">The child's name, without <c>/</c>.</param>
    /// <returns>The child's path.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty or holds a <c>/</c>.</exception>
    public NetBrainSitePath Append(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        if (name.Contains(Separator, StringComparison.Ordinal))
            throw new ArgumentException("A site's name can't hold '/'; append one name at a time.", nameof(name));
        return new NetBrainSitePath(_value is null ? name : _value + Separator + name, true);
    }

    /// <summary>Gets whether <paramref name="other"/> is below this site, at any depth.</summary>
    /// <param name="other">The other path.</param>
    /// <returns><see langword="true"/> when <paramref name="other"/> starts with this path and is longer.</returns>
    public bool IsAncestorOf(NetBrainSitePath other) =>
        _value is not null && other._value is { } below && below.Length > _value.Length
        && below.StartsWith(_value, StringComparison.Ordinal) && below[_value.Length] == Separator;

    /// <inheritdoc/>
    public bool Equals(NetBrainSitePath other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainSitePath other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value is null ? 0 : _value.GetHashCode(StringComparison.Ordinal);

    /// <summary>Gets whether two paths name the same site.</summary>
    /// <param name="left">A path.</param>
    /// <param name="right">Another path.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainSitePath left, NetBrainSitePath right) => left.Equals(right);

    /// <summary>Gets whether two paths name different sites.</summary>
    /// <param name="left">A path.</param>
    /// <param name="right">Another path.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainSitePath left, NetBrainSitePath right) => !left.Equals(right);

    /// <summary>Returns the path as NetBrain writes it.</summary>
    /// <returns>The path, such as <c>My Network/EMEA</c>; empty for the empty path.</returns>
    public override string ToString() => _value ?? string.Empty;

    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <summary>Writes the path into a span of characters.</summary>
    /// <param name="destination">Where to write.</param>
    /// <param name="charsWritten">How many characters were written.</param>
    /// <returns><see langword="true"/> when the path fit.</returns>
    public bool TryFormat(Span<char> destination, out int charsWritten)
    {
        ReadOnlySpan<char> text = _value;
        if (text.TryCopyTo(destination))
        {
            charsWritten = text.Length;
            return true;
        }
        charsWritten = 0;
        return false;
    }

    /// <summary>Writes the path into a span of UTF-8 bytes.</summary>
    /// <param name="utf8Destination">Where to write.</param>
    /// <param name="bytesWritten">How many bytes were written.</param>
    /// <returns><see langword="true"/> when the path fit.</returns>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) =>
        Utf8.FromUtf16(_value, utf8Destination, out _, out bytesWritten) == System.Buffers.OperationStatus.Done;

    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
        TryFormat(destination, out charsWritten);

    bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
        TryFormat(utf8Destination, out bytesWritten);

    /// <summary>Parses a path.</summary>
    /// <param name="s">The text, such as <c>My Network/EMEA</c>.</param>
    /// <returns>The path.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is not a path.</exception>
    public static NetBrainSitePath Parse(string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        return Parse(s.AsSpan());
    }

    /// <summary>Parses a path from a span of characters.</summary>
    /// <param name="s">The text.</param>
    /// <returns>The path.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is not a path.</exception>
    public static NetBrainSitePath Parse(ReadOnlySpan<char> s) =>
        TryParse(s, out NetBrainSitePath path) ? path : throw new FormatException(Invalid(s.ToString()));

    /// <summary>Parses a path from UTF-8 text.</summary>
    /// <param name="utf8Text">The text.</param>
    /// <returns>The path.</returns>
    /// <exception cref="FormatException"><paramref name="utf8Text"/> is not a path.</exception>
    public static NetBrainSitePath Parse(ReadOnlySpan<byte> utf8Text) => Parse(Encoding.UTF8.GetString(utf8Text));

    /// <summary>Tries to parse a path.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The path, or the empty path.</param>
    /// <returns><see langword="true"/> when <paramref name="s"/> is a path.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainSitePath result) => TryParse(s.AsSpan(), out result) && s is not null;

    /// <summary>Tries to parse a path from a span of characters.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The path, or the empty path.</param>
    /// <returns><see langword="true"/> when <paramref name="s"/> is a path.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, out NetBrainSitePath result)
    {
        string? normalized = Normalize(s.ToString());
        result = new NetBrainSitePath(normalized, true);
        return normalized is not null;
    }

    /// <summary>Tries to parse a path from UTF-8 text.</summary>
    /// <param name="utf8Text">The text.</param>
    /// <param name="result">The path, or the empty path.</param>
    /// <returns><see langword="true"/> when <paramref name="utf8Text"/> is a path.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, out NetBrainSitePath result) => TryParse(Encoding.UTF8.GetString(utf8Text), out result);

    static NetBrainSitePath IParsable<NetBrainSitePath>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainSitePath>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainSitePath result) => TryParse(s, out result);

    static NetBrainSitePath ISpanParsable<NetBrainSitePath>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s);

    static bool ISpanParsable<NetBrainSitePath>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out NetBrainSitePath result) => TryParse(s, out result);

    static NetBrainSitePath IUtf8SpanParsable<NetBrainSitePath>.Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => Parse(utf8Text);

    static bool IUtf8SpanParsable<NetBrainSitePath>.TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out NetBrainSitePath result) => TryParse(utf8Text, out result);

    /// <summary>Reads a path NetBrain sent: empty text is the empty path, never an error.</summary>
    internal static NetBrainSitePath FromServer(string? text) => new(text is null ? null : Normalize(text.Trim().Trim(Separator)), true);

    private static string? Normalize(string path)
    {
        string trimmed = path.TrimEnd(Separator);
        if (trimmed.Length == 0 || trimmed[0] == Separator || trimmed.Contains("//", StringComparison.Ordinal) || string.IsNullOrWhiteSpace(trimmed)) return null;
        return trimmed;
    }

    private static string Invalid(string path) =>
        "'" + path + "' is not a site path: write the names from the root down, joined by '/', such as 'My Network/EMEA'.";
}
