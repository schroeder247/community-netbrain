// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Plugins;

/// <summary>
/// When a scheduled plugin task runs: a start date (and end date) in a Windows time zone, and a frequency. Build one with
/// one of the <c>Starting</c> methods, which work out the UTC instants NetBrain asks for.
/// </summary>
public sealed record NetBrainPluginSchedule
{
    /// <summary>Gets the local start date, sent as <c>yyyy-MM-dd</c>.</summary>
    [JsonConverter(typeof(DayConverter))]
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the Windows time zone id, such as <c>Eastern Standard Time</c>.</summary>
    public string? TimeZone { get; init; }

    /// <summary>Gets the start date's local midnight, in UTC (not the run time).</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? Start { get; init; }

    /// <summary>Gets whether the task has an end date.</summary>
    [JsonPropertyName("enableEnd")]
    public bool? HasEndDate { get; init; }

    /// <summary>Gets the local end date, sent as <c>yyyy-MM-dd</c>.</summary>
    [JsonConverter(typeof(DayConverter))]
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets the end date's local midnight, in UTC.</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? End { get; init; }

    /// <summary>Gets how often it runs.</summary>
    public NetBrainPluginFrequency? Frequency { get; init; }

    /// <summary>Builds a schedule from local dates in a time zone named by its id.</summary>
    /// <param name="startDate">The first day.</param>
    /// <param name="timeZone">
    /// The time zone: a Windows id, such as <c>Eastern Standard Time</c>, or an IANA id, such as <c>America/New_York</c>, which
    /// is turned into the Windows id NetBrain takes. Both need the machine's time zone data (ICU on Linux and macOS); where it
    /// cannot resolve them, use the overload that takes a <see cref="TimeZoneInfo"/>.
    /// </param>
    /// <param name="frequency">How often.</param>
    /// <param name="endDate">The last day, if any.</param>
    /// <returns>The schedule.</returns>
    public static NetBrainPluginSchedule Starting(DateOnly startDate, string timeZone, NetBrainPluginFrequency frequency, DateOnly? endDate = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(timeZone);
        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        string windows = !zone.HasIanaId ? timeZone
            : TimeZoneInfo.TryConvertIanaIdToWindowsId(zone.Id, out string? converted) ? converted
            : throw new ArgumentException("This machine cannot turn the IANA time zone '" + timeZone + "' into the Windows id NetBrain takes; pass the TimeZoneInfo with its Windows id.", nameof(timeZone));
        return Starting(startDate, zone, windows, frequency, endDate);
    }

    /// <summary>Builds a schedule from local dates in a time zone given as itself and by the Windows id NetBrain takes; works on any machine.</summary>
    /// <param name="startDate">The first day.</param>
    /// <param name="zone">The time zone, for working out its midnights.</param>
    /// <param name="windowsTimeZoneId">The zone's Windows id, such as <c>Eastern Standard Time</c>, which NetBrain is sent.</param>
    /// <param name="frequency">How often.</param>
    /// <param name="endDate">The last day, if any.</param>
    /// <returns>The schedule.</returns>
    public static NetBrainPluginSchedule Starting(DateOnly startDate, TimeZoneInfo zone, string windowsTimeZoneId, NetBrainPluginFrequency frequency, DateOnly? endDate = null)
    {
        ArgumentNullException.ThrowIfNull(zone);
        ArgumentException.ThrowIfNullOrWhiteSpace(windowsTimeZoneId);
        ArgumentNullException.ThrowIfNull(frequency);
        if (endDate < startDate) throw new ArgumentException("The end date comes before the start date.", nameof(endDate));
        return new()
        {
            StartDate = startDate,
            TimeZone = windowsTimeZoneId,
            Start = Midnight(startDate, zone),
            HasEndDate = endDate is not null,
            EndDate = endDate,
            End = endDate is { } end ? Midnight(end, zone) : null,
            Frequency = frequency,
        };
    }

    private static DateTimeOffset Midnight(DateOnly date, TimeZoneInfo zone)
    {
        DateTime local = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return new DateTimeOffset(local, zone.GetUtcOffset(local)).ToUniversalTime();
    }
}
