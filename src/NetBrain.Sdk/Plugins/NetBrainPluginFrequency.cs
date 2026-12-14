// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Plugins;

/// <summary>
/// How often a scheduled plugin task runs: build one with <see cref="Once"/>, <see cref="Hourly"/>, <see cref="Daily"/>,
/// <see cref="Weekly"/> or <see cref="Monthly"/>. Times are times of day in the schedule's time zone.
/// </summary>
[JsonConverter(typeof(PluginFrequencyConverter))]
public sealed record NetBrainPluginFrequency
{
    /// <summary>Gets how often.</summary>
    public NetBrainPluginFrequencyType Type { get; init; }

    /// <summary>Gets every how many hours, days or weeks.</summary>
    public int? Interval { get; init; }

    /// <summary>Gets the time a once or hourly task starts at.</summary>
    public TimeOnly? StartTime { get; init; }

    /// <summary>Gets the times a daily, weekly or monthly task runs at.</summary>
    public IReadOnlyList<NetBrainPluginTimeRange> TimeRanges { get; init => field = value ?? []; } = [];

    /// <summary>Gets the days a weekly task runs on.</summary>
    public IReadOnlyList<DayOfWeek> WeekDays { get; init => field = value ?? []; } = [];

    /// <summary>Gets the months a monthly task runs in, 1 to 12.</summary>
    public IReadOnlyList<int> Months { get; init => field = value ?? []; } = [];

    /// <summary>Gets the day of the month a monthly task runs on, 1 to 31.</summary>
    public int? DayOfMonth { get; init; }

    /// <summary>Runs once, at a time of day.</summary>
    /// <param name="at">The time of day.</param>
    /// <returns>The frequency.</returns>
    public static NetBrainPluginFrequency Once(TimeOnly at) => new() { Type = NetBrainPluginFrequencyType.Once, StartTime = at };

    /// <summary>Runs every few hours, from a time of day.</summary>
    /// <param name="hours">Every how many hours.</param>
    /// <param name="from">The first time of a day.</param>
    /// <returns>The frequency.</returns>
    public static NetBrainPluginFrequency Hourly(int hours, TimeOnly from) => new() { Type = NetBrainPluginFrequencyType.Hourly, Interval = Positive(hours), StartTime = from };

    /// <summary>Runs every few days, at times of day.</summary>
    /// <param name="days">Every how many days.</param>
    /// <param name="at">The times of day.</param>
    /// <returns>The frequency.</returns>
    public static NetBrainPluginFrequency Daily(int days, params TimeOnly[] at) =>
        new() { Type = NetBrainPluginFrequencyType.Daily, Interval = Positive(days), TimeRanges = Ranges(at) };

    /// <summary>Runs on days of the week, every few weeks, at times of day.</summary>
    /// <param name="weeks">Every how many weeks.</param>
    /// <param name="weekdays">The days of the week.</param>
    /// <param name="at">The times of day.</param>
    /// <returns>The frequency.</returns>
    public static NetBrainPluginFrequency Weekly(int weeks, DayOfWeek[] weekdays, params TimeOnly[] at)
    {
        ArgumentNullException.ThrowIfNull(weekdays);
        List<DayOfWeek> list = [.. weekdays.Distinct()];
        if (list.Count == 0) throw new ArgumentException("Name at least one day.", nameof(weekdays));
        return new() { Type = NetBrainPluginFrequencyType.Weekly, Interval = Positive(weeks), WeekDays = list, TimeRanges = Ranges(at) };
    }

    /// <summary>Runs on a day of some months, at times of day.</summary>
    /// <param name="dayOfMonth">The day of the month, 1 to 31.</param>
    /// <param name="months">The months, 1 to 12.</param>
    /// <param name="at">The times of day.</param>
    /// <returns>The frequency.</returns>
    public static NetBrainPluginFrequency Monthly(int dayOfMonth, int[] months, params TimeOnly[] at)
    {
        ArgumentNullException.ThrowIfNull(months);
        List<int> list = [.. months.Distinct()];
        if (list.Count == 0 || list.Any(m => m is < 1 or > 12)) throw new ArgumentException("Name months from 1 to 12.", nameof(months));
        ArgumentOutOfRangeException.ThrowIfLessThan(dayOfMonth, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(dayOfMonth, 31);
        return new() { Type = NetBrainPluginFrequencyType.Monthly, Months = list, DayOfMonth = dayOfMonth, TimeRanges = Ranges(at) };
    }

    private static int Positive(int every)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(every, 1);
        return every;
    }

    private static List<NetBrainPluginTimeRange> Ranges(TimeOnly[] at)
    {
        ArgumentNullException.ThrowIfNull(at);
        if (at.Length == 0) throw new ArgumentException("Name at least one time.", nameof(at));
        return [.. at.Distinct().Select(t => new NetBrainPluginTimeRange { Start = t })];
    }
}
