// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain;

/// <summary>
/// How a <c>RunAndWaitAsync</c> or <c>WaitAsync</c> method polls NetBrain for work it is doing: how often it asks, and
/// how long it waits in all before giving up with a <see cref="TimeoutException"/>.
/// </summary>
/// <remarks>
/// Every long-running call takes these options in the same place, after its own arguments and before the
/// <see cref="CancellationToken"/>. Leave a property unset (or pass no options) to use the area's default, which each
/// method's documentation names. Cancelling the token stops the wait, not the work: NetBrain carries on.
/// </remarks>
/// <example>
/// <code>
/// var results = await netbrain.Discovery.RunAndWaitAsync("Nightly core", new() { Timeout = TimeSpan.FromMinutes(30) });
/// </code>
/// </example>
public sealed record NetBrainPollingOptions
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
    /// How long to wait in all, counted from the first poll; more than zero, or <see cref="System.Threading.Timeout.InfiniteTimeSpan"/>
    /// to wait until the work ends or the token is cancelled. Unset means the area's default.
    /// </summary>
    public TimeSpan? Timeout
    {
        get;
        init
        {
            if (value is { } timeout && timeout != System.Threading.Timeout.InfiniteTimeSpan)
                ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeout, TimeSpan.Zero, nameof(Timeout));
            field = value;
        }
    }
}
