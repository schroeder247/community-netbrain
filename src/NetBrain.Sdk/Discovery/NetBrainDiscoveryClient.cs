// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Net;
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

    /// <summary>Gets a handle on the discovery task named <paramref name="task"/>; no call is made until one of its methods is.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <returns>The handle.</returns>
    public virtual NetBrainDiscoveryTaskClient this[string task]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(task);
            return new NetBrainDiscoveryTaskClient(this, task);
        }
    }

    /// <summary>Answers every discovery task.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The tasks.</returns>
    public virtual Task<IReadOnlyList<NetBrainDiscoveryTask>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/Discovery/Tasks"), NetBrainJsonContext.Default.DiscoveryTasksEnvelope,
            static reply => (IReadOnlyList<NetBrainDiscoveryTask>)(reply.Tasks ?? []), cancellationToken);

    /// <summary>Answers the discovery task whose id or name is <paramref name="task"/>, from <see cref="GetAllAsync"/>.</summary>
    /// <param name="task">The task's id or exact name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain lists no task with that id or name.</exception>
    public virtual async Task<NetBrainDiscoveryTask> GetAsync(string task, CancellationToken cancellationToken = default) =>
        await FindAsync(task, cancellationToken).ConfigureAwait(false)
        ?? throw new NetBrainNotFoundException("NetBrain lists no discovery task with the id or name '" + task + "'.");

    /// <summary>
    /// Answers the discovery task whose id or name is <paramref name="task"/>, from <see cref="GetAllAsync"/>, or
    /// <see langword="null"/> when NetBrain lists none.
    /// </summary>
    /// <param name="task">The task's id or exact name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task, or <see langword="null"/>.</returns>
    public virtual async Task<NetBrainDiscoveryTask?> FindAsync(string task, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        IReadOnlyList<NetBrainDiscoveryTask> tasks = await GetAllAsync(cancellationToken).ConfigureAwait(false);
        return tasks.FirstOrDefault(t => string.Equals(t.Id, task, StringComparison.Ordinal))
            ?? tasks.FirstOrDefault(t => string.Equals(t.Name, task, StringComparison.Ordinal));
    }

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
    public virtual Task<IReadOnlyList<string>> GetSeedsAsync(string task, CancellationToken cancellationToken = default)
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
            .Body(new SeedsRequest([.. seeds.Select(seed => SeedWire.From(seed, Transport.Family))]), NetBrainJsonContext.Default.SeedsRequest);
        return Transport.SendAsync(request, cancellationToken);
    }

    /// <summary>Adds seed addresses to a task, to be reached with the network settings NetBrain has.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="managementIps">The devices' management addresses, or (R12.3 and later) subnets such as <c>10.1.4.0/24</c>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task AddSeedsAsync(string task, IReadOnlyList<string> managementIps, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(managementIps);
        if (managementIps.Any(string.IsNullOrWhiteSpace)) throw new ArgumentException("A seed address cannot be empty.", nameof(managementIps));
        return AddSeedsAsync(task, [.. managementIps.Select(static ip => new NetBrainDiscoverySeed { ManagementIp = ip })], cancellationToken);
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
    /// <param name="managementIps">Only these devices' management addresses, or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One result per address.</returns>
    public virtual Task<IReadOnlyList<NetBrainDiscoveryResult>> GetResultsAsync(string task, IReadOnlyList<IPAddress>? managementIps = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/Results").Route("task", task).Query("ips", Texts(managementIps)),
            NetBrainJsonContext.Default.DiscoveryResultsEnvelope, static reply => (IReadOnlyList<NetBrainDiscoveryResult>)(reply.Devices ?? []), cancellationToken);
    }

    /// <summary>Answers the live access log of the task's devices.</summary>
    /// <param name="task">The task's id or name.</param>
    /// <param name="managementIps">Only these devices' management addresses, or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>One log per device.</returns>
    public virtual Task<IReadOnlyList<NetBrainDiscoveryLiveLog>> GetLiveAccessLogAsync(string task, IReadOnlyList<IPAddress>? managementIps = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/LiveAccessLog").Route("task", task).Query("ips", Texts(managementIps)),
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
    /// <param name="pollInterval">How often to ask for the state; 10 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 2 hours when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the run goes on on the server).</param>
    /// <returns>The results.</returns>
    /// <exception cref="NetBrainApiException">The run failed or was stopped.</exception>
    /// <exception cref="TimeoutException">The run did not end within <paramref name="timeout"/>.</exception>
    public virtual async Task<IReadOnlyList<NetBrainDiscoveryResult>> RunAndWaitAsync(string task, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task);
        TimeSpan interval = pollInterval ?? TimeSpan.FromSeconds(10);
        TimeSpan limit = timeout ?? TimeSpan.FromHours(2);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero, nameof(pollInterval));
        TimeProvider time = Transport.Time;
        await StartAsync(task, cancellationToken).ConfigureAwait(false);
        long started = time.GetTimestamp();
        bool seenRunning = false;
        for (int polls = 1; ; polls++)
        {
            // The pause runs while the state is asked for, so polls start an interval apart however long a reply takes.
            Task pause = Task.Delay(interval, time, cancellationToken);
            NetBrainDiscoveryTaskStatus status = await GetStatusAsync(task, cancellationToken).ConfigureAwait(false);
            NetBrainLog.TaskPolled(Transport.Logger, task, status.ToString());
            seenRunning |= status == NetBrainDiscoveryTaskStatus.Running;
            bool settled = seenRunning || polls >= 3;
            switch (status)
            {
                case NetBrainDiscoveryTaskStatus.Succeeded or NetBrainDiscoveryTaskStatus.SucceededWithWarnings when settled:
                    return await GetResultsAsync(task, null, cancellationToken).ConfigureAwait(false);
                case NetBrainDiscoveryTaskStatus.Failed or NetBrainDiscoveryTaskStatus.ManuallyStopped or NetBrainDiscoveryTaskStatus.AutomaticallyStopped when settled:
                    throw new NetBrainApiException(string.Create(CultureInfo.InvariantCulture, $"Discovery task '{task}' ended {status}."));
            }
            if (time.GetElapsedTime(started) >= limit)
                throw new TimeoutException(string.Create(CultureInfo.InvariantCulture, $"Discovery task '{task}' was still {status} after {limit}."));
            await pause.ConfigureAwait(false);
        }
    }

    private static IEnumerable<string>? Texts(IReadOnlyList<IPAddress>? addresses) => addresses?.Select(static a => a.ToString());
}
