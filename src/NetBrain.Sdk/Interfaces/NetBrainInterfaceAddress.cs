// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Community.NetBrain.Http;

namespace Community.NetBrain.Interfaces;

/// <summary>
/// An interface's address and the length of its network's prefix, such as <c>10.8.3.2/30</c>. <see cref="IPNetwork"/>
/// holds only the network (<c>10.8.3.0/30</c>), so this keeps the interface's own address beside it. It parses and
/// formats as <see cref="IPAddress"/> does.
/// </summary>
/// <remarks><see langword="default"/> is <c>0.0.0.0/0</c>.</remarks>
public readonly struct NetBrainInterfaceAddress :
    IEquatable<NetBrainInterfaceAddress>, IParsable<NetBrainInterfaceAddress>, ISpanParsable<NetBrainInterfaceAddress>, ISpanFormattable,
    IUtf8SpanParsable<NetBrainInterfaceAddress>, IUtf8SpanFormattable
{
    private readonly IPAddress? _address;

    /// <summary>Initializes an interface address.</summary>
    /// <param name="address">The interface's address.</param>
    /// <param name="prefixLength">The prefix length: 0 to 32 for IPv4, 0 to 128 for IPv6.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="prefixLength"/> is out of range for the address's family.</exception>
    public NetBrainInterfaceAddress(IPAddress address, int prefixLength)
    {
        ArgumentNullException.ThrowIfNull(address);
        ArgumentOutOfRangeException.ThrowIfNegative(prefixLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(prefixLength, MaximumPrefix(address));
        _address = address;
        PrefixLength = prefixLength;
    }

    /// <summary>Gets the interface's own address.</summary>
    public IPAddress Address => _address ?? IPAddress.Any;

    /// <summary>Gets the prefix length.</summary>
    public int PrefixLength { get; }

    /// <summary>Gets the network the address is in, such as <c>10.8.3.0/30</c>.</summary>
    public IPNetwork Network => new(Masked(Address, PrefixLength), PrefixLength);

    /// <inheritdoc/>
    public bool Equals(NetBrainInterfaceAddress other) => PrefixLength == other.PrefixLength && Address.Equals(other.Address);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is NetBrainInterfaceAddress other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Address, PrefixLength);

    /// <summary>Gets whether two interface addresses are the same.</summary>
    /// <param name="left">An address.</param>
    /// <param name="right">Another address.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool operator ==(NetBrainInterfaceAddress left, NetBrainInterfaceAddress right) => left.Equals(right);

    /// <summary>Gets whether two interface addresses differ.</summary>
    /// <param name="left">An address.</param>
    /// <param name="right">Another address.</param>
    /// <returns><see langword="true"/> when they differ.</returns>
    public static bool operator !=(NetBrainInterfaceAddress left, NetBrainInterfaceAddress right) => !left.Equals(right);

    /// <summary>Returns the address and prefix, such as <c>10.8.3.2/30</c>.</summary>
    /// <returns>The text.</returns>
    public override string ToString() => Address + "/" + PrefixLength.ToString(CultureInfo.InvariantCulture);

    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <summary>Writes the address and prefix into a span of characters.</summary>
    /// <param name="destination">Where to write.</param>
    /// <param name="charsWritten">How many characters were written.</param>
    /// <returns><see langword="true"/> when it fit.</returns>
    public bool TryFormat(Span<char> destination, out int charsWritten)
    {
        charsWritten = 0;
        if (!Address.TryFormat(destination, out int written) || written >= destination.Length) return false;
        destination[written] = '/';
        if (!PrefixLength.TryFormat(destination[(written + 1)..], out int digits, default, CultureInfo.InvariantCulture)) return false;
        charsWritten = written + 1 + digits;
        return true;
    }

    /// <summary>Writes the address and prefix into a span of UTF-8 bytes.</summary>
    /// <param name="utf8Destination">Where to write.</param>
    /// <param name="bytesWritten">How many bytes were written.</param>
    /// <returns><see langword="true"/> when it fit.</returns>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten)
    {
        bytesWritten = 0;
        if (!Address.TryFormat(utf8Destination, out int written) || written >= utf8Destination.Length) return false;
        utf8Destination[written] = (byte)'/';
        if (!PrefixLength.TryFormat(utf8Destination[(written + 1)..], out int digits, default, CultureInfo.InvariantCulture)) return false;
        bytesWritten = written + 1 + digits;
        return true;
    }

    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
        TryFormat(destination, out charsWritten);

    bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
        TryFormat(utf8Destination, out bytesWritten);

    /// <summary>Parses an address and prefix, such as <c>10.8.3.2/30</c>; a bare address is a host route (<c>/32</c> or <c>/128</c>).</summary>
    /// <param name="s">The text.</param>
    /// <returns>The interface address.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is not an address and prefix.</exception>
    public static NetBrainInterfaceAddress Parse(string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        return Parse(s.AsSpan());
    }

    /// <summary>Parses an address and prefix from a span of characters.</summary>
    /// <param name="s">The text.</param>
    /// <returns>The interface address.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is not an address and prefix.</exception>
    public static NetBrainInterfaceAddress Parse(ReadOnlySpan<char> s) =>
        TryParse(s, out NetBrainInterfaceAddress address) ? address
        : throw new FormatException("'" + s.ToString() + "' is not an interface address: write it as 10.8.3.2/30.");

    /// <summary>Parses an address and prefix from UTF-8 text.</summary>
    /// <param name="utf8Text">The text.</param>
    /// <returns>The interface address.</returns>
    /// <exception cref="FormatException"><paramref name="utf8Text"/> is not an address and prefix.</exception>
    public static NetBrainInterfaceAddress Parse(ReadOnlySpan<byte> utf8Text) => Parse(Encoding.UTF8.GetString(utf8Text));

    /// <summary>Tries to parse an address and prefix.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The interface address, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> when <paramref name="s"/> is an address and prefix.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NetBrainInterfaceAddress result) => TryParse(s.AsSpan(), out result) && s is not null;

    /// <summary>Tries to parse an address and prefix from a span of characters.</summary>
    /// <param name="s">The text.</param>
    /// <param name="result">The interface address, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> when <paramref name="s"/> is an address and prefix.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, out NetBrainInterfaceAddress result)
    {
        result = default;
        s = s.Trim();
        int slash = s.IndexOf('/');
        ReadOnlySpan<char> host = slash < 0 ? s : s[..slash];
        if (!NetBrainValues.TryParseAddress(host, out IPAddress? address)) return false;
        int prefix = MaximumPrefix(address);
        if (slash >= 0 && (!int.TryParse(s[(slash + 1)..], NumberStyles.None, CultureInfo.InvariantCulture, out prefix) || prefix > MaximumPrefix(address))) return false;
        result = new NetBrainInterfaceAddress(address, prefix);
        return true;
    }

    /// <summary>Tries to parse an address and prefix from UTF-8 text.</summary>
    /// <param name="utf8Text">The text.</param>
    /// <param name="result">The interface address, or <see langword="default"/>.</param>
    /// <returns><see langword="true"/> when <paramref name="utf8Text"/> is an address and prefix.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, out NetBrainInterfaceAddress result) => TryParse(Encoding.UTF8.GetString(utf8Text), out result);

    static NetBrainInterfaceAddress IParsable<NetBrainInterfaceAddress>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<NetBrainInterfaceAddress>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NetBrainInterfaceAddress result) => TryParse(s, out result);

    static NetBrainInterfaceAddress ISpanParsable<NetBrainInterfaceAddress>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s);

    static bool ISpanParsable<NetBrainInterfaceAddress>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out NetBrainInterfaceAddress result) => TryParse(s, out result);

    static NetBrainInterfaceAddress IUtf8SpanParsable<NetBrainInterfaceAddress>.Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => Parse(utf8Text);

    static bool IUtf8SpanParsable<NetBrainInterfaceAddress>.TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out NetBrainInterfaceAddress result) => TryParse(utf8Text, out result);

    private static int MaximumPrefix(IPAddress address) => address.AddressFamily == AddressFamily.InterNetworkV6 ? 128 : 32;

    private static IPAddress Masked(IPAddress address, int prefix)
    {
        byte[] bytes = address.GetAddressBytes();
        for (int bit = prefix; bit < bytes.Length * 8; bit++) bytes[bit / 8] &= (byte)~(0x80 >> (bit % 8));
        return new IPAddress(bytes);
    }
}
