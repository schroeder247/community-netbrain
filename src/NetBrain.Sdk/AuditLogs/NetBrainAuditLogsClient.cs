// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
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

    /// <summary>Reads the audit log entries of a time span, of every tenant, domain and module the user may read, 100 to a call, as they are enumerated.</summary>
    /// <param name="earliest">The earliest time.</param>
    /// <param name="latest">The latest time.</param>
    /// <param name="cancellationToken">Cancels reading.</param>
    /// <returns>The entries.</returns>
    public virtual IAsyncEnumerable<NetBrainAuditLog> EnumerateAsync(DateTimeOffset earliest, DateTimeOffset latest, CancellationToken cancellationToken = default) =>
        EnumerateAsync(new NetBrainAuditLogQuery { Start = earliest, End = latest }, cancellationToken);

    /// <summary>Reads audit log entries (<c>GET /V1/CMDB/AuditLogs</c>), 100 to a call, as they are enumerated.</summary>
    /// <param name="query">The time span, and optionally a tenant, a domain and modules.</param>
    /// <param name="cancellationToken">Cancels reading.</param>
    /// <returns>The entries.</returns>
    /// <remarks>
    /// The span is sent as <c>From</c> and <c>To</c>, as the examples send it (the table writes them lowercase); <c>limit</c>
    /// stays within 10 to 100, as the page's last note asks (docs/upstream-defects.md, NB-API-079).
    /// </remarks>
    public virtual async IAsyncEnumerable<NetBrainAuditLog> EnumerateAsync(NetBrainAuditLogQuery query, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (query.End < query.Start) throw new ArgumentException("The audit log query's end comes before its start.", nameof(query));
        string? previousFirst = null;
        for (int skip = 0; ; skip += Page)
        {
            NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/AuditLogs")
                .Query("From", Utc(query.Start)).Query("To", Utc(query.End))
                .Query("tenant", query.Tenant).Query("domain", query.Domain)
                .Query("modules", query.Modules.Count == 0 ? null : query.Modules)
                .Query("skip", skip).Query("limit", Page);
            List<AuditLogWire> page = await Transport.SendAsync(request, AuditLogsJsonContext.Default.AuditLogsEnvelope, static reply => reply.AuditLogs ?? [], cancellationToken).ConfigureAwait(false);
            // A server that ignores skip answers the first page again: stop there, as the other pagers do.
            string? first = page.Count == 0 ? null : page[0].Key;
            if (first is null || string.Equals(first, previousFirst, StringComparison.Ordinal)) yield break;
            foreach (AuditLogWire entry in page) yield return entry.ToLog();
            if (page.Count < Page) yield break;
            previousFirst = first;
        }
    }

    private static string Utc(DateTimeOffset time) => NetBrainValues.MomentText(time);
}
