// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.Http;

namespace Community.NetBrain.Events;

/// <summary>
/// Hands NetBrain events from third-party systems (Event Driven Trigger, 8.02 and later): a ticket's raw body, which
/// NetBrain matches against its event templates to start a task, and how that went. Every family takes the same calls.
/// </summary>
public class NetBrainTriggeredEventsClient
{
    private const string EventsPath = "/V1/CMDB/EventDriven/Events";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainTriggeredEventsClient()
    {
    }

    internal NetBrainTriggeredEventsClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Sends a third-party ticket to NetBrain as an event (<c>POST /V1/CMDB/EventDriven/Events</c>).</summary>
    /// <param name="ticket">The ticket's whole body, a JSON object, as the third-party system has it.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The event's id, for <see cref="GetAsync"/>.</returns>
    /// <remarks>
    /// The ticket is the request body itself, as every example sends it; the table names a <c>ticket_body</c> field no
    /// example sends (docs/upstream-defects.md, NB-API-075).
    /// </remarks>
    public virtual Task<string> CreateAsync(JsonElement ticket, CancellationToken cancellationToken = default)
    {
        if (ticket.ValueKind != JsonValueKind.Object) throw new ArgumentException("A ticket is a JSON object.", nameof(ticket));
        return Transport.SendAsync(NetBrainRequest.Post(EventsPath).Json(ticket.GetRawText()), EventsJsonContext.Default.TriggeredEventCreatedEnvelope,
            static reply => reply.NbEventId ?? throw new InvalidDataException("NetBrain took the event but answered no event id."), cancellationToken);
    }

    /// <summary>Answers how NetBrain handled an event (<c>GET /V1/CMDB/EventDriven/Events/{nbEventId}</c>).</summary>
    /// <param name="eventId">The id <see cref="CreateAsync"/> answered.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>How NetBrain read the event and the state of the task it started.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain answered no event (no <c>task</c>).</exception>
    public virtual Task<NetBrainTriggeredEvent> GetAsync(string eventId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventId);
        return Transport.SendAsync(NetBrainRequest.Get(EventsPath + "/{nbEventId}").Route("nbEventId", eventId), EventsJsonContext.Default.TriggeredEventEnvelope,
            reply => reply.Task?.ToEvent(eventId) ?? throw new NetBrainNotFoundException("NetBrain answered no event '" + eventId + "'."), cancellationToken);
    }

    /// <summary>
    /// Answers how NetBrain handled an event, or <see langword="null"/> when NetBrain has no such event
    /// (<c>GET /V1/CMDB/EventDriven/Events/{nbEventId}</c>).
    /// </summary>
    /// <param name="eventId">The id <see cref="CreateAsync"/> answered.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>How NetBrain read the event and the state of the task it started, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainTriggeredEvent?> FindAsync(string eventId, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetAsync(eventId, cancellationToken));
}
