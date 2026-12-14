// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.ChangeManagement;

/// <summary>
/// The Change Management calls of the R12 family: the core's, with Change Management tasks created from a runbook
/// template, run on demand, followed and deleted. NetBrain documents these from R12.3, so a server of R12 or R12.1
/// answers them with a refusal.
/// </summary>
public class NetBrainR12ChangeManagementClient : NetBrainChangeManagementClient
{
    private const string TaskPath = "/V3/CM";

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR12ChangeManagementClient()
    {
    }

    internal NetBrainR12ChangeManagementClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <summary>Creates a Change Management task (<c>POST /V3/CM</c>).</summary>
    /// <param name="task">The task.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The new runbook's id and URL.</returns>
    /// <remarks>
    /// Each node's change and rollback scripts are sent as one string each, as the examples send them; the table types
    /// them as arrays (docs/upstream-defects.md, NB-API-073).
    /// </remarks>
    public virtual Task<NetBrainChangeTaskCreated> CreateTaskAsync(NetBrainChangeTaskDefinition task, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        ArgumentException.ThrowIfNullOrWhiteSpace(task.Name, nameof(task));
        if (task.ChangeNodes.Count == 0) throw new ArgumentException("A Change Management task needs at least one Define Change node.", nameof(task));
        if (task.ChangeNodes.Any(static n => n is null || n.Devices.Count == 0)) throw new ArgumentException("Every Define Change node needs its devices; NetBrain refuses a node without any.", nameof(task));
        ChangeTaskRequest body = new(task.Name, task.RunbookTemplate, task.MapPath, task.CreateIncident,
            [.. task.ChangeNodes.Select(static n => new ChangeNodeRequest(n.NodeName, n.Configlet, n.ConfigletTemplate, n.Rollback, n.RollbackTemplate, n.Devices))],
            task.SingleVariables is null && task.TableVariables is null ? null : new(task.SingleVariables, task.TableVariables));
        return Transport.SendAsync(NetBrainRequest.Post(TaskPath).Body(body, ChangeManagementJsonContext.Default.ChangeTaskRequest), ChangeManagementJsonContext.Default.ChangeTaskCreatedEnvelope,
            static reply => new NetBrainChangeTaskCreated(reply.RunbookId ?? string.Empty, Url(reply.RunbookUrl)), cancellationToken);
    }

    /// <summary>Runs a Change Management task now (<c>POST /V3/CM/Execute</c>).</summary>
    /// <param name="runbookId">The task's runbook id.</param>
    /// <param name="timeToLive">How long the execution may take, in whole minutes, more than one; a day when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The execution's id.</returns>
    public virtual Task<string> ExecuteAsync(string runbookId, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(runbookId);
        int? minutes = timeToLive is { } ttl ? (int)Math.Ceiling(ttl.TotalMinutes) : null;
        if (minutes is <= 1) throw new ArgumentOutOfRangeException(nameof(timeToLive), timeToLive, "NetBrain takes a time to live of more than one minute.");
        ExecuteChangeRequest body = new(runbookId, minutes);
        return Transport.SendAsync(NetBrainRequest.Post(TaskPath + "/Execute").Body(body, ChangeManagementJsonContext.Default.ExecuteChangeRequest), ChangeManagementJsonContext.Default.ExecuteChangeEnvelope,
            static reply => reply.TaskId ?? throw new InvalidDataException("NetBrain ran a Change Management task but answered no execution id."), cancellationToken);
    }

