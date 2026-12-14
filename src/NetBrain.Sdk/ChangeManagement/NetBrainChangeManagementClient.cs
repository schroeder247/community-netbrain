// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Runtime.ExceptionServices;
using System.Text.Json.Serialization.Metadata;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.ChangeManagement;

/// <summary>
/// The Change Management calls every family takes: a ticketing system's ticket bound to a Change Management runbook
/// and its approval state passed on, and a runbook's scheduled task (8.02 and later) created, read, moved and deleted.
/// R12.3 added Change Management tasks run on demand (<see cref="NetBrainR12ChangeManagementClient"/>).
/// </summary>
/// <remarks>
/// Each scheduled task page spells its path three ways across its heading, URL line and examples; only the Python
/// examples agree, page after page and release after release, on <c>/V1/CM/Tasks/ScheduleTask</c>. So that path is sent
/// first, and on HTTP 404 the call is sent once more on <c>/V1/CMDB/CM/Tasks/ScheduledTask</c>, the headings' path
/// (logged as event 1800; docs/upstream-defects.md, NB-API-071).
/// </remarks>
public class NetBrainChangeManagementClient
{
    private const string SchedulePath = "/V1/CM/Tasks/ScheduleTask";
    private const string HeadingSchedulePath = "/V1/CMDB/CM/Tasks/ScheduledTask";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainChangeManagementClient()
    {
    }

    internal NetBrainChangeManagementClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Binds a ticketing system's ticket to a Change Management runbook (<c>POST /V1/CM/Binding</c>).</summary>
    /// <param name="ticket">The ticket and the runbook.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The runbook's URL in NetBrain.</returns>
    /// <remarks>A reply with status code 0, as the page's first example gives one, is read as success (docs/upstream-defects.md, NB-API-072).</remarks>
    public virtual async Task<Uri?> BindTicketAsync(NetBrainChangeTicket ticket, CancellationToken cancellationToken = default)
    {
        ChangeTicketRequest body = Ticket(ticket, null);
        RunbookUrlEnvelope reply = await Transport.SendLenientAsync(NetBrainRequest.Post("/V1/CM/Binding").Body(body, ChangeManagementJsonContext.Default.ChangeTicketRequest),
            ChangeManagementJsonContext.Default.RunbookUrlEnvelope, cancellationToken).ConfigureAwait(false);
        return Url(reply.RunbookUrl);
    }

    /// <summary>Passes a ticket's approval state on to its Change Management runbook (<c>POST /V1/CM/Approval/State</c>).</summary>
    /// <param name="ticket">The ticket and the runbook.</param>
    /// <param name="state">The approval state.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The runbook's URL in NetBrain.</returns>
    public virtual async Task<Uri?> SetApprovalStateAsync(NetBrainChangeTicket ticket, NetBrainChangeApprovalState state, CancellationToken cancellationToken = default)
    {
        ChangeTicketRequest body = Ticket(ticket, state);
        RunbookUrlEnvelope reply = await Transport.SendLenientAsync(NetBrainRequest.Post("/V1/CM/Approval/State").Body(body, ChangeManagementJsonContext.Default.ChangeTicketRequest),
            ChangeManagementJsonContext.Default.RunbookUrlEnvelope, cancellationToken).ConfigureAwait(false);
        return Url(reply.RunbookUrl);
    }

    /// <summary>Schedules an approved Change Management runbook to run (8.02 and later).</summary>
    /// <param name="runbook">The runbook, by id or by its ticket.</param>
    /// <param name="executionTime">When it starts.</param>
    /// <param name="doNotExecuteAfter">After when it may no longer start.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The scheduled task's id.</returns>
    public virtual Task<string?> ScheduleAsync(NetBrainChangeRunbookKey runbook, DateTimeOffset executionTime, DateTimeOffset doNotExecuteAfter, CancellationToken cancellationToken = default)
    {
        ScheduleRequest body = ScheduleBody(runbook, executionTime, doNotExecuteAfter);
        return SendMovedAsync(path => NetBrainRequest.Post(path).Body(body, ChangeManagementJsonContext.Default.ScheduleRequest),
            ChangeManagementJsonContext.Default.ScheduleEnvelope, static reply => reply.ScheduledTaskId, cancellationToken);
    }

    /// <summary>Answers a Change Management runbook's scheduled task (8.02 and later).</summary>
    /// <param name="runbook">The runbook, by id or by its ticket.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The scheduled task.</returns>
    /// <exception cref="NetBrainApiException">NetBrain has no scheduled task for the runbook (<see cref="NetBrainApiErrorKind.NotFound"/>), or refused.</exception>
    /// <remarks>The runbook goes in the query as <c>runbook_Id</c>, as the examples send it.</remarks>
    public virtual Task<NetBrainChangeSchedule> GetScheduleAsync(NetBrainChangeRunbookKey runbook, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(runbook);
        return SendMovedAsync(path => NetBrainRequest.Get(path).Query("runbook_Id", runbook.RunbookId).Query("ticket_id", runbook.TicketId),
            ChangeManagementJsonContext.Default.ScheduleEnvelope, static reply => reply.ToSchedule(), cancellationToken);
    }

