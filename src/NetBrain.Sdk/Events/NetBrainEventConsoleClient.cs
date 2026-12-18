// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Runtime.CompilerServices;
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
    public virtual Task<IReadOnlyList<NetBrainEvent>> ListAsync(NetBrainEventQuery? query = null, CancellationToken cancellationToken = default)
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
        NetBrainEventLevel[] asked = [.. levels.Distinct()];
        NetBrainEventLevel? level = asked.Length == 1 ? asked[0] : null;
        return Transport.SendAsync(request, EventsJsonContext.Default.EventListEnvelope,
            reply => (IReadOnlyList<NetBrainEvent>)[.. (reply.Content ?? []).Select(e => e.ToEvent() with { Level = level })], cancellationToken);
    }

    /// <summary>
    /// Follows Event Console: reports each event that appears, and each one whose count, last time, acknowledgement or
    /// state changes, as long as the enumeration runs. Every event it reports carries its <see cref="NetBrainEvent.Level"/>.
    /// </summary>
    /// <param name="query">Whose events and which levels; every scope and level when <see langword="null"/>. Its times are ignored: the watch keeps its own window.</param>
    /// <param name="options">How often to poll (every 30 seconds by default) and whether to report what is already there first (<see cref="NetBrainWatchOptions.Since"/>).</param>
    /// <param name="cancellationToken">Ends the watch.</param>
    /// <returns>The new and changed events, as they are seen.</returns>
    /// <remarks>
    /// <para>
    /// Each poll asks once per level, so each event's level is known, for events of the last 24 hours (or since
    /// <see cref="NetBrainWatchOptions.Since"/>, on the first poll, when that is earlier). An event that NetBrain stops
    /// answering is forgotten; if it comes back, it is reported again.
    /// </para>
    /// <para>Each reported event adds one to the <c>netbrain.events</c> counter, tagged with its level and task type.</para>
    /// </remarks>
    public virtual async IAsyncEnumerable<NetBrainEvent> WatchAsync(NetBrainEventQuery? query = null, NetBrainWatchOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        query ??= new NetBrainEventQuery();
        NetBrainEventLevel[] levels = query.Levels.Count == 0 ? [NetBrainEventLevel.Information, NetBrainEventLevel.Warning, NetBrainEventLevel.Error] : [.. query.Levels.Distinct()];
        TimeProvider time = Transport.Time;
        Dictionary<(NetBrainEventLevel, string), (DateTimeOffset?, int?, bool?, bool?)> seen = [];
        bool baseline = options?.Since is null;
        await foreach (int poll in NetBrainWatcher.TicksAsync(time, options?.Interval ?? TimeSpan.FromSeconds(30), cancellationToken).ConfigureAwait(false))
        {
            DateTimeOffset start = time.GetUtcNow() - s_window;
            if (poll == 1 && options?.Since is { } since && since < start) start = since;
            HashSet<(NetBrainEventLevel, string)> answered = [];
            List<NetBrainEvent> report = [];
            foreach (NetBrainEventLevel level in levels)
            {
                IReadOnlyList<NetBrainEvent> events = await ListAsync(query with { Levels = [level], Start = start, End = null }, cancellationToken).ConfigureAwait(false);
                foreach (NetBrainEvent e in events)
                {
                    (NetBrainEventLevel, string) key = (level, e.EventId);
                    answered.Add(key);
                    (DateTimeOffset?, int?, bool?, bool?) state = (e.LastTime, e.Count, e.Acknowledged, e.Open);
                    if (seen.TryGetValue(key, out var before) && before == state) continue;
                    seen[key] = state;
                    if (!baseline) report.Add(e);
                }
            }
            foreach ((NetBrainEventLevel, string) gone in seen.Keys.Where(k => !answered.Contains(k)).ToList()) seen.Remove(gone);
            baseline = false;
            foreach (NetBrainEvent e in report)
            {
                NetBrainTelemetry.Events.Add(1, new KeyValuePair<string, object?>("netbrain.event.level", e.Level?.ToString()),
                    new KeyValuePair<string, object?>("netbrain.event.task_type", e.TaskType?.ToString()));
                yield return e;
            }
        }
    }

    /// <summary>How far back each watch poll asks.</summary>
    private static readonly TimeSpan s_window = TimeSpan.FromHours(24);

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
            ? new NetBrainEventChangeResult(false, reply.TryGetProperty("statusDescription", out JsonElement text) && text.ValueKind == JsonValueKind.String ? text.GetString() : null)
            : new NetBrainEventChangeResult(true, null);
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
        time?.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
}
