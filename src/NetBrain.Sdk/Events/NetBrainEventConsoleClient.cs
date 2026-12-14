// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Text.Json;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Events;

/// <summary>
/// Reads, acknowledges, closes and deletes Event Console events (Event Console Management): the alerts Qapps, monitors,
/// benchmarks and triggered diagnoses raise (8.0 and later). Every family takes the same calls.
/// </summary>
public class NetBrainEventConsoleClient
{
    private const string ConsolePath = "/V1/CMDB/EventConsole";

    /// <summary>The status code with which NetBrain answers a change that reached only some of the events.</summary>
    private const int PartialSuccess = 790210;

    private static readonly int[] s_partial = [PartialSuccess];

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainEventConsoleClient()
    {
    }

    internal NetBrainEventConsoleClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Answers Event Console's events (<c>GET /V1/CMDB/EventConsole</c>).</summary>
    /// <param name="query">Whose events, which levels and when; every scope and level at any time when <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The events.</returns>
    /// <remarks>
    /// Scopes and levels are sent comma-separated, as the examples send them; the times in UTC to the millisecond, as the
    /// page asks.
    /// </remarks>
    public virtual Task<IReadOnlyList<NetBrainEvent>> GetEventsAsync(NetBrainEventQuery? query = null, CancellationToken cancellationToken = default)
    {
        query ??= new NetBrainEventQuery();
        if (query.Scopes.Contains(NetBrainEventScope.None)) throw new ArgumentException("Name Mine, Shared or Global scopes.", nameof(query));
        IEnumerable<NetBrainEventScope> scopes = query.Scopes.Count == 0 ? [NetBrainEventScope.Mine, NetBrainEventScope.Shared, NetBrainEventScope.Global] : query.Scopes;
        IEnumerable<NetBrainEventLevel> levels = query.Levels.Count == 0 ? [NetBrainEventLevel.Information, NetBrainEventLevel.Warning, NetBrainEventLevel.Error] : query.Levels;
        NetBrainRequest request = NetBrainRequest.Get(ConsolePath)
            .Query("eventType", string.Join(',', scopes.Distinct().Select(s => ((int)s).ToString(CultureInfo.InvariantCulture))))
            .Query("eventLevel", string.Join(',', levels.Distinct().Select(l => ((int)l).ToString(CultureInfo.InvariantCulture))))
            .Query("startTime", Utc(query.Start))
            .Query("endTime", Utc(query.End));
        return Transport.SendAsync(request, EventsJsonContext.Default.EventListEnvelope,
            static reply => (IReadOnlyList<NetBrainEvent>)[.. (reply.Content ?? []).Select(e => e.ToEvent())], cancellationToken);
    }

    /// <summary>Acknowledges or closes events, or both (<c>PUT /V1/CMDB/EventConsole</c>).</summary>
    /// <param name="eventIds">The events' ids.</param>
    /// <param name="change">What to do to them.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Whether every event was changed; a partial success (status code 790210) is an answer, not a refusal (docs/upstream-defects.md, NB-API-074).</returns>
    public virtual Task<NetBrainEventChangeResult> UpdateAsync(IEnumerable<string> eventIds, NetBrainEventChange change, CancellationToken cancellationToken = default)
    {
        if (change == NetBrainEventChange.None || (change & ~(NetBrainEventChange.Acknowledge | NetBrainEventChange.Close)) != 0)
            throw new ArgumentOutOfRangeException(nameof(change), change, "Acknowledge, Close or both.");
        List<int> status = [];
        if (change.HasFlag(NetBrainEventChange.Acknowledge)) status.Add(1);
        if (change.HasFlag(NetBrainEventChange.Close)) status.Add(2);
        return ChangeAsync(NetBrainRequest.Put(ConsolePath), eventIds, status, cancellationToken);
    }

    /// <summary>Deletes events (<c>DELETE /V1/CMDB/EventConsole</c>).</summary>
    /// <param name="eventIds">The events' ids.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Whether every event was deleted; a partial success (status code 790210) is an answer, not a refusal (docs/upstream-defects.md, NB-API-074).</returns>
    public virtual Task<NetBrainEventChangeResult> DeleteAsync(IEnumerable<string> eventIds, CancellationToken cancellationToken = default) =>
        ChangeAsync(NetBrainRequest.Delete(ConsolePath), eventIds, null, cancellationToken);

    private async Task<NetBrainEventChangeResult> ChangeAsync(NetBrainRequest request, IEnumerable<string> eventIds, IReadOnlyList<int>? status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(eventIds);
        List<EventChangeItem> items = [];
        foreach (string id in eventIds.Distinct(StringComparer.Ordinal))
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id, nameof(eventIds));
            items.Add(new EventChangeItem(id, status));
        }
        if (items.Count == 0) throw new ArgumentException("Name at least one event.", nameof(eventIds));
        JsonElement reply = await Transport.SendRawAsync(request.Body(new EventChangeRequest(items), EventsJsonContext.Default.EventChangeRequest), s_partial, cancellationToken).ConfigureAwait(false);
        return StatusOf(reply) == PartialSuccess
            ? new NetBrainEventChangeResult { Complete = false, Warning = reply.TryGetProperty("statusDescription", out JsonElement text) && text.ValueKind == JsonValueKind.String ? text.GetString() : null }
            : new NetBrainEventChangeResult { Complete = true };
    }

    private static int StatusOf(JsonElement reply) =>
        reply.ValueKind == JsonValueKind.Object && reply.TryGetProperty("statusCode", out JsonElement code)
            ? code.ValueKind switch
            {
                JsonValueKind.Number when code.TryGetInt32(out int n) => n,
                JsonValueKind.String when int.TryParse(code.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) => n,
                _ => 0,
            }
            : 0;

    private static string? Utc(DateTimeOffset? time) =>
        (time is { } moment ? NetBrainValues.MomentText(moment) : null);
}
