// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Http;

/// <summary>
/// The pace and time limit of a wait that polls NetBrain: a <see cref="PeriodicTimer"/> on the client's clock, so polls
/// start an interval apart however long a reply takes, and a <see cref="TimeoutException"/> naming the last state once
/// the limit has passed. Every <c>RunAndWaitAsync</c> and <c>WaitAsync</c> polls through one.
/// </summary>
internal sealed class NetBrainPoll : IDisposable
{
    private readonly PeriodicTimer _timer;
    private readonly TimeProvider _time;
    private readonly TimeSpan _limit;
    private readonly long _started;

    public NetBrainPoll(TimeSpan interval, TimeSpan limit, TimeProvider time)
    {
        _time = time;
        _limit = limit;
        _started = time.GetTimestamp();
        _timer = new PeriodicTimer(interval, time);
    }

    /// <summary>Gets how long the wait has lasted.</summary>
    public TimeSpan Elapsed => _time.GetElapsedTime(_started);

    /// <summary>Waits for the next poll's turn, or throws a <see cref="TimeoutException"/> with <paramref name="lastState"/>'s text once the limit has passed.</summary>
    public async ValueTask NextAsync(Func<string> lastState, CancellationToken cancellationToken)
    {
        if (Elapsed >= _limit) throw new TimeoutException(lastState());
        await _timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false);
    }

    public void Dispose() => _timer.Dispose();
}
