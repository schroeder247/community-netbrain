// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Runtime.CompilerServices;

namespace Community.NetBrain.Http;

/// <summary>The clock behind every <c>WatchAsync</c>: poll numbers, an interval apart from start to start.</summary>
internal static class NetBrainWatcher
{
    /// <summary>
    /// Yields 1, 2, 3 and so on: the first at once, each next one an interval after the one before it started, however long
    /// the caller took over it, until the token is cancelled.
    /// </summary>
    public static async IAsyncEnumerable<int> TicksAsync(TimeProvider time, TimeSpan interval, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        for (int poll = 1; ; poll++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Task pause = Task.Delay(interval, time, cancellationToken);
            yield return poll;
            try
            {
                await pause.ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                yield break;
            }
        }
    }
}
