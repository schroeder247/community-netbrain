// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Runtime.CompilerServices;
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.AuditLogs;

/// <summary>Reads NetBrain's audit logs (8.03 and later), within the signed-in user's privileges.</summary>
public class NetBrainAuditLogsClient
{
    /// <summary>The most entries NetBrain answers to a call.</summary>
    private const int Page = 100;

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainAuditLogsClient()
    {
    }

    internal NetBrainAuditLogsClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Reads audit log entries (<c>GET /V1/CMDB/AuditLogs</c>), 100 to a call, as they are enumerated.</summary>
    /// <param name="query">The time span, and optionally a tenant, a domain and modules.</param>
    /// <param name="cancellationToken">Cancels reading.</param>
    /// <returns>The entries.</returns>
    /// <remarks>
    /// The span is sent as <c>From</c> and <c>To</c>, as the examples send it (the table writes them lowercase); <c>limit</c>
    /// stays within 10 to 100, as the page's last note asks (docs/upstream-defects.md, NB-API-079).
    /// </remarks>
    public virtual async IAsyncEnumerable<NetBrainAuditLog> GetAuditLogsAsync(NetBrainAuditLogQuery query, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (query.End < query.Start) throw new ArgumentException("The audit log query's end comes before its start.", nameof(query));
        for (int skip = 0; ; skip += Page)
        {
            NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/AuditLogs")
                .Query("From", Utc(query.Start)).Query("To", Utc(query.End))
                .Query("tenant", query.Tenant).Query("domain", query.Domain)
                .Query("modules", query.Modules.Count == 0 ? null : query.Modules)
                .Query("skip", skip).Query("limit", Page);
            List<AuditLogWire> page = await Transport.SendAsync(request, AuditLogsJsonContext.Default.AuditLogsEnvelope, static reply => reply.AuditLogs ?? [], cancellationToken).ConfigureAwait(false);
            foreach (AuditLogWire entry in page) yield return entry.ToLog();
            // A short page is the last; so is a long one, from a server that ignores limit and answers everything at once.
            if (page.Count != Page) yield break;
        }
    }

    /// <summary>
    /// Follows the audit log: reports each entry written after the watch starts (or since
    /// <see cref="NetBrainWatchOptions.Since"/>), once, as long as the enumeration runs.
    /// </summary>
    /// <param name="filter">A tenant, a domain and modules to narrow the entries; all of them when <see langword="null"/>.</param>
    /// <param name="options">How often to poll (every 30 seconds by default) and from when to report.</param>
    /// <param name="cancellationToken">Ends the watch.</param>
    /// <returns>The entries, oldest first within each poll.</returns>
    /// <remarks>
    /// <para>
    /// Each poll reads from 10 minutes before the previous poll to now, so an entry NetBrain writes late is still seen;
    /// entries already reported are skipped by their time, user, address, module and message. Two identical entries in
    /// the same millisecond are reported once.
    /// </para>
    /// <para>Each reported entry adds one to the <c>netbrain.audit_log.entries</c> counter, tagged with its module.</para>
    /// </remarks>
    public virtual async IAsyncEnumerable<NetBrainAuditLog> WatchAsync(NetBrainAuditLogFilter? filter = null, NetBrainWatchOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        filter ??= new NetBrainAuditLogFilter();
        TimeProvider time = Transport.Time;
        TimeSpan overlap = TimeSpan.FromMinutes(10);
        Dictionary<(DateTimeOffset?, string?, string?, string?, string?), DateTimeOffset> seen = [];
        bool baseline = options?.Since is null;
        DateTimeOffset from = options?.Since ?? time.GetUtcNow() - overlap;
        await foreach (int _ in NetBrainWatcher.TicksAsync(time, options?.Interval ?? TimeSpan.FromSeconds(30), cancellationToken).ConfigureAwait(false))
        {
            DateTimeOffset now = time.GetUtcNow();
            if (from > now) from = now;
            NetBrainAuditLogQuery query = new(from, now) { Tenant = filter.Tenant, Domain = filter.Domain, Modules = filter.Modules };
            List<NetBrainAuditLog> report = [];
            await foreach (NetBrainAuditLog entry in GetAuditLogsAsync(query, cancellationToken).ConfigureAwait(false))
            {
                if (!seen.TryAdd((entry.Time, entry.UserName, entry.IpAddress, entry.Module, entry.Message), now)) continue;
                if (!baseline) report.Add(entry);
            }
            baseline = false;
            from = now - overlap;
            foreach (var old in seen.Where(s => s.Value < from - overlap).Select(s => s.Key).ToList()) seen.Remove(old);
            foreach (NetBrainAuditLog entry in report.OrderBy(static e => e.Time))
            {
                NetBrainTelemetry.AuditLogEntries.Add(1, new KeyValuePair<string, object?>("netbrain.audit_log.module", entry.Module));
                yield return entry;
            }
        }
    }

    private static string Utc(DateTimeOffset time) => time.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
}
