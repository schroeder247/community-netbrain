// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;

namespace Community.NetBrain.Http;

/// <summary>What one poll found: whether the work has ended, its result if so, and its state for logs and timeouts.</summary>
internal readonly record struct NetBrainPoll<T>(bool Ended, T Result, string State)
{
    public static NetBrainPoll<T> Done(T result, string state) => new(true, result, state);

    public static NetBrainPoll<T> Pending(string state) => new(false, default!, state);
}

/// <summary>The one polling loop behind every <c>RunAndWaitAsync</c> and <c>WaitAsync</c>.</summary>
internal static class NetBrainPoller
{
    /// <summary>
    /// Polls until <paramref name="poll"/> answers that the work ended, and answers its result. A poll that finds the
    /// work failed throws; the wait throws <see cref="TimeoutException"/>, naming <paramref name="what"/> and its last
    /// state, once the timeout has passed.
    /// </summary>
    /// <param name="time">The client's clock.</param>
    /// <param name="options">The caller's options, or <see langword="null"/> for the defaults.</param>
    /// <param name="defaultInterval">The area's interval.</param>
    /// <param name="defaultTimeout">The area's timeout.</param>
    /// <param name="what">The work, as a timeout names it: "Discovery task 'Nightly'".</param>
    /// <param name="poll">Asks once; takes the 1-based poll number and the time since the first poll.</param>
    /// <param name="cancellationToken">Cancels the wait.</param>
    public static async Task<T> PollAsync<T>(TimeProvider time, NetBrainPollingOptions? options, TimeSpan defaultInterval, TimeSpan defaultTimeout,
        string what, Func<int, TimeSpan, CancellationToken, Task<NetBrainPoll<T>>> poll, CancellationToken cancellationToken)
    {
        TimeSpan interval = options?.Interval ?? defaultInterval;
        TimeSpan limit = options?.Timeout ?? defaultTimeout;
        long started = time.GetTimestamp();
        for (int polls = 1; ; polls++)
        {
            // The pause runs while the state is asked for, so polls start an interval apart however long a reply takes.
            Task pause = Task.Delay(interval, time, cancellationToken);
            NetBrainPoll<T> outcome = await poll(polls, time.GetElapsedTime(started), cancellationToken).ConfigureAwait(false);
            if (outcome.Ended) return outcome.Result;
            if (limit != Timeout.InfiniteTimeSpan && time.GetElapsedTime(started) >= limit)
                throw new TimeoutException(string.Create(CultureInfo.InvariantCulture, $"{what} was still {outcome.State} after {limit}."));
            await pause.ConfigureAwait(false);
        }
    }
}