    /// <summary>Answers a Change Management runbook's scheduled task, or <see langword="null"/> when NetBrain says it has none (8.02 and later).</summary>
    /// <param name="runbook">The runbook, by id or by its ticket.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The scheduled task, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainChangeSchedule?> FindScheduleAsync(NetBrainChangeRunbookKey runbook, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetScheduleAsync(runbook, cancellationToken));

    /// <summary>Moves a Change Management runbook's scheduled task, while it is waiting (8.02 and later).</summary>
    /// <param name="runbook">The runbook, by id or by its ticket.</param>
    /// <param name="executionTime">When it starts.</param>
    /// <param name="doNotExecuteAfter">After when it may no longer start.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The scheduled task as it is now.</returns>
    public virtual Task<NetBrainChangeSchedule> UpdateScheduleAsync(NetBrainChangeRunbookKey runbook, DateTimeOffset executionTime, DateTimeOffset doNotExecuteAfter, CancellationToken cancellationToken = default)
    {
        ScheduleRequest body = ScheduleBody(runbook, executionTime, doNotExecuteAfter);
        return SendMovedAsync(path => NetBrainRequest.Put(path).Body(body, ChangeManagementJsonContext.Default.ScheduleRequest),
            ChangeManagementJsonContext.Default.ScheduleEnvelope, static reply => reply.ToSchedule(), cancellationToken);
    }

    /// <summary>Deletes a Change Management runbook's scheduled task, unless it is running (8.02 and later).</summary>
    /// <param name="runbook">The runbook, by id or by its ticket.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    public virtual Task DeleteScheduleAsync(NetBrainChangeRunbookKey runbook, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(runbook);
        return SendMovedAsync(path => NetBrainRequest.Delete(path).Query("runbook_Id", runbook.RunbookId).Query("ticket_id", runbook.TicketId),
            NetBrainJsonContext.Default.NetBrainEnvelope, static _ => true, cancellationToken);
    }

    private static ChangeTicketRequest Ticket(NetBrainChangeTicket ticket, NetBrainChangeApprovalState? state)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        ArgumentException.ThrowIfNullOrWhiteSpace(ticket.RunbookId, nameof(ticket));
        ArgumentException.ThrowIfNullOrWhiteSpace(ticket.TicketId, nameof(ticket));
        ArgumentException.ThrowIfNullOrWhiteSpace(ticket.Vendor, nameof(ticket));
        return new(ticket.RunbookId, ticket.TicketId, ticket.Vendor, ticket.TicketName, ticket.TicketUrl?.OriginalString, state);
    }

    private static ScheduleRequest ScheduleBody(NetBrainChangeRunbookKey runbook, DateTimeOffset executionTime, DateTimeOffset doNotExecuteAfter)
    {
        ArgumentNullException.ThrowIfNull(runbook);
        if (doNotExecuteAfter <= executionTime) throw new ArgumentOutOfRangeException(nameof(doNotExecuteAfter), doNotExecuteAfter, "The task must be allowed to start after its execution time.");
        return new(runbook.RunbookId, runbook.TicketId, Utc(executionTime), Utc(doNotExecuteAfter));
    }

    /// <summary>A URL NetBrain answered, or <see langword="null"/> when it answered none or not an absolute one.</summary>
    private protected static Uri? Url(string? text) => Uri.TryCreate(text, UriKind.Absolute, out Uri? url) ? url : null;

    /// <summary>A time as the pages ask for it: UTC, to the millisecond, such as <c>2020-01-17T20:06:00.000Z</c>.</summary>
    private static string Utc(DateTimeOffset time) => NetBrainValues.MomentText(time);

    private async Task<TResult> SendMovedAsync<TEnvelope, TResult>(Func<string, NetBrainRequest> request, JsonTypeInfo<TEnvelope> envelope, Func<TEnvelope, TResult> select, CancellationToken cancellationToken)
        where TEnvelope : NetBrainEnvelope
    {
        NetBrainApiException notServed;
        try
        {
            return await Transport.SendAsync(request(SchedulePath), envelope, select, cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.HttpStatus == 404)
        {
            notServed = refusal;
        }
        NetBrainRequest moved = request(HeadingSchedulePath);
        NetBrainLog.ScheduledTaskPathMoved(Transport.Logger, moved.Method.Method, SchedulePath, HeadingSchedulePath);
        try
        {
            return await Transport.SendAsync(moved, envelope, select, cancellationToken).ConfigureAwait(false);
        }
        catch (NetBrainApiException refusal) when (refusal.HttpStatus == 404)
        {
            // Neither path is served: the examples' path's refusal is the one to report.
            ExceptionDispatchInfo.Throw(notServed);
            throw;
        }
    }
}
