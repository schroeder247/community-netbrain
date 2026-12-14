// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Plugins;

/// <summary>
/// Manages private plugins (R13): plugins read, created and updated with their source files, run once with their state
/// and log, and scheduled plugin tasks read, created and updated. Built-in plugins cannot be changed this way.
/// </summary>
public class NetBrainPluginsClient
{
    private const string Plugin = "/V1/CMDB/Plugin";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainPluginsClient()
    {
    }

    internal NetBrainPluginsClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Gets a handle on the private plugin at <paramref name="path"/>; no call is made until one of its methods is.</summary>
    /// <param name="path">The plugin's full path, <c>?domainId=</c> suffix included, as NetBrain answers it in <see cref="NetBrainPlugin.Path"/>.</param>
    /// <returns>The handle.</returns>
    public virtual NetBrainPluginClient this[string path]
    {
        get
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);
            return new NetBrainPluginClient(this, path);
        }
    }

    /// <summary>Answers a private plugin by its id (<c>GET /V1/CMDB/Plugin?id=</c>).</summary>
    /// <param name="id">The plugin's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The plugin, with its full path.</returns>
    /// <exception cref="NetBrainApiException">NetBrain has no such plugin (791006, <see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainPlugin> GetPluginAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return PluginAsync(NetBrainRequest.Get(Plugin).Query("id", id), cancellationToken);
    }

    /// <summary>Answers a private plugin by its id, or <see langword="null"/> when NetBrain says it has none (791006).</summary>
    /// <param name="id">The plugin's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The plugin, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainPlugin?> FindPluginAsync(string id, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetPluginAsync(id, cancellationToken));

    /// <summary>Answers a private plugin by its full path, <c>?domainId=</c> suffix included, as NetBrain answers it (<c>GET /V1/CMDB/Plugin?path=</c>).</summary>
    /// <param name="path">The plugin's full path.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The plugin.</returns>
    /// <exception cref="NetBrainApiException">NetBrain has no plugin at that path (791006, <see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainPlugin> GetPluginByPathAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return PluginAsync(NetBrainRequest.Get(Plugin).Query("path", path), cancellationToken);
    }

    /// <summary>Answers a private plugin by its full path, or <see langword="null"/> when NetBrain says it has none there (791006).</summary>
    /// <param name="path">The plugin's full path.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The plugin, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainPlugin?> FindPluginByPathAsync(string path, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetPluginByPathAsync(path, cancellationToken));

    /// <summary>Creates a private plugin, or updates the one with the definition's id (<c>POST /V1/CMDB/Plugin</c>).</summary>
    /// <param name="plugin">The id, name, folder and files.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The plugin, with its full path for runs and schedules.</returns>
    public virtual Task<NetBrainPlugin> SetPluginAsync(NetBrainPluginDefinition plugin, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        ArgumentException.ThrowIfNullOrWhiteSpace(plugin.Id, nameof(plugin));
        ArgumentException.ThrowIfNullOrWhiteSpace(plugin.Name, nameof(plugin));
        if (string.IsNullOrWhiteSpace(plugin.ParentId) && string.IsNullOrWhiteSpace(plugin.ParentPath)) throw new ArgumentException("Name the plugin's folder by ParentId or ParentPath.", nameof(plugin));
        if (plugin.Files.Count == 0) throw new ArgumentException("A plugin needs at least one source file.", nameof(plugin));
        if (plugin.Files.Any(static f => f is null || string.IsNullOrWhiteSpace(f.Name))) throw new ArgumentException("Every source file needs a name.", nameof(plugin));
        PluginRequest body = new(plugin.ParentId, plugin.ParentPath, new PluginInfoWire
        {
            Id = plugin.Id,
            Name = plugin.Name,
            Description = plugin.Description is null ? null : new PluginDescriptionWire { Content = plugin.Description },
            Input = plugin.InputEnabled is null && plugin.InputSample is null ? null : new PluginInputWire { Enabled = plugin.InputEnabled, Sample = plugin.InputSample },
            Files = [.. plugin.Files],
        });
        return PluginAsync(NetBrainRequest.Post(Plugin).Body(body, PluginsJsonContext.Default.PluginRequest), cancellationToken);
    }

    /// <summary>Runs a plugin once, as Debug Run does (<c>POST /V1/CMDB/Plugin/Run</c>); the call only submits the run.</summary>
    /// <param name="path">The plugin's full path, as NetBrain answers it.</param>
    /// <param name="input">The text its <c>run(input)</c> gets, if any.</param>
    /// <param name="executionId">An id to give the run; NetBrain makes one when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The run's id, for <see cref="GetRunStatusAsync"/> and <see cref="GetRunLogAsync"/>.</returns>
    public virtual Task<string> RunAsync(string path, string? input = null, string? executionId = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return Transport.SendAsync(NetBrainRequest.Post(Plugin + "/Run").Body(new PluginRunRequest(path, input, executionId), PluginsJsonContext.Default.PluginRunRequest),
            PluginsJsonContext.Default.PluginRunEnvelope, static reply => reply.ExecutionId ?? throw new InvalidDataException("NetBrain submitted the run but answered no execution id."), cancellationToken);
    }

    /// <summary>Answers a run's state (<c>GET /V1/CMDB/Plugin/Status/{executionId}</c>); an unknown id, like a run not started yet, answers <see cref="NetBrainPluginRunStatus.NoJob"/>.</summary>
    /// <param name="executionId">The run's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state.</returns>
    public virtual Task<NetBrainPluginRunStatus> GetRunStatusAsync(string executionId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executionId);
        return Transport.SendAsync(NetBrainRequest.Get(Plugin + "/Status/{executionId}").Route("executionId", executionId), PluginsJsonContext.Default.PluginRunEnvelope,
            static reply => (NetBrainPluginRunStatus)(reply.Status ?? -1), cancellationToken);
    }

    /// <summary>Answers a run's whole log, oldest first (<c>GET /V1/CMDB/Plugin/Log/{executionId}</c>); empty before it starts or for an unknown id.</summary>
    /// <param name="executionId">The run's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The log entries.</returns>
    public virtual Task<IReadOnlyList<NetBrainPluginLogEntry>> GetRunLogAsync(string executionId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executionId);
        return Transport.SendAsync(NetBrainRequest.Get(Plugin + "/Log/{executionId}").Route("executionId", executionId), PluginsJsonContext.Default.PluginLogEnvelope,
            static reply => (IReadOnlyList<NetBrainPluginLogEntry>)(reply.Logs ?? []), cancellationToken);
    }

    /// <summary>Runs a plugin once and waits for the run to finish.</summary>
    /// <param name="path">The plugin's full path.</param>
    /// <param name="input">The text its <c>run(input)</c> gets, if any.</param>
    /// <param name="pollInterval">How often to ask; 3 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all, which also bounds an unknown path's wait; 10 minutes when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the run goes on on the server).</param>
    /// <returns>The run's id and how it finished.</returns>
    /// <exception cref="TimeoutException">The run had not finished after <paramref name="timeout"/>.</exception>
    public virtual async Task<(string ExecutionId, NetBrainPluginRunStatus Status)> RunAndWaitAsync(string path, string? input = null, TimeSpan? pollInterval = null, TimeSpan? timeout = null,
        CancellationToken cancellationToken = default)
    {
        TimeSpan interval = pollInterval ?? TimeSpan.FromSeconds(3);
        TimeSpan limit = timeout ?? TimeSpan.FromMinutes(10);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero, nameof(pollInterval));
        string executionId = await RunAsync(path, input, null, cancellationToken).ConfigureAwait(false);
        TimeProvider time = Transport.Time;
        long started = time.GetTimestamp();
        while (true)
        {
            // The pause runs while the state is asked for, so polls start an interval apart however long a reply takes.
            Task pause = Task.Delay(interval, time, cancellationToken);
            NetBrainPluginRunStatus status = await GetRunStatusAsync(executionId, cancellationToken).ConfigureAwait(false);
            NetBrainLog.PluginRunPolled(Transport.Logger, executionId, status.ToString());
            if (status >= NetBrainPluginRunStatus.CompletedNormally) return (executionId, status);
            if (time.GetElapsedTime(started) >= limit)
                throw new TimeoutException(string.Create(CultureInfo.InvariantCulture, $"Plugin run '{executionId}' was still {status} after {limit}."));
            await pause.ConfigureAwait(false);
        }
    }

    /// <summary>Answers a scheduled plugin task (<c>GET /V1/CMDB/SchedulePlugin?id=</c>).</summary>
    /// <param name="id">The task's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task, with its last run's id.</returns>
    /// <exception cref="NetBrainApiException">NetBrain has no such task (791006, <see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainSchedulePluginTask> GetScheduleTaskAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return ScheduleAsync(NetBrainRequest.Get("/V1/CMDB/SchedulePlugin").Query("id", id), cancellationToken);
    }

    /// <summary>Answers a scheduled plugin task, or <see langword="null"/> when NetBrain says it has none (791006).</summary>
    /// <param name="id">The task's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainSchedulePluginTask?> FindScheduleTaskAsync(string id, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetScheduleTaskAsync(id, cancellationToken));

    /// <summary>Creates a scheduled plugin task, or updates the one with its id (<c>POST /V1/CMDB/SchedulePlugin</c>).</summary>
    /// <param name="task">The task: an id (a new GUID to create), name, schedule and plugins.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task as NetBrain saved it; check its frequency, which NetBrain may have read differently.</returns>
    /// <remarks>NetBrain may save the task even when it refuses the call with 791001; send your own id, so it can be found.</remarks>
    public virtual Task<NetBrainSchedulePluginTask> SetScheduleTaskAsync(NetBrainSchedulePluginTask task, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        // NetBrain may save a task whose call it refuses: only an id the caller chose can find it again.
        ArgumentException.ThrowIfNullOrWhiteSpace(task.Id, nameof(task));
        ArgumentException.ThrowIfNullOrWhiteSpace(task.Name, nameof(task));
        if (task.Schedule?.Frequency is null || task.Schedule.StartDate is null || task.Schedule.TimeZone is null || task.Schedule.Start is null)
            throw new ArgumentException("A scheduled plugin task needs a schedule built with NetBrainPluginSchedule.Starting.", nameof(task));
        if (task.PluginGroup is not { Plugins.Count: > 0 }) throw new ArgumentException("A scheduled plugin task needs at least one plugin.", nameof(task));
        if (task.PluginGroup.Plugins.Any(static p => p is null || string.IsNullOrWhiteSpace(p.Path))) throw new ArgumentException("Every plugin of a scheduled task needs its path.", nameof(task));
        NetBrainSchedulePluginTask body = task with { Enabled = task.Enabled ?? true, LastExecId = null, Extra = null };
        return ScheduleAsync(NetBrainRequest.Post("/V1/CMDB/SchedulePlugin").Body(body, PluginsJsonContext.Default.NetBrainSchedulePluginTask), cancellationToken);
    }

    private Task<NetBrainPlugin> PluginAsync(NetBrainRequest request, CancellationToken cancellationToken) =>
        Transport.SendAsync(request, PluginsJsonContext.Default.PluginEnvelope, static reply => (reply.Plugin ?? new PluginInfoWire()).ToPlugin(), cancellationToken);

    private Task<NetBrainSchedulePluginTask> ScheduleAsync(NetBrainRequest request, CancellationToken cancellationToken) =>
        Transport.SendAsync(request, PluginsJsonContext.Default.SchedulePluginEnvelope, static reply => reply.SchedulePlugin ?? new NetBrainSchedulePluginTask(), cancellationToken);
}
