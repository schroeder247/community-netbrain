// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;

namespace Community.NetBrain.Http;

/// <summary>
/// Reads NetBrain's text into the BCL's types, leniently (ADR 0009 §1): each form NetBrain's pages document parses, and
/// empty, missing or unknown text is <see langword="null"/>, never an error that would lose the rest of a reply. Writes
/// are in the one form a page documents.
/// </summary>
internal static partial class NetBrainValues
{
    /// <summary>Parses an address; only full dotted IPv4 (four parts) and IPv6 are accepted, not <c>inet_aton</c>'s short forms.</summary>
    public static bool TryParseAddress(ReadOnlySpan<char> text, [NotNullWhen(true)] out IPAddress? address)
    {
        address = null;
        text = text.Trim();
        if (text.IsEmpty) return false;
        bool v6 = text.Contains(':');
        if (!v6 && text.Count('.') != 3) return false;
        return IPAddress.TryParse(text, out address);
    }

    /// <summary>An address, or <see langword="null"/>.</summary>
    public static IPAddress? Address(string? text) => TryParseAddress(text, out IPAddress? address) ? address : null;

    /// <summary>Every address that parses, in order; the rest are left out.</summary>
    public static IReadOnlyList<IPAddress> Addresses(IEnumerable<string?>? texts) =>
        texts is null ? [] : [.. texts.Select(Address).OfType<IPAddress>()];

    /// <summary>A MAC address in any of the forms <see cref="PhysicalAddress.TryParse(string?, out PhysicalAddress?)"/> takes, or <see langword="null"/>.</summary>
    public static PhysicalAddress? Mac(string? text) =>
        !string.IsNullOrWhiteSpace(text) && PhysicalAddress.TryParse(text.Trim(), out PhysicalAddress? mac) && mac.GetAddressBytes().Length > 0 ? mac : null;

    /// <summary>A MAC address as NetBrain's pages write it: Cisco's dotted form, <c>AABB.CC80.1300</c>.</summary>
    public static string MacText(PhysicalAddress mac)
    {
        ArgumentNullException.ThrowIfNull(mac);
        string hex = Convert.ToHexString(mac.GetAddressBytes());
        return hex.Length == 12 ? hex[..4] + "." + hex[4..8] + "." + hex[8..] : hex;
    }

    /// <summary>A network such as <c>10.1.1.0/24</c>, or <see langword="null"/>; host bits are cleared, as <see cref="IPNetwork"/> does.</summary>
    public static IPNetwork? Network(string? text) =>
        !string.IsNullOrWhiteSpace(text) && IPNetwork.TryParse(text.Trim(), out IPNetwork network) ? network : null;

    /// <summary>
    /// A moment in any documented form: ISO 8601, <c>1/25/2019 2:31:35 PM</c>, <c>1/2/3000,12:00:00 AM</c>, git's
    /// <c>Mon Oct 14 15:34:19 2019 +0800</c>, or a Unix time in seconds or milliseconds; text without a zone is UTC.
    /// </summary>
    public static DateTimeOffset? Moment(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        string trimmed = CommaBeforeTime().Replace(text.Trim(), " ");
        if (long.TryParse(trimmed, NumberStyles.None, CultureInfo.InvariantCulture, out long unix)) return Moment(unix);
        if (DateTimeOffset.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset moment)) return moment;
        return DateTimeOffset.TryParseExact(trimmed, "ddd MMM d HH:mm:ss yyyy zzz", CultureInfo.InvariantCulture, DateTimeStyles.AllowInnerWhite, out moment) ? moment : null;
    }

    /// <summary>A Unix time in seconds, or in milliseconds when it is too large to be seconds; zero or less is none.</summary>
    public static DateTimeOffset? Moment(long unix) => unix switch
    {
        <= 0 => null,
        > 100_000_000_000 => DateTimeOffset.FromUnixTimeMilliseconds(unix),
        _ => DateTimeOffset.FromUnixTimeSeconds(unix),
    };

    /// <summary>A day, <c>2026-01-01</c> or any invariant form, or <see langword="null"/>.</summary>
    public static DateOnly? Day(string? text) =>
        !string.IsNullOrWhiteSpace(text) && DateOnly.TryParse(text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day) ? day : null;

    /// <summary>
    /// A duration in any documented form: <c>9h 40m 34s</c>, <c>00:00:00</c>, <c>1.02:03:04</c>, or a bare number of
    /// seconds; or <see langword="null"/>.
    /// </summary>
    public static TimeSpan? Duration(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        string trimmed = text.Trim();
        if (double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out double seconds)) return Seconds(seconds);
        if (Units().Match(trimmed) is { Success: true } units && units.Length > 0 && (units.Groups[1].Success || units.Groups[2].Success || units.Groups[3].Success || units.Groups[4].Success))
        {
            static long Part(Group group) => group.Success ? long.Parse(group.Value, CultureInfo.InvariantCulture) : 0;
            return TimeSpan.FromDays(Part(units.Groups[1])) + TimeSpan.FromHours(Part(units.Groups[2]))
                + TimeSpan.FromMinutes(Part(units.Groups[3])) + TimeSpan.FromSeconds(Part(units.Groups[4]));
        }
        return TimeSpan.TryParse(trimmed, CultureInfo.InvariantCulture, out TimeSpan span) && span >= TimeSpan.Zero ? span : null;
    }

    /// <summary>A number of seconds, or <see langword="null"/> for none or a negative count.</summary>
    public static TimeSpan? Seconds(double? seconds) => seconds is >= 0 and < 1e12 ? TimeSpan.FromSeconds(seconds.Value) : null;

    /// <summary>A moment as the request pages write it: UTC, to the millisecond, with <c>Z</c> (<c>2026-01-01T08:00:00.000Z</c>).</summary>
    public static string MomentText(DateTimeOffset moment) =>
        moment.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);

    /// <summary>A duration as a whole number of minutes, rounded up, for a request.</summary>
    public static long WholeMinutes(TimeSpan duration) => (long)Math.Ceiling(duration.TotalMinutes);

    /// <summary>A duration as a whole number of seconds, rounded up, for a request.</summary>
    public static int WholeSeconds(TimeSpan duration) => (int)Math.Ceiling(duration.TotalSeconds);

    [GeneratedRegex(@"(?<=\d),\s*(?=\d{1,2}:)")]
    private static partial Regex CommaBeforeTime();

    [GeneratedRegex(@"^\s*(?:(\d+)\s*d)?\s*(?:(\d+)\s*h)?\s*(?:(\d+)\s*m(?:in)?)?\s*(?:(\d+)\s*s)?\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex Units();
}