    /// <summary>Answers a Change Management execution's state, node by node (<c>GET /V3/CM/Status/{taskId}</c>).</summary>
    /// <param name="taskId">The execution's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state.</returns>
    public virtual Task<NetBrainChangeExecution> GetExecutionAsync(string taskId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskId);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/Status/{taskId}").Route("taskId", taskId), ChangeManagementJsonContext.Default.ChangeStatusEnvelope,
            reply => new NetBrainChangeExecution
            {
                TaskId = taskId,
                Status = reply.TaskStatus ?? NetBrainChangeTaskStatus.Waiting,
                Nodes = [.. (reply.ExecutionStatus ?? []).Select(static n => n.ToExecution())],
            }, cancellationToken);
    }

    /// <summary>Runs a Change Management task now, waits for the execution to finish or stop and answers its last state.</summary>
    /// <param name="runbookId">The task's runbook id.</param>
    /// <param name="timeToLive">How long the execution may take on the server; a day when <see langword="null"/>.</param>
    /// <param name="polling">How often to ask and how long to wait; every 10 seconds for up to 1 hour when unset.</param>
    /// <param name="cancellationToken">Cancels the wait (the execution goes on on the server).</param>
    /// <returns>The execution's last state: <see cref="NetBrainChangeTaskStatus.Finished"/> or <see cref="NetBrainChangeTaskStatus.Stopped"/>.</returns>
    /// <exception cref="TimeoutException">The execution had neither finished nor stopped within the polling timeout.</exception>
    public virtual async Task<NetBrainChangeExecution> ExecuteAndWaitAsync(string runbookId, TimeSpan? timeToLive = null, NetBrainPollingOptions? polling = null, CancellationToken cancellationToken = default)
    {
        string taskId = await ExecuteAsync(runbookId, timeToLive, cancellationToken).ConfigureAwait(false);
        return await WaitAsync(taskId, polling, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Waits for an execution this or another process started to finish or stop.</summary>
    /// <param name="executionId">The execution's id, as <see cref="ExecuteAsync"/> answered it.</param>
    /// <param name="polling">How often to ask and how long to wait; every 10 seconds for up to 1 hour when unset.</param>
    /// <param name="cancellationToken">Cancels the wait (the execution goes on on the server).</param>
    /// <returns>The execution, finished or stopped.</returns>
    /// <exception cref="TimeoutException">The execution had neither finished nor stopped within the polling timeout.</exception>
    public virtual Task<NetBrainChangeExecution> WaitAsync(string executionId, NetBrainPollingOptions? polling = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(executionId);
        return NetBrainPoller.PollAsync(Transport.Time, polling, TimeSpan.FromSeconds(10), TimeSpan.FromHours(1), "Change Management execution '" + executionId + "'",
            async (_, _, ct) =>
            {
                NetBrainChangeExecution execution = await GetExecutionAsync(executionId, ct).ConfigureAwait(false);
                NetBrainLog.ChangeExecutionPolled(Transport.Logger, executionId, execution.Status.ToString());
                return execution.Status is NetBrainChangeTaskStatus.Finished or NetBrainChangeTaskStatus.Stopped
                    ? NetBrainPoll<NetBrainChangeExecution>.Done(execution, execution.Status.ToString())
                    : NetBrainPoll<NetBrainChangeExecution>.Pending(execution.Status.ToString());
            }, cancellationToken);
    }

    /// <summary>Answers a Change Management task (<c>GET /V3/CM/{runbookId}</c>).</summary>
    /// <param name="runbookId">The task's runbook id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task.</returns>
    public virtual Task<NetBrainChangeTask> GetTaskAsync(string runbookId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(runbookId);
        return Transport.SendAsync(NetBrainRequest.Get(TaskPath + "/{runbookId}").Route("runbookId", runbookId), ChangeManagementJsonContext.Default.ChangeTaskEnvelope,
            static reply => reply.ToTask(), cancellationToken);
    }

    /// <summary>Deletes a Change Management task (<c>DELETE /V3/CM/{runbookId}</c>).</summary>
    /// <param name="runbookId">The task's runbook id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task DeleteTaskAsync(string runbookId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(runbookId);
        return Transport.SendAsync(NetBrainRequest.Delete(TaskPath + "/{runbookId}").Route("runbookId", runbookId), cancellationToken);
    }
}
