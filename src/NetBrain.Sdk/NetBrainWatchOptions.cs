// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain;

/// <summary>
/// How a <c>WatchAsync</c> method follows NetBrain: how often it asks, and from when it reports.
/// </summary>
/// <remarks>
/// NetBrain's REST API has no push channel (no webhooks, no server-sent events), so every watch polls and reports only
/// what is new or changed since its last poll. A watch runs until its token is cancelled, or until the work it follows
/// ends where its documentation says so. A poll that fails ends the watch with that exception; the transport has already
/// retried what can be retried.
/// </remarks>
/// <example>
/// <code>
/// await foreach (NetBrainEvent alert in netbrain.EventConsole.WatchAsync(new() { Levels = [NetBrainEventLevel.Error] }, cancellationToken: stop))
///     Console.WriteLine($"{alert.Device}: {alert.Description}");
/// </code>
/// </example>
public sealed record NetBrainWatchOptions
{
    /// <summary>The time between the starts of two polls; more than zero. Unset means the area's default.</summary>
    public TimeSpan? Interval
    {
        get;
        init
        {
            if (value is { } interval) ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero, nameof(Interval));
            field = value;
        }
    }

    /// <summary>
    /// Reports what NetBrain already holds from this time on, before what happens next. Unset means only what is new or
    /// changed after the watch starts: the first poll is a baseline and reports nothing.
    /// </summary>
    public DateTimeOffset? Since { get; init; }
}
