// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Runtime.CompilerServices;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Benchmark;

/// <summary>
/// Runs and manages benchmark tasks (Benchmark Task Management) in their R10.1-and-later form; a task is named by its
/// name. <see cref="NetBrainV8BenchmarkClient"/> overrides what 8.x does differently,
/// <see cref="NetBrainR11BenchmarkClient"/> adds the run results (R10.0a and later) and
/// <see cref="NetBrainR13BenchmarkClient"/> the R13 fields. NetBrain has no call that lists or reads a task's definition.
/// </summary>
public class NetBrainBenchmarkClient
{
    private const string TasksPath = "/V1/CMDB/Benchmark/Tasks";
    private const string TaskPath = TasksPath + "/{taskname}";
    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainBenchmarkClient()
    {
    }

    internal NetBrainBenchmarkClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Creates a benchmark task (<c>POST /V1/CMDB/Benchmark/Tasks</c>).</summary>
    /// <param name="task">The task; <see cref="NetBrainBenchmarkTaskDefinition.Schedule"/> and <see cref="NetBrainBenchmarkTaskDefinition.Scope"/> are required.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="NetBrainApiException">Its <see cref="NetBrainApiException.Kind"/> is <see cref="NetBrainApiErrorKind.NotSupported"/>: The task sets an R13 field and the server's family is older.</exception>
    public virtual Task CreateAsync(NetBrainBenchmarkTaskDefinition task, CancellationToken cancellationToken = default)
    {
        RefuseR13Fields(task);
        return SendCreateAsync(task, withR13Fields: false, cancellationToken);
    }

    /// <summary>
    /// Changes a benchmark task, named by <see cref="NetBrainBenchmarkTaskDefinition.Name"/> (<c>PUT /V1/CMDB/Benchmark/Tasks</c>):
    /// what <paramref name="task"/> sets changes, the rest is kept.
    /// </summary>
    /// <param name="task">What to change.</param>
    /// <param name="newName">A new name, or <see langword="null"/> to keep it.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="NetBrainApiException">Its <see cref="NetBrainApiException.Kind"/> is <see cref="NetBrainApiErrorKind.NotSupported"/>: The task sets an R13 field and the server's family is older.</exception>
    public virtual Task UpdateAsync(NetBrainBenchmarkTaskDefinition task, string? newName = null, CancellationToken cancellationToken = default)
    {
        RefuseR13Fields(task);
        return SendUpdateAsync(task, newName, withR13Fields: false, cancellationToken);
    }

