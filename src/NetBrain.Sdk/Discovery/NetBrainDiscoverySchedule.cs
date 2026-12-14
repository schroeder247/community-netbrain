// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Discovery;

/// <summary>Represents when a scheduled discovery task runs; build one with <see cref="Once"/>, <see cref="Daily"/> and the like.</summary>
public sealed record NetBrainDiscoverySchedule
{
    private NetBrainDiscoverySchedule(NetBrainDiscoveryFrequency frequency, int? interval, IReadOnlyList<TimeOnly> startTimes)
    {
        if (startTimes.Count == 0) throw new ArgumentException("A schedule needs at least one start time.", nameof(startTimes));
        Frequency = frequency;
        Interval = interval;
        StartTimes = startTimes;
    }

    /// <summary>Gets how often the task runs.</summary>
    public NetBrainDiscoveryFrequency Frequency { get; }

    /// <summary>Gets every how many hours, days or weeks it runs, for those frequencies.</summary>
    public int? Interval { get; }

    /// <summary>Gets the times of day it starts.</summary>
    public IReadOnlyList<TimeOnly> StartTimes { get; }

    /// <summary>Gets the weekdays it runs on, for <see cref="NetBrainDiscoveryFrequency.Weekly"/>.</summary>
    public IReadOnlyList<DayOfWeek> Weekdays { get; private init; } = [];

    /// <summary>Gets the day of the month it runs on, for <see cref="NetBrainDiscoveryFrequency.Monthly"/>.</summary>
    public int? DayOfMonth { get; private init; }

    /// <summary>Gets the months it runs in (1–12), for <see cref="NetBrainDiscoveryFrequency.Monthly"/>.</summary>
    public IReadOnlyList<int> Months { get; private init; } = [];

    /// <summary>Creates a schedule that runs once.</summary>
    /// <param name="at">The time of day.</param>
    /// <returns>The schedule.</returns>
    public static NetBrainDiscoverySchedule Once(TimeOnly at) => new(NetBrainDiscoveryFrequency.Once, null, [at]);

    /// <summary>Creates a schedule that runs every <paramref name="hours"/> hours from <paramref name="from"/>.</summary>
    /// <param name="hours">The interval in hours.</param>
    /// <param name="from">The first start time of a day.</param>
    /// <returns>The schedule.</returns>
    public static NetBrainDiscoverySchedule Hourly(int hours, TimeOnly from)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(hours, 1);
        return new(NetBrainDiscoveryFrequency.Hourly, hours, [from]);
    }

    /// <summary>Creates a schedule that runs every <paramref name="days"/> days at the given times.</summary>
    /// <param name="days">The interval in days.</param>
    /// <param name="at">The start times.</param>
    /// <returns>The schedule.</returns>
    public static NetBrainDiscoverySchedule Daily(int days, params TimeOnly[] at)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(days, 1);
        ArgumentNullException.ThrowIfNull(at);
        return new(NetBrainDiscoveryFrequency.Daily, days, [.. at]);
    }

    /// <summary>Creates a schedule that runs on <paramref name="weekdays"/> every <paramref name="weeks"/> weeks.</summary>
    /// <param name="weeks">The interval in weeks.</param>
    /// <param name="weekdays">The days of the week.</param>
    /// <param name="at">The start time.</param>
    /// <returns>The schedule.</returns>
    public static NetBrainDiscoverySchedule Weekly(int weeks, DayOfWeek[] weekdays, TimeOnly at)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(weeks, 1);
        ArgumentNullException.ThrowIfNull(weekdays);
        if (weekdays.Length == 0) throw new ArgumentException("A weekly schedule needs at least one weekday.", nameof(weekdays));
        return new(NetBrainDiscoveryFrequency.Weekly, weeks, [at]) { Weekdays = [.. weekdays] };
    }

    /// <summary>Creates a schedule that runs on <paramref name="dayOfMonth"/> of the given months.</summary>
    /// <param name="dayOfMonth">The day of the month, 1–31.</param>
    /// <param name="months">The months, 1–12; empty for every month.</param>
    /// <param name="at">The start time.</param>
    /// <returns>The schedule.</returns>
    public static NetBrainDiscoverySchedule Monthly(int dayOfMonth, int[] months, TimeOnly at)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(dayOfMonth, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(dayOfMonth, 31);
        ArgumentNullException.ThrowIfNull(months);
        foreach (int month in months)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(month, 1, nameof(months));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12, nameof(months));
        }
        return new(NetBrainDiscoveryFrequency.Monthly, null, [at]) { DayOfMonth = dayOfMonth, Months = months.Length == 0 ? [.. Enumerable.Range(1, 12)] : [.. months] };
    }
}
