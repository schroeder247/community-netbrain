// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Runtime.CompilerServices;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Discovery;

/// <summary>
/// Runs and manages discovery tasks (Discovery Task Management); the same in every release family. A task is named by
/// its id or its name wherever a call takes <c>task</c>.
/// </summary>
public class NetBrainDiscoveryClient
{
    private const string TaskPath = "/V1/CMDB/Discovery/Tasks/{task}";
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainDiscoveryClient()
    {
    }

    internal NetBrainDiscoveryClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers every discovery task.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tasks.</returns>
    public virtual Task<IReadOnlyList<NetBrainDiscoveryTask>> ListAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Discovery/Tasks"), NetBrainJsonContext.Default.DiscoveryTasksEnvelope,
            static reply => (IReadOnlyList<NetBrainDiscoveryTask>)(reply.Tasks ?? []), cancellationToken);

    /// <summary>Creates a scheduled discovery task.</summary>
    /// <param name="task">The task.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The new task's id.</returns>
    public virtual Task<string> CreateAsync(NetBrainDiscoveryTaskDefinition task, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        NetBrainRequest request = NetBrainRequest.Post("/V1/CMDB/Discovery/Tasks")
            .Body(DiscoveryTaskRequest.From(task, null), NetBrainJsonContext.Default.DiscoveryTaskRequest);
        return Transport.SendAsync(request, NetBrainJsonContext.Default.TaskCreatedEnvelope,
            static reply => reply.TaskId ?? throw new InvalidDataException("NetBrain created the task but sent no id."), cancellationToken);
    }

    /// <summary>Changes a scheduled discovery task, named by <see cref="NetBrainDiscoveryTaskDefinition.Name"/>.</summary>
    /// <param name="task">The task as it should be.</param>
    /// <param name="newName">A new name, or <see langword="null"/> to keep it.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task UpdateAsync(NetBrainDiscoveryTaskDefinition task, string? newName = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        NetBrainRequest request = NetBrainRequest.Put("/V1/CMDB/Discovery/Tasks")
            .Body(DiscoveryTaskRequest.From(task, newName), NetBrainJsonContext.Default.DiscoveryTaskRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Deletes a discovery task.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// NetBrain's page gives the address as <c>/V1/CMDB/Discovery/Tasks</c> but its own example deletes
    /// <c>/V1/CMDB/Discovery/Tasks/{name}</c>; this follows the example (docs/upstream-defects.md).
    /// </remarks>
    public virtual Task DeleteAsync(string task, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Delete(TaskPath).Route("task", task), cancellationToken);
    }

    /// <summary>Answers the seed addresses of a task.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The addresses.</returns>
    public virtual Task<IReadOnlyList<string>> ListSeedsAsync(string task, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/Seeds").Route("task", task), NetBrainJsonContext.Default.SeedsEnvelope,
            static reply => (IReadOnlyList<string>)(reply.Ips ?? []), cancellationToken);
    }

    /// <summary>Adds seeds to a task.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="seeds">The seeds.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task AddSeedsAsync(string task, IReadOnlyList<NetBrainDiscoverySeed> seeds, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        ArgumentNullException.ThrowIfNull(seeds);
        if (seeds.Count == 0) throw new ArgumentException("Give at least one seed.", nameof(seeds));
        NetBrainRequest request = NetBrainRequest.Post(TaskPath + "/Seeds").Route("task", task)
            .Body(new SeedsRequest(seeds), NetBrainJsonContext.Default.SeedsRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Removes seed addresses from a task.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="managementIps">The addresses to remove: at least one.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="ArgumentException">
    /// No address was given. NetBrain removes every seed of the task when the list is empty, so that takes
    /// <see cref="RemoveAllSeedsAsync"/> (docs/upstream-defects.md, NB-API-024).
    /// </exception>
    public virtual Task RemoveSeedsAsync(string task, IReadOnlyList<string> managementIps, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        ArgumentNullException.ThrowIfNull(managementIps);
        if (managementIps.Count == 0 || managementIps.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Name at least one seed address: with none, NetBrain removes every seed of the task (RemoveAllSeedsAsync does that on purpose).", nameof(managementIps));
        return Transport.SendAsync(NetBrainRequest.Delete(TaskPath + "/Seeds").Route("task", task).Query("ips", managementIps), cancellationToken);
    }

    /// <summary>Removes every seed address of a task (<c>DELETE /V1/CMDB/Discovery/Tasks/{task}/Seeds</c> without <c>ips</c>).</summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task RemoveAllSeedsAsync(string task, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Delete(TaskPath + "/Seeds").Route("task", task), cancellationToken);
    }

    /// <summary>Answers a task's state.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state.</returns>
    public virtual Task<NetBrainDiscoveryTaskStatus> GetStatusAsync(string task, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/Status").Route("task", task), NetBrainJsonContext.Default.TaskStatusEnvelope,
            static reply => (NetBrainDiscoveryTaskStatus)(reply.TaskStatus ?? -1), cancellationToken);
    }

    /// <summary>Answers what the task's last run found.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="managementIps">Only these addresses, or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One result per address.</returns>
    public virtual Task<IReadOnlyList<NetBrainDiscoveryResult>> GetResultsAsync(string task, IReadOnlyList<string>? managementIps = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/Results").Route("task", task).Query("ips", managementIps),
            NetBrainJsonContext.Default.DiscoveryResultsEnvelope, static reply => (IReadOnlyList<NetBrainDiscoveryResult>)(reply.Devices ?? []), cancellationToken);
    }

    /// <summary>Answers the live access log of the task's devices.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="managementIps">Only these addresses, or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One log per device.</returns>
    public virtual Task<IReadOnlyList<NetBrainDiscoveryLiveLog>> GetLiveAccessLogAsync(string task, IReadOnlyList<string>? managementIps = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/LiveAccessLog").Route("task", task).Query("ips", managementIps),
            NetBrainJsonContext.Default.LiveLogsEnvelope, static reply => (IReadOnlyList<NetBrainDiscoveryLiveLog>)(reply.LiveLogs ?? []), cancellationToken);
    }

    /// <summary>Starts a task now and returns; follow it with <see cref="GetStatusAsync"/> or use <see cref="RunAndWaitAsync"/>.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task StartAsync(string task, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Post(TaskPath + "/Run").Route("task", task), cancellationToken);
    }

    /// <summary>
    /// Starts a task, waits for the run to end and answers its results. A finished state counts only once the task has
    /// been seen running, or from the third poll on, so the previous run's outcome is never taken for this one's.
    /// </summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="polling">How often to ask and how long to wait; every 10 seconds for up to 2 hours when unset.</param>
    /// <param name="cancellationToken">Cancels the wait (the run goes on on the server).</param>
    /// <returns>The results.</returns>
    /// <exception cref="NetBrainApiException">The run failed or was stopped.</exception>
    /// <exception cref="TimeoutException">The run did not end within the polling timeout.</exception>
    public virtual async Task<IReadOnlyList<NetBrainDiscoveryResult>> RunAndWaitAsync(string task, NetBrainPollingOptions? polling = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        await StartAsync(task, cancellationToken).ConfigureAwait(false);
        bool seenRunning = false;
        return await NetBrainPoller.PollAsync(Transport.Time, polling, TimeSpan.FromSeconds(10), TimeSpan.FromHours(2), "Discovery task '" + task + "'",
            async (polls, _, ct) =>
            {
                NetBrainDiscoveryTaskStatus status = await GetStatusAsync(task, ct).ConfigureAwait(false);
                NetBrainLog.TaskPolled(Transport.Logger, task, status.ToString());
                seenRunning |= status == NetBrainDiscoveryTaskStatus.Running;
                bool settled = seenRunning || polls >= 3;
                return status switch
                {
                    NetBrainDiscoveryTaskStatus.Succeeded or NetBrainDiscoveryTaskStatus.SucceededWithWarnings when settled =>
                        NetBrainPoll<IReadOnlyList<NetBrainDiscoveryResult>>.Done(await GetResultsAsync(task, null, ct).ConfigureAwait(false), status.ToString()),
                    NetBrainDiscoveryTaskStatus.Failed or NetBrainDiscoveryTaskStatus.ManuallyStopped or NetBrainDiscoveryTaskStatus.AutomaticallyStopped when settled =>
                        throw new NetBrainApiException(string.Create(CultureInfo.InvariantCulture, $"Discovery task '{task}' ended {status}.")),
                    _ => NetBrainPoll<IReadOnlyList<NetBrainDiscoveryResult>>.Pending(status.ToString()),
                };
            }, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Follows a discovery task across its runs, as long as the enumeration runs: reports the state it finds and each change
    /// of it, each new line of each device's live access log while a run goes on, and, when a run it saw running ends,
    /// what that run found at each address, failures included.
    /// </summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="options">How often to poll; every 10 seconds when unset. <see cref="NetBrainWatchOptions.Since"/> does not apply.</param>
    /// <param name="cancellationToken">Ends the watch (runs go on on the server).</param>
    /// <returns>The updates: <see cref="NetBrainDiscoveryStatusChange"/>, <see cref="NetBrainDiscoveryLogLine"/> and <see cref="NetBrainDiscoveryDeviceOutcome"/>.</returns>
    /// <remarks>
    /// Each device outcome adds one to the <c>netbrain.discovery.devices</c> counter, tagged with the task, its outcome
    /// (<c>succeeded</c> or <c>failed</c>) and the checks that failed. To start a run and follow only it, use
    /// <see cref="RunAndWatchAsync"/>.
    /// </remarks>
    public virtual IAsyncEnumerable<NetBrainDiscoveryUpdate> WatchAsync(string task, NetBrainWatchOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return FollowAsync(task, options, start: false, cancellationToken);
    }

    /// <summary>
    /// Starts a discovery task and follows that run until it ends: its state changes, each new line of each device's live
    /// access log, and what it found at each address. The enumeration ends after the last device outcome.
    /// </summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="options">How often to poll; every 10 seconds when unset.</param>
    /// <param name="cancellationToken">Ends the watch (the run goes on on the server).</param>
    /// <returns>The updates, as <see cref="WatchAsync"/> reports them.</returns>
    /// <remarks>
    /// A finished state counts only once the task has been seen running, or from the third poll on, as in
    /// <see cref="RunAndWaitAsync"/>, so the previous run's outcome is never taken for this one's. A run that fails is
    /// reported, not thrown: its last <see cref="NetBrainDiscoveryStatusChange"/> says how it ended.
    /// </remarks>
    public virtual IAsyncEnumerable<NetBrainDiscoveryUpdate> RunAndWatchAsync(string task, NetBrainWatchOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return FollowAsync(task, options, start: true, cancellationToken);
    }

    private async IAsyncEnumerable<NetBrainDiscoveryUpdate> FollowAsync(string task, NetBrainWatchOptions? options, bool start, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (start) await StartAsync(task, cancellationToken).ConfigureAwait(false);
        TimeProvider time = Transport.Time;
        Dictionary<string, string> logs = new(StringComparer.Ordinal);
        NetBrainDiscoveryTaskStatus? last = null;
        bool running = false;
        await foreach (int poll in NetBrainWatcher.TicksAsync(time, options?.Interval ?? TimeSpan.FromSeconds(10), cancellationToken).ConfigureAwait(false))
        {
            NetBrainDiscoveryTaskStatus status = await GetStatusAsync(task, cancellationToken).ConfigureAwait(false);
            NetBrainLog.TaskPolled(Transport.Logger, task, status.ToString());
            if (status != last) yield return new NetBrainDiscoveryStatusChange(task, time.GetUtcNow(), status);
            last = status;
            bool ended = IsEnded(status) && (running || (start && poll >= 3));
            if (status == NetBrainDiscoveryTaskStatus.Running || ended)
            {
                running |= status == NetBrainDiscoveryTaskStatus.Running;
                // The last read after the run ends picks up the lines written since the poll before.
                foreach (NetBrainDiscoveryLogLine line in NewLines(task, time.GetUtcNow(), await GetLiveAccessLogAsync(task, null, cancellationToken).ConfigureAwait(false), logs, flush: ended))
                    yield return line;
            }
            if (!ended) continue;
            IReadOnlyList<NetBrainDiscoveryResult> results = await GetResultsAsync(task, null, cancellationToken).ConfigureAwait(false);
            DateTimeOffset now = time.GetUtcNow();
            foreach (NetBrainDiscoveryResult result in results)
            {
                NetBrainDiscoveryChecks failures = result.Failures;
                NetBrainTelemetry.DiscoveredDevices.Add(1, new KeyValuePair<string, object?>("netbrain.discovery.task", task),
                    new KeyValuePair<string, object?>("netbrain.discovery.outcome", failures == NetBrainDiscoveryChecks.None ? "succeeded" : "failed"),
                    new KeyValuePair<string, object?>("netbrain.discovery.failed_checks", failures == NetBrainDiscoveryChecks.None ? null : failures.ToString()));
                yield return new NetBrainDiscoveryDeviceOutcome(task, now, result);
            }
            if (start) yield break;
            running = false;
            logs.Clear();
        }
    }

    private static bool IsEnded(NetBrainDiscoveryTaskStatus status) => status is NetBrainDiscoveryTaskStatus.Succeeded or NetBrainDiscoveryTaskStatus.SucceededWithWarnings
        or NetBrainDiscoveryTaskStatus.Failed or NetBrainDiscoveryTaskStatus.ManuallyStopped or NetBrainDiscoveryTaskStatus.AutomaticallyStopped;

    /// <summary>
    /// The lines each device's log gained since <paramref name="known"/>, which this updates; a log that no longer starts
    /// with what was known is read whole. A line still being written waits for the next poll, unless <paramref name="flush"/>.
    /// </summary>
    internal static IEnumerable<NetBrainDiscoveryLogLine> NewLines(string task, DateTimeOffset time, IReadOnlyList<NetBrainDiscoveryLiveLog> logs, Dictionary<string, string> known, bool flush)
    {
        List<NetBrainDiscoveryLogLine> lines = [];
        foreach (NetBrainDiscoveryLiveLog log in logs)
        {
            string text = log.Log ?? string.Empty;
            string before = known.GetValueOrDefault(log.ManagementIp, string.Empty);
            if (text.Length == before.Length && string.Equals(text, before, StringComparison.Ordinal)) continue;
            string fresh = text.StartsWith(before, StringComparison.Ordinal) ? text[before.Length..] : text;
            int end = flush ? fresh.Length : fresh.AsSpan().LastIndexOf('\n') + 1;
            if (end <= 0) continue;
            known[log.ManagementIp] = text[..(text.Length - fresh.Length + end)];
            foreach (string line in fresh[..end].Split('\n'))
            {
                string trimmed = line.TrimEnd('\r');
                if (trimmed.Length > 0) lines.Add(new NetBrainDiscoveryLogLine(task, time, log.ManagementIp, trimmed));
            }
        }
        return lines;
    }
}
