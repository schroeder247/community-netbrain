// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>
/// One Change Management task, named by its runbook id: what <see cref="NetBrainR12ChangeManagementClient"/>'s indexer
/// answers, without a call (ADR 0009 §6). Each method is the Change Management client's method for this runbook.
/// </summary>
/// <example>
/// <code>
/// NetBrainChangeTaskClient change = r12.ChangeManagement[created.RunbookId];
/// NetBrainChangeExecution execution = await change.RunAndWaitAsync(timeToLive: TimeSpan.FromHours(2));
/// </code>
/// </example>
public class NetBrainChangeTaskClient
{
    private readonly NetBrainR12ChangeManagementClient? _changeManagement;

    /// <summary>Initializes a handle for a mock, which overrides the members it uses.</summary>
    protected NetBrainChangeTaskClient()
    {
        RunbookId = string.Empty;
    }

    internal NetBrainChangeTaskClient(NetBrainR12ChangeManagementClient changeManagement, string runbookId)
    {
        _changeManagement = changeManagement;
        RunbookId = runbookId;
    }

    /// <summary>Gets the task's runbook id.</summary>
    public virtual string RunbookId { get; }

    private NetBrainR12ChangeManagementClient ChangeManagement =>
        _changeManagement ?? throw new InvalidOperationException("This handle was made for a mock; override the members the test uses.");

    private NetBrainChangeRunbookKey Runbook => NetBrainChangeRunbookKey.ByRunbook(RunbookId);

    /// <summary>Answers the task.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task.</returns>
    /// <exception cref="NetBrainApiException">NetBrain has no such task (<see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainChangeTask> GetAsync(CancellationToken cancellationToken = default) => ChangeManagement.GetTaskAsync(RunbookId, cancellationToken);

    /// <summary>Answers the task, or <see langword="null"/> when NetBrain says it has none of this runbook id.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The task, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainChangeTask?> FindAsync(CancellationToken cancellationToken = default) => ChangeManagement.FindTaskAsync(RunbookId, cancellationToken);

    /// <summary>Runs the task now.</summary>
    /// <param name="timeToLive">How long the execution may take, in whole minutes, more than one; a day when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The execution's id.</returns>
    public virtual Task<string> StartAsync(TimeSpan? timeToLive = null, CancellationToken cancellationToken = default) =>
        ChangeManagement.StartAsync(RunbookId, timeToLive, cancellationToken);

    /// <summary>Runs the task now, waits for the execution to finish or stop and answers its last state.</summary>
    /// <param name="timeToLive">How long the execution may take on the server; a day when <see langword="null"/>.</param>
    /// <param name="pollInterval">How often to ask for the state; 10 seconds when <see langword="null"/>.</param>
    /// <param name="timeout">How long to wait in all; 1 hour when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the wait (the execution goes on on the server).</param>
    /// <returns>The execution's last state.</returns>
    /// <exception cref="TimeoutException">The execution had neither finished nor stopped within <paramref name="timeout"/>.</exception>
    public virtual Task<NetBrainChangeExecution> RunAndWaitAsync(TimeSpan? timeToLive = null, TimeSpan? pollInterval = null, TimeSpan? timeout = null, CancellationToken cancellationToken = default) =>
        ChangeManagement.RunAndWaitAsync(RunbookId, timeToLive, pollInterval, timeout, cancellationToken);

    /// <summary>Deletes the task.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteAsync(CancellationToken cancellationToken = default) => ChangeManagement.DeleteTaskAsync(RunbookId, cancellationToken);

    /// <summary>Schedules the task's runbook, once approved, to run.</summary>
    /// <param name="executionTime">When it starts.</param>
    /// <param name="doNotExecuteAfter">After when it may no longer start.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The scheduled task's id.</returns>
    public virtual Task<string?> ScheduleAsync(DateTimeOffset executionTime, DateTimeOffset doNotExecuteAfter, CancellationToken cancellationToken = default) =>
        ChangeManagement.ScheduleAsync(Runbook, executionTime, doNotExecuteAfter, cancellationToken);

    /// <summary>Answers the runbook's scheduled task.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The scheduled task.</returns>
    /// <exception cref="NetBrainApiException">NetBrain has no scheduled task for the runbook (<see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    public virtual Task<NetBrainChangeSchedule> GetScheduleAsync(CancellationToken cancellationToken = default) => ChangeManagement.GetScheduleAsync(Runbook, cancellationToken);

    /// <summary>Answers the runbook's scheduled task, or <see langword="null"/> when NetBrain says it has none.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The scheduled task, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainChangeSchedule?> FindScheduleAsync(CancellationToken cancellationToken = default) => ChangeManagement.FindScheduleAsync(Runbook, cancellationToken);

    /// <summary>Moves the runbook's scheduled task, while it is waiting.</summary>
    /// <param name="executionTime">When it starts.</param>
    /// <param name="doNotExecuteAfter">After when it may no longer start.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The scheduled task as it is now.</returns>
    public virtual Task<NetBrainChangeSchedule> UpdateScheduleAsync(DateTimeOffset executionTime, DateTimeOffset doNotExecuteAfter, CancellationToken cancellationToken = default) =>
        ChangeManagement.UpdateScheduleAsync(Runbook, executionTime, doNotExecuteAfter, cancellationToken);

    /// <summary>Deletes the runbook's scheduled task, unless it is running.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has deleted it.</returns>
    public virtual Task DeleteScheduleAsync(CancellationToken cancellationToken = default) => ChangeManagement.DeleteScheduleAsync(Runbook, cancellationToken);

    /// <summary>Answers the runbook id.</summary>
    /// <returns>The runbook id.</returns>
    public override string ToString() => RunbookId;
}
