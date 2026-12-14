// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Triggers;

/// <summary>
/// Represents which data a triggered path map runs on (<c>map_path_para.dataSource</c>); build one with <see cref="Live"/>,
/// <see cref="Baseline"/>, <see cref="Range"/> or <see cref="Around"/>. Spans are sent as NetBrain's duration and unit
/// (days, hours, minutes or seconds, the largest that divides them).
/// </summary>
/// <remarks>NetBrain gives no format for its times; they are sent as ISO 8601 with their offset.</remarks>
public sealed record NetBrainTriggerDataSource
{
    private NetBrainTriggerDataSource(NetBrainTriggerDataSourceType type) => Type = type;

    /// <summary>Gets which data the map runs on.</summary>
    public NetBrainTriggerDataSourceType Type { get; }

    /// <summary>Gets how far back live data reaches, for <see cref="NetBrainTriggerDataSourceType.Live"/>.</summary>
    public TimeSpan? Recent { get; private init; }

    /// <summary>Gets the start of the range, for <see cref="NetBrainTriggerDataSourceType.Range"/>.</summary>
    public DateTimeOffset? Start { get; private init; }

    /// <summary>Gets the end of the range, for <see cref="NetBrainTriggerDataSourceType.Range"/>.</summary>
    public DateTimeOffset? End { get; private init; }

    /// <summary>Gets the point in time, for <see cref="NetBrainTriggerDataSourceType.Around"/>.</summary>
    public DateTimeOffset? Time { get; private init; }

    /// <summary>Gets how far around <see cref="Time"/> data is taken, for <see cref="NetBrainTriggerDataSourceType.Around"/>.</summary>
    public TimeSpan? Radius { get; private init; }

    /// <summary>Creates a data source of live data.</summary>
    /// <param name="recent">How far back the data reaches; NetBrain's default when <see langword="null"/>.</param>
    /// <returns>The data source.</returns>
    public static NetBrainTriggerDataSource Live(TimeSpan? recent = null)
    {
        if (recent is { } span) ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(span, TimeSpan.Zero, nameof(recent));
        return new(NetBrainTriggerDataSourceType.Live) { Recent = recent };
    }

    /// <summary>Creates a data source of the current baseline.</summary>
    /// <returns>The data source.</returns>
    public static NetBrainTriggerDataSource Baseline() => new(NetBrainTriggerDataSourceType.Baseline);

    /// <summary>Creates a data source of the data between two times.</summary>
    /// <param name="start">The start.</param>
    /// <param name="end">The end; after <paramref name="start"/>.</param>
    /// <returns>The data source.</returns>
    public static NetBrainTriggerDataSource Range(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start) throw new ArgumentException("The end of the range must come after its start.", nameof(end));
        return new(NetBrainTriggerDataSourceType.Range) { Start = start, End = end };
    }

    /// <summary>Creates a data source of the data around a point in time.</summary>
    /// <param name="time">The point in time.</param>
    /// <param name="radius">How far around it; NetBrain's default when <see langword="null"/>.</param>
    /// <returns>The data source.</returns>
    public static NetBrainTriggerDataSource Around(DateTimeOffset time, TimeSpan? radius = null)
    {
        if (radius is { } span) ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(span, TimeSpan.Zero, nameof(radius));
        return new(NetBrainTriggerDataSourceType.Around) { Time = time, Radius = radius };
    }
}