    /// <summary>Deletes a benchmark task's definition; a run in progress goes on (<c>DELETE /V1/CMDB/Benchmark/Tasks/{task_name}</c>).</summary>
    /// <param name="task">The task's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task DeleteAsync(string task, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Delete(TasksPath + "/{task_name}").Route("task_name", task), cancellationToken);
    }

    /// <summary>
    /// Starts a task now and returns (<c>POST /V1/CMDB/Benchmark/Tasks/{taskname}/Run</c>); follow it with
    /// <see cref="GetStatusAsync"/> or use <see cref="RunAndWaitAsync"/>.
    /// </summary>
    /// <param name="task">The task's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <exception cref="NetBrainApiException">The task is already running (794005), or does not exist.</exception>
    public virtual Task StartAsync(string task, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Post(TaskPath + "/Run").Route("taskname", task), cancellationToken);
    }

    /// <summary>Answers a task's state (<c>GET /V1/CMDB/Benchmark/Tasks/{taskname}/Status</c>).</summary>
    /// <param name="task">The task's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state.</returns>
    public virtual Task<NetBrainBenchmarkTaskStatus> GetStatusAsync(string task, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/Status").Route("taskname", task), NetBrainJsonContext.Default.TaskStatusEnvelope,
            static reply => (NetBrainBenchmarkTaskStatus)(reply.TaskStatus ?? -1), cancellationToken);
    }

    /// <summary>Answers a task's runs, scheduled and on demand (<c>GET /V1/CMDB/Benchmark/Tasks/{taskname}/Runs</c>).</summary>
    /// <param name="task">The task's name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The runs, as NetBrain orders them.</returns>
    public virtual Task<IReadOnlyList<NetBrainBenchmarkRun>> ListRunsAsync(string task, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/Runs").Route("taskname", task), DeviceDataJsonContext.Default.BenchmarkRunsEnvelope,
            static reply => (IReadOnlyList<NetBrainBenchmarkRun>)[.. (reply.Runs ?? []).Select(r => r.ToRun())], cancellationToken);
    }

    /// <summary>
    /// Follows a benchmark task's runs, scheduled and on demand, as long as the enumeration runs: reports each run that
    /// appears and each change of a run's state, so a run is typically reported when it starts and again when it ends.
    /// </summary>
    /// <param name="task">The task's name.</param>
    /// <param name="options">
    /// How often to poll (every 30 seconds by default); with <see cref="NetBrainWatchOptions.Since"/>, the first poll also
    /// reports the runs that started since then.
    /// </param>
    /// <param name="cancellationToken">Ends the watch (runs go on on the server).</param>
    /// <returns>The new and changed runs.</returns>
    /// <remarks>
    /// Each reported run that has finished adds one to the <c>netbrain.benchmark.runs</c> counter, tagged with the task
    /// and its status. A run that ended <see cref="NetBrainBenchmarkTaskStatus.Failed"/> is reported, not thrown.
    /// </remarks>
    public virtual async IAsyncEnumerable<NetBrainBenchmarkRun> WatchAsync(string task, NetBrainWatchOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        Dictionary<string, (NetBrainBenchmarkTaskStatus, bool, DateTimeOffset?)> seen = new(StringComparer.Ordinal);
        DateTimeOffset? since = options?.Since;
        bool first = true;
        await foreach (int _ in NetBrainWatcher.TicksAsync(Transport.Time, options?.Interval ?? TimeSpan.FromSeconds(30), cancellationToken).ConfigureAwait(false))
        {
            IReadOnlyList<NetBrainBenchmarkRun> runs = await ListRunsAsync(task, cancellationToken).ConfigureAwait(false);
            List<NetBrainBenchmarkRun> report = [];
            foreach (NetBrainBenchmarkRun run in runs)
            {
                (NetBrainBenchmarkTaskStatus, bool, DateTimeOffset?) state = (run.Status, run.IsFinished, run.EndTime);
                if (seen.TryGetValue(run.RunId, out var before) && before == state) continue;
                seen[run.RunId] = state;
                if (!first || (since is { } from && (run.StartTime is null || run.StartTime >= from))) report.Add(run);
            }
            first = false;
            foreach (NetBrainBenchmarkRun run in report.OrderBy(static r => r.StartTime))
            {
                if (run.IsFinished)
                    NetBrainTelemetry.BenchmarkRuns.Add(1, new KeyValuePair<string, object?>("netbrain.benchmark.task", task),
                        new KeyValuePair<string, object?>("netbrain.benchmark.status", run.Status.ToString()));
                yield return run;
            }
        }
    }

    /// <summary>
    /// Starts a task, waits for the run to end and answers it. The runs listed before the start are noted, and a finished
    /// state counts only once a run not among them has finished (or, where NetBrain lists no new run, once the task was seen
    /// running or from the third poll on), so the previous run's outcome is never taken for this one's.
    /// </summary>
    /// <param name="task">The task's name.</param>
    /// <param name="polling">How often to ask and how long to wait; every 10 seconds for up to 4 hours when unset.</param>
    /// <param name="cancellationToken">Cancels the wait (the run goes on on the server).</param>
    /// <returns>The run; its <see cref="NetBrainBenchmarkRun.RunId"/> names it to the result calls.</returns>
    /// <exception cref="NetBrainApiException">The run failed or was stopped.</exception>
    /// <exception cref="TimeoutException">The run did not end within the polling timeout.</exception>
    public virtual async Task<NetBrainBenchmarkRun> RunAndWaitAsync(string task, NetBrainPollingOptions? polling = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        HashSet<string> earlier = new(StringComparer.Ordinal);
        try
        {
            foreach (NetBrainBenchmarkRun run in await ListRunsAsync(task, cancellationToken).ConfigureAwait(false)) earlier.Add(run.RunId);
        }
        catch (NetBrainApiException refusal) when (refusal.Kind == NetBrainApiErrorKind.NotFound)
        {
            // A task that has never run may have no history to answer; the start says whether the task exists.
        }
        await StartAsync(task, cancellationToken).ConfigureAwait(false);
        bool seenRunning = false;
        return await NetBrainPoller.PollAsync(Transport.Time, polling, TimeSpan.FromSeconds(10), TimeSpan.FromHours(4), "Benchmark task '" + task + "'",
            async (polls, _, ct) =>
            {
                NetBrainBenchmarkTaskStatus status = await GetStatusAsync(task, ct).ConfigureAwait(false);
                NetBrainLog.BenchmarkPolled(Transport.Logger, task, status.ToString());
                seenRunning |= status == NetBrainBenchmarkTaskStatus.Running;
                if (Ended(status))
                {
                    IReadOnlyList<NetBrainBenchmarkRun> runs = await ListRunsAsync(task, ct).ConfigureAwait(false);
                    NetBrainBenchmarkRun? run = runs.LastOrDefault(r => !earlier.Contains(r.RunId));
                    if (run is { IsFinished: true } || (run is null && (seenRunning || polls >= 3)))
                        return NetBrainPoll<NetBrainBenchmarkRun>.Done(Outcome(task, run ?? new NetBrainBenchmarkRun { Status = status, IsFinished = true }, status), status.ToString());
                }
                return NetBrainPoll<NetBrainBenchmarkRun>.Pending(status.ToString());
            }, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends Add Benchmark Task, with the R13 fields when <paramref name="withR13Fields"/>.</summary>
    private protected Task SendCreateAsync(NetBrainBenchmarkTaskDefinition task, bool withR13Fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(task);
        ArgumentException.ThrowIfNullOrWhiteSpace(task.Name, nameof(task));
        if (task.Schedule is null || task.Scope is null) throw new ArgumentException("A new benchmark task needs its Schedule and its Scope.", nameof(task));
        NetBrainRequest request = NetBrainRequest.Post(TasksPath)
            .Body(BenchmarkTaskRequest.From(task, null, withR13Fields), DeviceDataJsonContext.Default.BenchmarkTaskRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Sends Update Benchmark Task, with the R13 fields when <paramref name="withR13Fields"/>.</summary>
    private protected Task SendUpdateAsync(NetBrainBenchmarkTaskDefinition task, string? newName, bool withR13Fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(task);
        ArgumentException.ThrowIfNullOrWhiteSpace(task.Name, nameof(task));
        NetBrainRequest request = NetBrainRequest.Put(TasksPath)
            .Body(BenchmarkTaskRequest.From(task, string.IsNullOrWhiteSpace(newName) ? null : newName, withR13Fields), DeviceDataJsonContext.Default.BenchmarkTaskRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    private static void RefuseR13Fields(NetBrainBenchmarkTaskDefinition task)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (task.RetrieveData is not null || task.PluginStages is not null)
            throw new NetBrainApiException(NetBrainApiErrorKind.NotSupported, "NetBrain takes a benchmark task's RetrieveData and PluginStages from R13 on; this server's family does not.");
    }

    private static bool Ended(NetBrainBenchmarkTaskStatus status) => status is NetBrainBenchmarkTaskStatus.Succeeded or NetBrainBenchmarkTaskStatus.SucceededWithWarnings
        or NetBrainBenchmarkTaskStatus.Failed or NetBrainBenchmarkTaskStatus.ManuallyStopped or NetBrainBenchmarkTaskStatus.AutomaticallyStopped;

    private NetBrainBenchmarkRun Outcome(string task, NetBrainBenchmarkRun run, NetBrainBenchmarkTaskStatus taskStatus)
    {
        // The run's own state where NetBrain gave it one; the task's where it did not.
        NetBrainBenchmarkTaskStatus status = Ended(run.Status) ? run.Status : taskStatus;
        NetBrainLog.BenchmarkRunEnded(Transport.Logger, task, run.RunId, status.ToString());
        return status is NetBrainBenchmarkTaskStatus.Succeeded or NetBrainBenchmarkTaskStatus.SucceededWithWarnings
            ? run with { Status = status }
            : throw new NetBrainApiException(string.Create(CultureInfo.InvariantCulture, $"Benchmark task '{task}' ended {status} (run '{run.RunId}')."));
    }
}
