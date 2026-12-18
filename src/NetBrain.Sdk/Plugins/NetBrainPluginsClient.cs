// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Runtime.CompilerServices;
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

    /// <summary>Answers a private plugin by its id (<c>GET /V1/CMDB/Plugin?id=</c>).</summary>
    /// <param name="id">The plugin's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The plugin, with its full path.</returns>
    public virtual Task<NetBrainPlugin> GetPluginAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return PluginAsync(NetBrainRequest.Get(Plugin).Query("id", id), cancellationToken);
    }

    /// <summary>Answers a private plugin by its full path, <c>?domainId=</c> suffix included, as NetBrain answers it (<c>GET /V1/CMDB/Plugin?path=</c>).</summary>
    /// <param name="path">The plugin's full path.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The plugin.</returns>
    public virtual Task<NetBrainPlugin> GetPluginByPathAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return PluginAsync(NetBrainRequest.Get(Plugin).Query("path", path), cancellationToken);
    }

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

    /// <summary>
    /// Follows a plugin run's log: reports each entry as NetBrain writes it, oldest first, and ends once the run has
    /// finished and its last entries are reported.
    /// </summary>
    /// <param name="executionId">The run's execution id, as <see cref="RunAsync"/> answered it.</param>
    /// <param name="options">How often to poll; every 3 seconds when unset. <see cref="NetBrainWatchOptions.Since"/> does not apply: the whole log is reported.</param>
    /// <param name="cancellationToken">Ends the watch (the run goes on on the server).</param>
    /// <returns>The log entries.</returns>
    /// <remarks>Each entry adds one to the <c>netbrain.plugin.log_entries</c> counter, tagged with its level.</remarks>
    public virtual async IAsyncEnumerable<NetBrainPluginLogEntry> WatchRunLogAsync(string executionId, NetBrainWatchOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executionId);
        int reported = 0;
        await foreach (int _ in NetBrainWatcher.TicksAsync(Transport.Time, options?.Interval ?? TimeSpan.FromSeconds(3), cancellationToken).ConfigureAwait(false))
        {
            // The state is read before the log, so a run seen finished has written everything the log read after it holds.
            NetBrainPluginRunStatus status = await GetRunStatusAsync(executionId, cancellationToken).ConfigureAwait(false);
            NetBrainLog.PluginRunPolled(Transport.Logger, executionId, status.ToString());
            IReadOnlyList<NetBrainPluginLogEntry> log = await GetRunLogAsync(executionId, cancellationToken).ConfigureAwait(false);
            for (; reported < log.Count; reported++)
            {
                NetBrainTelemetry.PluginLogEntries.Add(1, new KeyValuePair<string, object?>("netbrain.plugin.log_level", log[reported].Level?.ToString()));
                yield return log[reported];
            }
            if (status >= NetBrainPluginRunStatus.CompletedNormally) yield break;
        }
    }

    /// <summary>Runs a plugin once and waits for the run to finish.</summary>
    /// <param name="path">The plugin's full path.</param>
    /// <param name="input">The text its <c>run(input)</c> gets, if any.</param>
    /// <param name="polling">How often to ask and how long to wait; every 3 seconds for up to 10 minutes when unset.</param>
    /// <param name="cancellationToken">Cancels the wait (the run goes on on the server).</param>
    /// <returns>The run's id and how it finished.</returns>
    /// <exception cref="TimeoutException">The run had not finished after the polling timeout.</exception>
    public virtual async Task<NetBrainPluginRun> RunAndWaitAsync(string path, string? input = null, NetBrainPollingOptions? polling = null, CancellationToken cancellationToken = default)
    {
        string executionId = await RunAsync(path, input, null, cancellationToken).ConfigureAwait(false);
        return await WaitAsync(executionId, polling, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Waits for a plugin run this or another process started to finish.</summary>
    /// <param name="executionId">The run's execution id, as <see cref="RunAsync"/> answered it.</param>
    /// <param name="polling">How often to ask and how long to wait; every 3 seconds for up to 10 minutes when unset.</param>
    /// <param name="cancellationToken">Cancels the wait (the run goes on on the server).</param>
    /// <returns>The run's id and how it finished.</returns>
    /// <exception cref="TimeoutException">The run had not finished after the polling timeout.</exception>
    public virtual Task<NetBrainPluginRun> WaitAsync(string executionId, NetBrainPollingOptions? polling = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executionId);
        return NetBrainPoller.PollAsync(Transport.Time, polling, TimeSpan.FromSeconds(3), TimeSpan.FromMinutes(10), "Plugin run '" + executionId + "'",
            async (_, _, ct) =>
            {
                NetBrainPluginRunStatus status = await GetRunStatusAsync(executionId, ct).ConfigureAwait(false);
                NetBrainLog.PluginRunPolled(Transport.Logger, executionId, status.ToString());
                return status >= NetBrainPluginRunStatus.CompletedNormally
                    ? NetBrainPoll<NetBrainPluginRun>.Done(new NetBrainPluginRun(executionId, status), status.ToString())
                    : NetBrainPoll<NetBrainPluginRun>.Pending(status.ToString());
            }, cancellationToken);
    }

    /// <summary>Answers a scheduled plugin task (<c>GET /V1/CMDB/SchedulePlugin?id=</c>).</summary>
    /// <param name="id">The task's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task, with its last run's id.</returns>
    public virtual Task<NetBrainSchedulePluginTask> GetScheduleTaskAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return ScheduleAsync(NetBrainRequest.Get("/V1/CMDB/SchedulePlugin").Query("id", id), cancellationToken);
    }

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
        NetBrainSchedulePluginTask body = task with { Enabled = task.Enabled ?? true, LastExecId = null, Extra = null };
        return ScheduleAsync(NetBrainRequest.Post("/V1/CMDB/SchedulePlugin").Body(body, PluginsJsonContext.Default.NetBrainSchedulePluginTask), cancellationToken);
    }

    private Task<NetBrainPlugin> PluginAsync(NetBrainRequest request, CancellationToken cancellationToken) =>
        Transport.SendAsync(request, PluginsJsonContext.Default.PluginEnvelope, static reply => (reply.Plugin ?? new PluginInfoWire()).ToPlugin(), cancellationToken);

    private Task<NetBrainSchedulePluginTask> ScheduleAsync(NetBrainRequest request, CancellationToken cancellationToken) =>
        Transport.SendAsync(request, PluginsJsonContext.Default.SchedulePluginEnvelope, static reply => reply.SchedulePlugin ?? new NetBrainSchedulePluginTask(), cancellationToken);
}
