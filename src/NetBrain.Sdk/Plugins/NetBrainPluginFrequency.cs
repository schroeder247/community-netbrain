// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Plugins;

/// <summary>How often a scheduled plugin task runs (<c>type</c>).</summary>
public enum NetBrainPluginFrequencyType
{
    /// <summary>Once (<c>runOnce</c>).</summary>
    Once = 0,

    /// <summary>Every few hours (<c>byHour</c>).</summary>
    Hourly = 2,

    /// <summary>Every few days (<c>byDay</c>).</summary>
    Daily = 3,

    /// <summary>On days of the week, every few weeks (<c>byWeek</c>).</summary>
    Weekly = 4,

    /// <summary>On a day of some months (<c>byMonth</c>).</summary>
    Monthly = 5,
}

/// <summary>A time of day a scheduled plugin task starts at, and optionally ends at, in the schedule's time zone.</summary>
/// <param name="Start">When it starts, after local midnight.</param>
/// <param name="End">When it ends, after local midnight, if it does.</param>
public sealed record NetBrainPluginTimeRange(TimeSpan Start, TimeSpan? End = null);

/// <summary>
/// How often a scheduled plugin task runs: build one with <see cref="Once"/>, <see cref="Hourly"/>, <see cref="Daily"/>,
/// <see cref="Weekly"/> or <see cref="Monthly"/>. Times are after local midnight in the schedule's time zone.
/// </summary>
[JsonConverter(typeof(PluginFrequencyConverter))]
public sealed record NetBrainPluginFrequency
{
    /// <summary>Gets how often.</summary>
    public NetBrainPluginFrequencyType Type { get; init; }

    /// <summary>Gets every how many hours, days or weeks.</summary>
    public int? Interval { get; init; }

    /// <summary>Gets the time a once or hourly task starts at.</summary>
    public TimeSpan? StartTime { get; init; }

    /// <summary>Gets the times a daily, weekly or monthly task runs at.</summary>
    public IReadOnlyList<NetBrainPluginTimeRange> TimeRanges { get; init => field = value ?? []; } = [];

    /// <summary>Gets the days a weekly task runs on.</summary>
    public IReadOnlyList<DayOfWeek> WeekDays { get; init => field = value ?? []; } = [];

    /// <summary>Gets the months a monthly task runs in, 1 to 12.</summary>
    public IReadOnlyList<int> Months { get; init => field = value ?? []; } = [];

    /// <summary>Gets the day of the month a monthly task runs on, 1 to 31.</summary>
    public int? DayOfMonth { get; init; }

    /// <summary>Runs once, at a time of day.</summary>
    /// <param name="at">The time, after local midnight.</param>
    /// <returns>The frequency.</returns>
    public static NetBrainPluginFrequency Once(TimeSpan at) => new() { Type = NetBrainPluginFrequencyType.Once, StartTime = Day(at) };

    /// <summary>Runs every few hours, from a time of day.</summary>
    /// <param name="every">Every how many hours.</param>
    /// <param name="from">The first time, after local midnight.</param>
    /// <returns>The frequency.</returns>
    public static NetBrainPluginFrequency Hourly(int every, TimeSpan from) => new() { Type = NetBrainPluginFrequencyType.Hourly, Interval = Positive(every), StartTime = Day(from) };

    /// <summary>Runs every few days, at times of day.</summary>
    /// <param name="every">Every how many days.</param>
    /// <param name="at">The times, after local midnight.</param>
    /// <returns>The frequency.</returns>
    public static NetBrainPluginFrequency Daily(int every, params IReadOnlyList<TimeSpan> at) =>
        new() { Type = NetBrainPluginFrequencyType.Daily, Interval = Positive(every), TimeRanges = Ranges(at) };

    /// <summary>Runs on days of the week, every few weeks, at times of day.</summary>
    /// <param name="every">Every how many weeks.</param>
    /// <param name="days">The days.</param>
    /// <param name="at">The times, after local midnight.</param>
    /// <returns>The frequency.</returns>
    public static NetBrainPluginFrequency Weekly(int every, IEnumerable<DayOfWeek> days, params IReadOnlyList<TimeSpan> at)
    {
        ArgumentNullException.ThrowIfNull(days);
        List<DayOfWeek> list = [.. days.Distinct()];
        if (list.Count == 0) throw new ArgumentException("Name at least one day.", nameof(days));
        return new() { Type = NetBrainPluginFrequencyType.Weekly, Interval = Positive(every), WeekDays = list, TimeRanges = Ranges(at) };
    }

    /// <summary>Runs on a day of some months, at times of day.</summary>
    /// <param name="months">The months, 1 to 12.</param>
    /// <param name="day">The day of the month, 1 to 31.</param>
    /// <param name="at">The times, after local midnight.</param>
    /// <returns>The frequency.</returns>
    public static NetBrainPluginFrequency Monthly(IEnumerable<int> months, int day, params IReadOnlyList<TimeSpan> at)
    {
        ArgumentNullException.ThrowIfNull(months);
        List<int> list = [.. months.Distinct()];
        if (list.Count == 0 || list.Any(m => m is < 1 or > 12)) throw new ArgumentException("Name months from 1 to 12.", nameof(months));
        ArgumentOutOfRangeException.ThrowIfLessThan(day, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(day, 31);
        return new() { Type = NetBrainPluginFrequencyType.Monthly, Months = list, DayOfMonth = day, TimeRanges = Ranges(at) };
    }

    private static int Positive(int every)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(every, 1);
        return every;
    }

    private static TimeSpan Day(TimeSpan at)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(at, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(at, TimeSpan.FromDays(1));
        return at;
    }

    private static List<NetBrainPluginTimeRange> Ranges(IReadOnlyList<TimeSpan> at)
    {
        ArgumentNullException.ThrowIfNull(at);
        if (at.Count == 0) throw new ArgumentException("Name at least one time.", nameof(at));
        return [.. at.Distinct().Select(t => new NetBrainPluginTimeRange(Day(t)))];
    }
}
