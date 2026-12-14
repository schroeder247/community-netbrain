// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Net;
using System.Runtime.CompilerServices;
using Community.NetBrain.Http;

namespace Community.NetBrain.Paths;

/// <summary>
/// The path calls of R10.1 and later: the core's, with a calculation's state (documented from R10), waiting for a
/// calculation to finish, and the paths saved in Path Browser (R10.1).
/// </summary>
public class NetBrainR11PathsClient : NetBrainPathsClient
{
    private static readonly TimeSpan s_defaultPollInterval = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan s_defaultTimeout = TimeSpan.FromMinutes(10);

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR11PathsClient()
    {
    }

    internal NetBrainR11PathsClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <summary>Answers a calculation's state (<c>GET /V1/CMDB/Path/Calculation/{taskID}/Status</c>).</summary>
    /// <param name="taskId">The calculation's task id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state; <see cref="NetBrainPathCalculationStatus.Unknown"/> for a code this SDK does not know.</returns>
    public virtual Task<NetBrainPathCalculationStatus> GetStatusAsync(string taskId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/Status").Route("taskID", taskId), PathsJsonContext.Default.PathStatusEnvelope,
            static reply => reply.Result?.ResultCode is int code && Enum.IsDefined((NetBrainPathCalculationStatus)code)
                ? (NetBrainPathCalculationStatus)code
                : NetBrainPathCalculationStatus.Unknown, cancellationToken);
    }

    /// <summary>
    /// Starts a path calculation, waits for it to finish and answers what it found. Each calculation has a task id of
    /// its own, so the state read is always this calculation's.
    /// </summary>
    /// <param name="request">
    /// The path; its gateway as <see cref="NetBrainPathsClient.ResolveGatewaysAsync(IPAddress, CancellationToken)"/>
    /// answered it, or none for the first gateway NetBrain resolves for the source.
    /// </param>
    /// <param name="pollInterval">How often to ask for the state; 2 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 10 minutes when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the calculation goes on on the server).</param>
    /// <returns>The calculation's task id and overview.</returns>
    /// <exception cref="NetBrainApiException">The calculation failed or was stopped.</exception>
    /// <exception cref="TimeoutException">The calculation did not finish within <paramref name="timeout"/>.</exception>
    public virtual async Task<NetBrainPathCalculation> RunAndWaitAsync(NetBrainPathRequest request, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        CheckWait(pollInterval, timeout);
        string taskId = await StartAsync(request, cancellationToken).ConfigureAwait(false);
        return await WaitAsync(taskId, pollInterval, timeout, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Starts a path calculation from <paramref name="source"/>, through the first gateway NetBrain resolves for it, to
    /// <paramref name="destination"/>, waits for it to finish and answers what it found.
    /// </summary>
    /// <param name="source">The source address.</param>
    /// <param name="destination">The destination address.</param>
    /// <param name="pollInterval">How often to ask for the state; 2 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 10 minutes when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the calculation goes on on the server).</param>
    /// <returns>The calculation's task id and overview.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain resolves no gateway for the source.</exception>
    /// <exception cref="NetBrainApiException">The calculation failed or was stopped.</exception>
    /// <exception cref="TimeoutException">The calculation did not finish within <paramref name="timeout"/>.</exception>
    public virtual Task<NetBrainPathCalculation> RunAndWaitAsync(IPAddress source, IPAddress destination, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default) =>
        RunAndWaitAsync(new NetBrainPathRequest { Source = source, Destination = destination }, pollInterval, timeout, cancellationToken);

    /// <summary>Waits for a calculation already started to finish and answers what it found.</summary>
    /// <param name="taskId">The calculation's task id.</param>
    /// <param name="pollInterval">How often to ask for the state; 2 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 10 minutes when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the calculation goes on on the server).</param>
    /// <returns>The calculation's task id and overview.</returns>
    /// <exception cref="NetBrainApiException">The calculation failed or was stopped.</exception>
    /// <exception cref="TimeoutException">The calculation did not finish within <paramref name="timeout"/>.</exception>
    public virtual async Task<NetBrainPathCalculation> WaitAsync(string taskId, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        CheckWait(pollInterval, timeout);
        TimeSpan interval = pollInterval ?? s_defaultPollInterval;
        TimeSpan limit = timeout ?? s_defaultTimeout;
        TimeProvider time = Transport.Time;
        using NetBrainPoll poll = new(interval, limit, time);
        while (true)
        {
            NetBrainPathCalculationStatus status = await GetStatusAsync(taskId, cancellationToken).ConfigureAwait(false);
            NetBrainLog.PathPolled(Transport.Logger, taskId, status.ToString());
            switch (status)
            {
                case NetBrainPathCalculationStatus.Succeeded:
                    return new NetBrainPathCalculation { TaskId = taskId, Overview = await GetOverviewAsync(taskId, cancellationToken).ConfigureAwait(false) };
                case NetBrainPathCalculationStatus.Failed or NetBrainPathCalculationStatus.Canceled:
                    throw new NetBrainApiException(string.Create(CultureInfo.InvariantCulture,
                        $"Path calculation {taskId} ended {status}; its overview may say why (GetOverviewAsync)."));
            }
            await poll.NextAsync(() => string.Create(CultureInfo.InvariantCulture, $"Path calculation {taskId} was still {status} after {limit}."), cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Lists the paths saved in Path Browser (<c>GET /V1/CMDB/PathBrowser/Paths</c>), a page at a time as the caller
    /// reads (stop reading and no further page is asked for).
    /// </summary>
    /// <param name="application">Only the paths of this application; all when <see langword="null"/>.</param>
    /// <param name="allAttributes">Whether every attribute is read; only the application and path names otherwise, as NetBrain answers by default.</param>
    /// <param name="pageSize">How many paths to ask for at a time, from 10 to 100 as NetBrain allows.</param>
    /// <param name="cancellationToken">Cancels the listing.</param>
    /// <returns>The paths.</returns>
    public virtual IAsyncEnumerable<NetBrainSavedPath> EnumerateSavedPathsAsync(string? application = null, bool allAttributes = false, int pageSize = 100, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 10);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
        return SavedPathPagesAsync(string.IsNullOrEmpty(application) ? null : application, allAttributes, pageSize, cancellationToken);
    }

    private static void CheckWait(TimeSpan? pollInterval, TimeSpan? timeout)
    {
        if (pollInterval is { } interval) ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero, nameof(pollInterval));
        if (timeout is { } limit) ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(limit, TimeSpan.Zero, nameof(timeout));
    }

    private async IAsyncEnumerable<NetBrainSavedPath> SavedPathPagesAsync(string? application, bool allAttributes, int pageSize, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        int skip = 0;
        (string?, string?)? previousFirst = null;
        while (true)
        {
            NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/PathBrowser/Paths")
                .Query("application", application)
                .Query("skip", skip)
                .Query("limit", pageSize)
                .Query("fullattr", allAttributes ? 1 : 0);
            IReadOnlyList<NetBrainSavedPath> page = await Transport.SendAsync(request, PathsJsonContext.Default.SavedPathsEnvelope,
                static reply => (IReadOnlyList<NetBrainSavedPath>)(reply.Paths ?? []), cancellationToken).ConfigureAwait(false);
            // A server that ignores skip answers the first page again; one that ignores limit answers everything at once.
            if (page.Count == 0 || previousFirst == (page[0].ApplicationName, page[0].Name)) yield break;
            foreach (NetBrainSavedPath path in page) yield return path;
            if (page.Count != pageSize) yield break;
            previousFirst = (page[0].ApplicationName, page[0].Name);
            skip += page.Count;
        }
    }
}
